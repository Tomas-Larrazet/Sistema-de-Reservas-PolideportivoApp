Imports System
Imports System.Collections.Generic

Namespace Entidades

    Public Class DashboardAdminStats
        Public Property GananciasMes As Decimal
        Public Property TotalReservasMes As Integer
        Public Property FranjaHorariaMasReservada As String
        Public Property TotalReservasHora As Integer
        Public Property CanchaMasReservada As String
        Public Property TipoDeporteCancha As String
        Public Property TotalReservasCancha As Integer
        Public Property GananciasPorDeporte As List(Of DashboardItemGrafico)
        Public Property TopHoras As List(Of DashboardItemGrafico)
        Public Property TopCanchas As List(Of DashboardItemGrafico)

        Public Sub New()
            GananciasPorDeporte = New List(Of DashboardItemGrafico)()
            TopHoras = New List(Of DashboardItemGrafico)()
            TopCanchas = New List(Of DashboardItemGrafico)()
        End Sub
    End Class

    Public Class DashboardItemGrafico
        Public Property Etiqueta As String
        Public Property Valor As Decimal
        Public Property Porcentaje As Decimal
    End Class

    Public Class DashboardReservaHoy
        Public Property Id_reserva As Integer
        Public Property NombreCliente As String
        Public Property Telefono_Cliente As String
        Public Property NombreCancha As String
        Public Property TipoDeporte As String
        Public Property Hora_Inicio As TimeSpan
        Public Property Hora_Fin As TimeSpan
        Public Property Estado As String

        Public ReadOnly Property HorarioFormato As String
            Get
                Return Hora_Inicio.ToString("hh\:mm") & " - " & Hora_Fin.ToString("hh\:mm")
            End Get
        End Property
    End Class

    Public Class DashboardActividadProxima
        Public Property Nombre As String
        Public Property Descripcion As String
        Public Property NombreCancha As String
        Public Property TipoDeporte As String
        Public Property Dia_Semana As String
        Public Property Hora_Inicio As TimeSpan
        Public Property Hora_Fin As TimeSpan
        Public Property Fecha_Inicio As DateTime
        Public Property Fecha_Fin As DateTime

        Public ReadOnly Property HorarioFormato As String
            Get
                Return Dia_Semana & " de " & Hora_Inicio.ToString("hh\:mm") & " a " & Hora_Fin.ToString("hh\:mm")
            End Get
        End Property
    End Class

End Namespace
