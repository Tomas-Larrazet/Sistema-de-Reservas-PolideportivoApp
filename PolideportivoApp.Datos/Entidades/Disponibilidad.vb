Imports System

Namespace Entidades
    Public Class Disponibilidad
        Public Property Id_disponibilidad As Integer
        Public Property Id_cancha As Integer
        Public Property Dia_Semana As String
        Public Property Hora_Inicio As TimeSpan
        Public Property Hora_Fin As TimeSpan
        Public Property Disponible As Boolean
        Public Property Precio_Hora As Decimal

        Public Sub New()
            Disponible = True
        End Sub

        Public ReadOnly Property HorarioFormateado As String
            Get
                Return Hora_Inicio.ToString("hh\:mm") & " - " & Hora_Fin.ToString("hh\:mm")
            End Get
        End Property

        Public Overrides Function ToString() As String
            Return Dia_Semana & " " & HorarioFormateado
        End Function
    End Class
End Namespace
