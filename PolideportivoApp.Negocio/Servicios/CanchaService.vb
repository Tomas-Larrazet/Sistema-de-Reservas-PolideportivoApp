Imports System
Imports System.Collections.Generic
Imports System.Text.RegularExpressions
Imports PolideportivoApp.Datos
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio.Excepciones

''' <summary>
''' Servicio de negocio encargado de la gestión, validación de unicidad y baja controlada de canchas.
''' </summary>
Public Class CanchaService
    Private ReadOnly _repo As CanchaRepository

    Public Sub New()
        _repo = New CanchaRepository()
    End Sub

    Public Sub New(repo As CanchaRepository)
        _repo = repo
    End Sub

    Public Sub Validar(cancha As Cancha)
        If cancha Is Nothing Then
            Throw New ValidacionException("Los datos de la cancha no pueden ser nulos.")
        End If

        If String.IsNullOrEmpty(cancha.Nombre) OrElse String.IsNullOrEmpty(cancha.Nombre.Trim()) Then
            Throw New ValidacionException("El nombre de la cancha es obligatorio.")
        End If

        If cancha.Nombre.Trim().Length < 2 Then
            Throw New ValidacionException("El nombre de la cancha debe tener al menos 2 caracteres.")
        End If

        If cancha.Nombre.Trim().Length > 100 Then
            Throw New ValidacionException("El nombre no puede superar los 100 caracteres.")
        End If

        If Not Regex.IsMatch(cancha.Nombre.Trim(), "[\p{L}]") Then
            Throw New ValidacionException("El nombre de la cancha debe contener letras (no puede ser únicamente numérico).")
        End If

        If cancha.Id_tipo_deporte <= 0 Then
            Throw New ValidacionException("Debe seleccionar un tipo de deporte.")
        End If

        If cancha.Precio_Hora <= 0 Then
            Throw New ValidacionException("El precio por hora debe ser mayor a 0.")
        End If

        If cancha.Precio_Hora > 10000000D Then
            Throw New ValidacionException("El precio por hora ingresado excede el límite permitido.")
        End If

        If Not String.IsNullOrEmpty(cancha.Ubicacion) AndAlso cancha.Ubicacion.Length > 200 Then
            Throw New ValidacionException("La ubicación no puede superar los 200 caracteres.")
        End If

        ' Controlar que no exista otra cancha con el mismo nombre
        Dim nombreBuscado = cancha.Nombre.Trim()
        Dim existentes = _repo.Listar("", "", 0)
        For Each c In existentes
            If String.Equals(c.Nombre.Trim(), nombreBuscado, StringComparison.OrdinalIgnoreCase) AndAlso c.Id_cancha <> cancha.Id_cancha Then
                Throw New ValidacionException("Ya existe una cancha registrada con el nombre '" & nombreBuscado & "'.")
            End If
        Next
    End Sub

    Public Function Guardar(cancha As Cancha) As Integer
        Validar(cancha)
        If cancha.Id_cancha = 0 Then
            Dim nuevoId = _repo.Insertar(cancha)
            ' Auto-generar grilla horaria estándar (10:00 a 02:00) para la nueva cancha
            Try
                Dim dispRepo As New DisponibilidadRepository()
                Dim dias = {"Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo"}
                Dim horas = {
                    Tuple.Create(New TimeSpan(10, 0, 0), New TimeSpan(11, 0, 0)),
                    Tuple.Create(New TimeSpan(11, 0, 0), New TimeSpan(12, 0, 0)),
                    Tuple.Create(New TimeSpan(12, 0, 0), New TimeSpan(13, 0, 0)),
                    Tuple.Create(New TimeSpan(13, 0, 0), New TimeSpan(14, 0, 0)),
                    Tuple.Create(New TimeSpan(14, 0, 0), New TimeSpan(15, 0, 0)),
                    Tuple.Create(New TimeSpan(15, 0, 0), New TimeSpan(16, 0, 0)),
                    Tuple.Create(New TimeSpan(16, 0, 0), New TimeSpan(17, 0, 0)),
                    Tuple.Create(New TimeSpan(17, 0, 0), New TimeSpan(18, 0, 0)),
                    Tuple.Create(New TimeSpan(18, 0, 0), New TimeSpan(19, 0, 0)),
                    Tuple.Create(New TimeSpan(19, 0, 0), New TimeSpan(20, 0, 0)),
                    Tuple.Create(New TimeSpan(20, 0, 0), New TimeSpan(21, 0, 0)),
                    Tuple.Create(New TimeSpan(21, 0, 0), New TimeSpan(22, 0, 0)),
                    Tuple.Create(New TimeSpan(22, 0, 0), New TimeSpan(23, 0, 0)),
                    Tuple.Create(New TimeSpan(23, 0, 0), TimeSpan.Zero),
                    Tuple.Create(TimeSpan.Zero, New TimeSpan(1, 0, 0)),
                    Tuple.Create(New TimeSpan(1, 0, 0), New TimeSpan(2, 0, 0))
                }
                For Each dia In dias
                    For Each h In horas
                        Dim d As New Disponibilidad()
                        d.Id_cancha = nuevoId
                        d.Dia_Semana = dia
                        d.Hora_Inicio = h.Item1
                        d.Hora_Fin = h.Item2
                        d.Disponible = True
                        dispRepo.Insertar(d)
                    Next
                Next
            Catch
                ' Si ocurre algún error en la generación automática, la cancha ya fue creada
            End Try
            Return nuevoId
        Else
            Try
                _repo.Modificar(cancha)
            Catch ex As System.Data.SqlClient.SqlException
                If ex.Number = 50000 Then
                    Throw New ValidacionException(ex.Message)
                End If
                Throw
            End Try
            Return cancha.Id_cancha
        End If
    End Function

    Public Function DarDeBaja(idCancha As Integer) As Boolean
        If idCancha <= 0 Then
            Throw New ValidacionException("ID de cancha inválido.")
        End If
        Try
            Return _repo.DarDeBaja(idCancha)
        Catch ex As System.Data.SqlClient.SqlException
            If ex.Number = 50000 Then
                Throw New ValidacionException(ex.Message)
            End If
            Throw
        End Try
    End Function

    Public Function Listar(Optional filtroNombre As String = "", Optional filtroEstado As String = "", Optional filtroTipoDeporte As Integer = 0) As List(Of Cancha)
        Return _repo.Listar(filtroNombre, filtroEstado, filtroTipoDeporte)
    End Function

    Public Function ObtenerPorId(idCancha As Integer) As Cancha
        If idCancha <= 0 Then
            Throw New ValidacionException("ID de cancha inválido.")
        End If
        Return _repo.ObtenerPorId(idCancha)
    End Function
End Class
