Imports System

Namespace Entidades
    Public Class DetalleReserva
        Public Property Id_detalle_reserva As Integer
        Public Property Id_reserva As Integer
        Public Property Id_disponibilidad As Integer
        Public Property Fecha_Reserva As DateTime
        Public Property Precio As Decimal

        Public Sub New()
            Precio = 0
        End Sub
    End Class
End Namespace
