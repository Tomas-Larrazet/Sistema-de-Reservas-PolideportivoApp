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

        If disp.Hora_Inicio >= disp.Hora_Fin AndAlso disp.Hora_Fin <> TimeSpan.Zero Then
            Throw New ValidacionException("La hora de inicio debe ser anterior a la hora de fin.")
        End If

        ' Validar horario no permitido (02:00 a 09:59)
        Dim hi = disp.Hora_Inicio
        If hi >= New TimeSpan(2, 0, 0) AndAlso hi < New TimeSpan(10, 0, 0) Then
            Throw New ValidacionException("Horario no permitido. El polideportivo opera únicamente de 10:00 a 02:00 hs.")
        End If
    End Sub

    Public Function Guardar(disp As Disponibilidad) As Integer
        Validar(disp)
        If disp.Id_disponibilidad = 0 Then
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
