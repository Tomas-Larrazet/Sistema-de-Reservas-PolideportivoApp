Imports System

Namespace Entidades
    Public Class ReporteReservaItem
        Public Property Id_reserva As Integer
        Public Property Fecha_Creacion As DateTime
        Public Property Nombre_Cliente As String
        Public Property Telefono_Cliente As String
        Public Property Estado As String
        Public Property Monto_Total As Decimal
        Public Property Creador_Reserva As String
        Public Property Cancha As String
        Public Property Deporte As String
        Public Property Fecha_Reserva As DateTime
        Public Property Hora_Inicio As TimeSpan
        Public Property Hora_Fin As TimeSpan

        Public ReadOnly Property HorarioFormateado As String
            Get
                Return String.Format("{0:00}:{1:00} - {2:00}:{3:00}", Hora_Inicio.Hours, Hora_Inicio.Minutes, Hora_Fin.Hours, Hora_Fin.Minutes)
            End Get
        End Property
    End Class

    Public Class EstadisticaEstadoItem
        Public Property Estado As String
        Public Property Cantidad_Reservas As Integer
        Public Property Monto_Total_Facturado As Decimal
    End Class

    Public Class RankingCanchaItem
        Public Property Cancha As String
        Public Property Deporte As String
        Public Property Total_Turnos_Reservados As Integer
        Public Property Total_Recaudado As Decimal
    End Class

    Public Class ReporteClienteItem
        Public Property Nombre_Cliente As String
        Public Property Telefono_Cliente As String
        Public Property Total_Reservas As Integer
        Public Property Reservas_Efectivas As Integer
        Public Property Reservas_Canceladas As Integer
        Public Property Total_Gastado As Decimal
    End Class
End Namespace
