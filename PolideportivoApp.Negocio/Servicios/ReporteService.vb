Imports System
Imports System.Collections.Generic
Imports PolideportivoApp.Datos
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio.Excepciones

Public Class ReporteService
    Private ReadOnly _reporteRepo As ReporteRepository

    Public Sub New()
        _reporteRepo = New ReporteRepository()
    End Sub

    Public Sub New(reporteRepo As ReporteRepository)
        _reporteRepo = reporteRepo
    End Sub

    Private Sub ValidarRangoFechas(fechaDesde As Nullable(Of DateTime), fechaHasta As Nullable(Of DateTime))
        If fechaDesde.HasValue AndAlso fechaHasta.HasValue Then
            If fechaDesde.Value.Date > fechaHasta.Value.Date Then
                Throw New ValidacionException("La 'Fecha Desde' no puede ser posterior a la 'Fecha Hasta'.")
            End If
        End If
    End Sub

    Public Function ObtenerReservasFiltradas(fechaDesde As Nullable(Of DateTime),
                                             fechaHasta As Nullable(Of DateTime),
                                             estado As String,
                                             idCancha As Integer,
                                             idTipoDeporte As Integer,
                                             criterioCliente As String) As List(Of ReporteReservaItem)
        ValidarRangoFechas(fechaDesde, fechaHasta)
        Return _reporteRepo.ObtenerReservasFiltradas(fechaDesde, fechaHasta, estado, idCancha, idTipoDeporte, criterioCliente)
    End Function

    Public Function ObtenerEstadisticasPorEstado(fechaDesde As Nullable(Of DateTime),
                                                 fechaHasta As Nullable(Of DateTime)) As List(Of EstadisticaEstadoItem)
        ValidarRangoFechas(fechaDesde, fechaHasta)
        Return _reporteRepo.ObtenerEstadisticasPorEstado(fechaDesde, fechaHasta)
    End Function

    Public Function ObtenerRankingCanchas(fechaDesde As Nullable(Of DateTime),
                                          fechaHasta As Nullable(Of DateTime)) As List(Of RankingCanchaItem)
        ValidarRangoFechas(fechaDesde, fechaHasta)
        Return _reporteRepo.ObtenerRankingCanchas(fechaDesde, fechaHasta)
    End Function

    Public Function ObtenerReservasPorCliente(criterio As String) As List(Of ReporteClienteItem)
        Return _reporteRepo.ObtenerReservasPorCliente(criterio)
    End Function
End Class
