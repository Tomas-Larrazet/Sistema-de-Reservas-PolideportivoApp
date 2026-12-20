Imports System
Imports System.Collections.Generic
Imports System.Text.RegularExpressions
Imports PolideportivoApp.Datos
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio.Excepciones

''' <summary>
''' Servicio de negocio para la creación transaccional, límites por cliente, cancelación y estado de reservas.
''' </summary>
Public Class ReservaService
    Private ReadOnly _repo As ReservaRepository

    Public Sub New()
        _repo = New ReservaRepository()
    End Sub

    Public Sub New(repo As ReservaRepository)
        _repo = repo
    End Sub

    Public Sub Validar(reserva As Reserva)
        If reserva Is Nothing Then
            Throw New ValidacionException("Los datos de la reserva no pueden ser nulos.")
        End If

        If String.IsNullOrEmpty(reserva.Nombre_Cliente) OrElse String.IsNullOrEmpty(reserva.Nombre_Cliente.Trim()) Then
            Throw New ValidacionException("El nombre del cliente es obligatorio.")
        End If

        If reserva.Nombre_Cliente.Trim().Length < 3 Then
            Throw New ValidacionException("El nombre del cliente debe tener al menos 3 caracteres.")
        End If

        If Not Regex.IsMatch(reserva.Nombre_Cliente.Trim(), "^[\p{L}\s']+$") Then
            Throw New ValidacionException("El nombre del cliente solo puede contener letras y espacios.")
        End If

        If String.IsNullOrEmpty(reserva.Telefono_Cliente) OrElse String.IsNullOrEmpty(reserva.Telefono_Cliente.Trim()) Then
            Throw New ValidacionException("El teléfono de contacto es obligatorio.")
        End If

        Dim telLimpio As String = Regex.Replace(reserva.Telefono_Cliente, "[\s\-\(\)\+]", "")
        If Not Regex.IsMatch(telLimpio, "^\d{6,15}$") Then
            Throw New ValidacionException("El teléfono de contacto debe contener únicamente números (entre 6 y 15 dígitos).")
        End If
        reserva.Telefono_Cliente = telLimpio

        If reserva.Id_disponibilidad <= 0 Then
            Throw New ValidacionException("Debe seleccionar un turno / horario válido.")
        End If

        If reserva.Fecha_Reserva.Date < DateTime.Today Then
            Throw New ValidacionException("No es posible reservar en fechas pasadas.")
        End If

        If reserva.Fecha_Reserva.Date > DateTime.Today.AddDays(30) Then
            Throw New ValidacionException("No es posible reservar con más de 30 días de anticipación.")
        End If

        ' Validar límite de reservas activas del cliente
        Dim cantDia As Integer = 0
        Dim cantSemana As Integer = 0
        _repo.ContarReservasCliente(reserva.Telefono_Cliente, reserva.Fecha_Reserva, cantDia, cantSemana)
        If cantDia >= 2 Then
            Throw New ValidacionException("El cliente ya posee 2 reservas activas para la fecha seleccionada (límite diario alcanzado).")
        End If
        If cantSemana >= 4 Then
            Throw New ValidacionException("El cliente ya posee 4 reservas activas en la semana correspondiente (límite semanal alcanzado).")
        End If

        If reserva.Monto_Total < 0 Then
            Throw New ValidacionException("El monto total no puede ser negativo.")
        End If

        If reserva.Id_usuario_creador <= 0 Then
            Throw New ValidacionException("Debe existir un usuario autenticado válido para registrar la reserva.")
        End If
    End Sub

    Public Function Crear(reserva As Reserva, Optional rolUsuario As String = "") As Integer
        If String.IsNullOrWhiteSpace(rolUsuario) OrElse rolUsuario.Trim().ToUpper() <> "CANCHERO" Then
            Throw New ValidacionException("Solo los usuarios con rol Canchero están autorizados para crear nuevas reservas.")
        End If

        Validar(reserva)
        Try
            Return _repo.Crear(reserva)
        Catch ex As System.Data.SqlClient.SqlException
            If ex.Number = 2627 OrElse ex.Number = 2601 Then
                Throw New ValidacionException("El turno seleccionado ya fue reservado por otro cliente para esta fecha.")
            ElseIf ex.Number = 1205 Then
                Throw New ValidacionException("El turno está siendo procesado en este momento por otro usuario. Por favor, verifique la disponibilidad e intente nuevamente.")
            ElseIf ex.Number = 50000 Then
                Throw New ValidacionException(ex.Message)
            End If
            Throw
        End Try
    End Function

    Public Function AutoEfectuarVencidas() As Integer
        Return _repo.AutoEfectuarVencidas()
    End Function

    Public Function CambiarEstado(idReserva As Integer, nuevoEstado As String, Optional rolUsuario As String = "") As Boolean
        If idReserva <= 0 Then
            Throw New ValidacionException("ID de reserva inválido.")
        End If
        If String.IsNullOrEmpty(nuevoEstado) Then
            Throw New ValidacionException("El estado no puede ser vacío.")
        End If

        Dim estadosValidos As New List(Of String) From {"Pendiente", "Confirmada", "Efectuada", "Cancelada"}
        If Not estadosValidos.Contains(nuevoEstado) Then
            Throw New ValidacionException("Estado de reserva inválido: " & nuevoEstado)
        End If

        ' Política de cancelación: Con menos de 2 horas de anticipación, sólo Administrador
        If nuevoEstado = "Cancelada" Then
            Dim r = _repo.ObtenerPorId(idReserva)
            If r IsNot Nothing Then
                Dim fechaHoraTurno As DateTime
                If r.Hora_Inicio < New TimeSpan(6, 0, 0) Then
                    fechaHoraTurno = r.Fecha_Reserva.Date.AddDays(1).Add(r.Hora_Inicio)
                Else
                    fechaHoraTurno = r.Fecha_Reserva.Date.Add(r.Hora_Inicio)
                End If

                Dim horasRestantes = (fechaHoraTurno - DateTime.Now).TotalHours
                If horasRestantes < 2.0 AndAlso rolUsuario.ToUpper() <> "ADMINISTRADOR" Then
                    Throw New ValidacionException("Solo el Administrador puede cancelar reservas con menos de 2 horas de anticipación.")
                End If
            End If
        End If

        Return _repo.ActualizarEstado(idReserva, nuevoEstado)
    End Function

    Public Function Cancelar(idReserva As Integer, Optional rolUsuario As String = "") As Boolean
        Return CambiarEstado(idReserva, "Cancelada", rolUsuario)
    End Function

    Public Function ListarHistorial(Optional filtroEstado As String = "", Optional fechaDesde As Nullable(Of DateTime) = Nothing, Optional fechaHasta As Nullable(Of DateTime) = Nothing, Optional filtroCancha As Integer = 0, Optional filtroCliente As String = "", Optional filtroDeporte As Integer = 0, Optional rolUsuario As String = "") As List(Of Reserva)
        If Not String.IsNullOrWhiteSpace(rolUsuario) Then
            Dim rolUpper As String = rolUsuario.Trim().ToUpper()
            If rolUpper = "GERENTE" Then
                Throw New ValidacionException("El perfil Gerente no tiene acceso al historial de reservas; consulte la sección Reportes y Estadísticas.")
            ElseIf rolUpper = "CANCHERO" Then
                If Not fechaDesde.HasValue OrElse fechaDesde.Value.Date < DateTime.Today Then
                    fechaDesde = DateTime.Today
                End If
                If fechaHasta.HasValue AndAlso fechaHasta.Value.Date < DateTime.Today Then
                    fechaHasta = DateTime.Today
                End If
            End If
        End If

        Return _repo.ListarHistorial(filtroEstado, fechaDesde, fechaHasta, filtroCancha, filtroCliente, filtroDeporte)
    End Function
End Class
