Imports System
Imports System.Collections.Generic
Imports System.Text.RegularExpressions
Imports PolideportivoApp.Datos
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio.Excepciones

''' <summary>
''' Servicio de negocio para la programación de actividades, control de solapamientos y finalización automática.
''' </summary>
Public Class ActividadService
    Private ReadOnly _repo As ActividadRepository

    Public Sub New()
        _repo = New ActividadRepository()
    End Sub

    Public Sub New(repo As ActividadRepository)
        _repo = repo
    End Sub

    Public Sub Validar(actividad As Actividad)
        If actividad Is Nothing Then
            Throw New ValidacionException("Los datos de la actividad no pueden ser nulos.")
        End If

        If String.IsNullOrEmpty(actividad.Nombre) OrElse String.IsNullOrEmpty(actividad.Nombre.Trim()) Then
            Throw New ValidacionException("El nombre de la actividad es obligatorio.")
        End If

        If actividad.Nombre.Trim().Length < 3 Then
            Throw New ValidacionException("El nombre de la actividad debe tener al menos 3 caracteres.")
        End If

        If Not Regex.IsMatch(actividad.Nombre.Trim(), "[\p{L}]") Then
            Throw New ValidacionException("El nombre de la actividad debe contener letras (no puede ser únicamente numérico).")
        End If

        If actividad.Id_cancha <= 0 Then
            Throw New ValidacionException("Debe seleccionar una cancha.")
        End If

        If actividad.Id_profesor <= 0 Then
            Throw New ValidacionException("Debe asignar un profesor responsable.")
        End If

        If String.IsNullOrEmpty(actividad.Dia_Semana) Then
            Throw New ValidacionException("Debe seleccionar un día de la semana.")
        End If

        ' Validar franja operativa del polideportivo (10:00 a 02:00 hs) y coherencia horaria
        If actividad.Hora_Inicio >= New TimeSpan(2, 0, 0) AndAlso actividad.Hora_Inicio < New TimeSpan(10, 0, 0) Then
            Throw New ValidacionException("Horario de inicio no permitido. El polideportivo opera de 10:00 a 02:00 hs.")
        End If

        Dim inicioMin As Integer = CInt(actividad.Hora_Inicio.TotalMinutes)
        If actividad.Hora_Inicio < New TimeSpan(6, 0, 0) Then inicioMin += 1440

        Dim finMin As Integer = CInt(actividad.Hora_Fin.TotalMinutes)
        If actividad.Hora_Fin <= New TimeSpan(6, 0, 0) Then finMin += 1440

        If finMin > 1560 OrElse (actividad.Hora_Fin > New TimeSpan(2, 0, 0) AndAlso actividad.Hora_Fin < New TimeSpan(10, 0, 0)) Then
            Throw New ValidacionException("Horario de finalización no permitido. El polideportivo cierra a las 02:00 hs.")
        End If

        If inicioMin >= finMin Then
            Throw New ValidacionException("La hora de inicio debe ser anterior a la hora de fin.")
        End If

        If (finMin - inicioMin) < 30 Then
            Throw New ValidacionException("La actividad debe tener una duración mínima de 30 minutos.")
        End If

        If actividad.Id_actividad = 0 AndAlso actividad.Fecha_Inicio.Date < DateTime.Today Then
            Throw New ValidacionException("La fecha de inicio de una nueva actividad no puede ser anterior al día de hoy.")
        End If

        If actividad.Fecha_Inicio.Date > actividad.Fecha_Fin.Date Then
            Throw New ValidacionException("La fecha de inicio no puede ser posterior a la fecha de finalización.")
        End If

        If actividad.Fecha_Fin.Date < DateTime.Today Then
            Throw New ValidacionException("La fecha de finalización no puede ser anterior al día de hoy.")
        End If

        ' Validar solapamiento con otras actividades (incluyendo margen de 15 min), reservas o agenda del profesor
        Dim tipoConflicto As String = ""
        Dim solapamiento As Boolean = _repo.VerificarSolapamiento(
            actividad.Id_cancha,
            actividad.Dia_Semana,
            actividad.Hora_Inicio,
            actividad.Hora_Fin,
            actividad.Fecha_Inicio,
            actividad.Fecha_Fin,
            actividad.Id_actividad,
            actividad.Id_profesor,
            tipoConflicto
        )

        If solapamiento Then
            Select Case tipoConflicto.ToUpper()
                Case "PROFESOR"
                    Throw New ValidacionException("El profesor seleccionado ya tiene otra actividad asignada en ese mismo día y horario.")
                Case "RESERVA"
                    Throw New ValidacionException("Existe conflicto de horario: la cancha ya posee reservas activas en ese intervalo.")
                Case Else
                    Throw New ValidacionException("Existe conflicto de horario: la cancha ya se encuentra ocupada por otra actividad (se requiere un margen mínimo de 15 minutos entre actividades) en ese intervalo.")
            End Select
        End If
    End Sub

    Public Function Guardar(actividad As Actividad, Optional rolUsuario As String = "", Optional idUsuarioEjecutor As Integer = 0) As Integer
        If actividad IsNot Nothing AndAlso actividad.Id_actividad = 0 Then
            If String.IsNullOrWhiteSpace(rolUsuario) OrElse rolUsuario.Trim().ToUpper() <> "PROFESOR" Then
                Throw New ValidacionException("Solo los usuarios con rol Profesor están autorizados para crear nuevas actividades.")
            End If
            If idUsuarioEjecutor > 0 Then
                actividad.Id_profesor = idUsuarioEjecutor
            End If
        End If

        Validar(actividad)
        Try
            If actividad.Id_actividad = 0 Then
                Return _repo.Insertar(actividad, idUsuarioEjecutor)
            Else
                _repo.Modificar(actividad)
                Return actividad.Id_actividad
            End If
        Catch ex As System.Data.SqlClient.SqlException
            If ex.Number = 50000 Then
                Throw New ValidacionException(ex.Message)
            End If
            Throw
        End Try
    End Function

    Public Function Cancelar(idActividad As Integer) As Boolean
        If idActividad <= 0 Then
            Throw New ValidacionException("ID de actividad inválido.")
        End If
        Return _repo.Cancelar(idActividad)
    End Function

    Public Function Reactivar(idActividad As Integer) As Boolean
        If idActividad <= 0 Then
            Throw New ValidacionException("ID de actividad inválido.")
        End If

        Dim lista = _repo.Listar("", 0, 0, 0)
        Dim act = lista.Find(Function(x) x.Id_actividad = idActividad)
        If act Is Nothing Then
            Throw New ValidacionException("No se encontró la actividad seleccionada.")
        End If

        If act.Fecha_Fin.Date < DateTime.Today Then
            Throw New ValidacionException("No se puede reactivar una actividad cuya fecha de finalización ya venció. Modifique las fechas primero.")
        End If

        act.Estado = "Activa"
        Validar(act)
        Return _repo.Modificar(act)
    End Function

    Public Function Listar(Optional filtroEstado As String = "", Optional filtroProfesor As Integer = 0, Optional filtroCancha As Integer = 0, Optional filtroDeporte As Integer = 0) As List(Of Actividad)
        Try
            _repo.AutoFinalizarVencidas()
        Catch
        End Try
        Return _repo.Listar(filtroEstado, filtroProfesor, filtroCancha, filtroDeporte)
    End Function
End Class
