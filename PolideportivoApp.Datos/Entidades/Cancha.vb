Imports System

Namespace Entidades
    Public Class Cancha
        Public Property Id_cancha As Integer
        Public Property Nombre As String
        Public Property Descripcion As String
        Public Property Precio_Hora As Decimal
        Public Property Ubicacion As String
        Public Property Id_tipo_deporte As Integer
        Public Property NombreDeporte As String
        Public Property Estado As String
        Public Property Fecha_Alta As DateTime

        Public Sub New()
            Estado = "Activa"
            Fecha_Alta = DateTime.Now
        End Sub

        Public Overrides Function ToString() As String
            Return Nombre & " (" & NombreDeporte & " - $" & Precio_Hora.ToString("N2") & "/h)"
        End Function
    End Class
End Namespace
