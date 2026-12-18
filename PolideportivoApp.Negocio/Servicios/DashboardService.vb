Imports System
Imports System.Collections.Generic
Imports PolideportivoApp.Datos
Imports PolideportivoApp.Datos.Entidades

Public Class DashboardService
    Private ReadOnly _dashboardRepo As DashboardRepository

    Public Sub New()
        _dashboardRepo = New DashboardRepository()
    End Sub

    Public Sub New(dashboardRepo As DashboardRepository)
        _dashboardRepo = dashboardRepo
    End Sub

    Public Function ObtenerEstadisticasAdmin() As DashboardAdminStats
        Return _dashboardRepo.ObtenerEstadisticasAdmin()
    End Function

    Public Function ObtenerReservasHoyCanchero() As List(Of DashboardReservaHoy)
        Return _dashboardRepo.ObtenerReservasHoyCanchero()
    End Function

    Public Function ObtenerProximaActividadProfesor(idProfesor As Integer) As DashboardActividadProxima
        If idProfesor <= 0 Then Return Nothing
        Return _dashboardRepo.ObtenerProximaActividadProfesor(idProfesor)
    End Function
End Class
