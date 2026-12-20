Imports System
Imports System.Collections.Generic
Imports PolideportivoApp.Datos
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio.Excepciones

''' <summary>
''' Servicio de negocio para la administración de franjas horarias y consulta de turnos disponibles por cancha.
''' </summary>
Public Class DisponibilidadService
    Private ReadOnly _repo As DisponibilidadRepository

    Public Sub New()
        _repo = New DisponibilidadRepository()
    End Sub

    Public Sub New(repo As DisponibilidadRepository)
        _repo = repo
    End Sub

    Public Sub Validar(disp As Disponibilidad)
        If disp Is Nothing Then
            Throw New ValidacionException("Los datos del horario no pueden ser nulos.")
        End If

        If disp.Id_cancha <= 0 Then
            Throw New ValidacionException("Debe asociar una cancha válida.")
        End If

        If String.IsNullOrEmpty(disp.Dia_Semana) Then
            Throw New ValidacionException("Debe seleccionar un día de la semana.")
        End If

        ' Validar horario permitido (10:00 a 02:00 hs) y coherencia de intervalo (incluyendo cruce de medianoche)
        Dim hi = disp.Hora_Inicio
        If hi >= New TimeSpan(2, 0, 0) AndAlso hi < New TimeSpan(10, 0, 0) Then
            Throw New ValidacionException("Horario no permitido. El polideportivo opera únicamente de 10:00 a 02:00 hs.")
        End If

        Dim inicioMin As Integer = CInt(disp.Hora_Inicio.TotalMinutes)
        If disp.Hora_Inicio < New TimeSpan(6, 0, 0) Then inicioMin += 1440

        Dim finMin As Integer = CInt(disp.Hora_Fin.TotalMinutes)
        If disp.Hora_Fin <= New TimeSpan(6, 0, 0) Then finMin += 1440

        If finMin > 1560 OrElse (disp.Hora_Fin > New TimeSpan(2, 0, 0) AndAlso disp.Hora_Fin < New TimeSpan(10, 0, 0)) Then
            Throw New ValidacionException("El turno no puede finalizar después de las 02:00 hs (horario de cierre).")
        End If

        If inicioMin >= finMin Then
            Throw New ValidacionException("La hora de inicio debe ser anterior a la hora de fin.")
        End If

        If (finMin - inicioMin) < 30 Then
            Throw New ValidacionException("El turno debe tener una duración mínima de 30 minutos.")
        End If

        ' Evitar solapamiento con otros turnos activos del mismo día en la misma cancha
        Dim existentes = _repo.ListarPorCancha(disp.Id_cancha)
        For Each exSlot In existentes
            If exSlot.Disponible AndAlso exSlot.Id_disponibilidad <> disp.Id_disponibilidad AndAlso
               String.Equals(exSlot.Dia_Semana, disp.Dia_Semana, StringComparison.OrdinalIgnoreCase) Then
                Dim exIni As Integer = CInt(exSlot.Hora_Inicio.TotalMinutes)
                If exSlot.Hora_Inicio < New TimeSpan(6, 0, 0) Then exIni += 1440
                Dim exFin As Integer = CInt(exSlot.Hora_Fin.TotalMinutes)
                If exSlot.Hora_Fin <= New TimeSpan(6, 0, 0) Then exFin += 1440

                If inicioMin < exFin AndAlso finMin > exIni Then
                    Throw New ValidacionException("El horario ingresado se superpone con un turno ya activo (" & exSlot.HorarioFormateado & ") para el día " & disp.Dia_Semana & ".")
                End If
            End If
        Next
    End Sub

    Public Function Guardar(disp As Disponibilidad) As Integer
        Validar(disp)
        If disp.Id_disponibilidad = 0 Then
            ' Si ya existía un turno idéntico dado de baja (Disponible = False), reactivarlo en vez de duplicar fila
            Dim existentes = _repo.ListarPorCancha(disp.Id_cancha)
            For Each exSlot In existentes
                If Not exSlot.Disponible AndAlso
                   String.Equals(exSlot.Dia_Semana, disp.Dia_Semana, StringComparison.OrdinalIgnoreCase) AndAlso
                   exSlot.Hora_Inicio = disp.Hora_Inicio AndAlso exSlot.Hora_Fin = disp.Hora_Fin Then
                    exSlot.Disponible = True
                    _repo.Modificar(exSlot)
                    Return exSlot.Id_disponibilidad
                End If
            Next
            Return _repo.Insertar(disp)
        Else
            _repo.Modificar(disp)
            Return disp.Id_disponibilidad
        End If
    End Function

    Public Function DarDeBaja(idDisponibilidad As Integer) As Boolean
        If idDisponibilidad <= 0 Then
            Throw New ValidacionException("ID de horario inválido.")
        End If
        Return _repo.DarDeBaja(idDisponibilidad)
    End Function

    Public Function ListarPorCancha(idCancha As Integer) As List(Of Disponibilidad)
        If idCancha <= 0 Then
            Throw New ValidacionException("ID de cancha inválido.")
        End If
        Return _repo.ListarPorCancha(idCancha)
    End Function

    Public Function ObtenerSlotsDisponibles(idCancha As Integer, fecha As DateTime) As List(Of Disponibilidad)
        If idCancha <= 0 Then
            Throw New ValidacionException("ID de cancha inválido.")
        End If
        If fecha.Date < DateTime.Today Then
            Throw New ValidacionException("No se pueden consultar turnos para fechas pasadas.")
        End If
        Return _repo.ObtenerSlotsDisponibles(idCancha, fecha)
    End Function
End Class
