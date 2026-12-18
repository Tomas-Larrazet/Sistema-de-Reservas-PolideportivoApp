Imports System

Namespace Entidades
    Public Class Actividad
        Public Property Id_actividad As Integer
        Public Property Id_profesor As Integer
        Public Property NombreProfesor As String
        Public Property Id_cancha As Integer
        Public Property NombreCancha As String
        Public Property NombreDeporte As String
        Public Property Nombre As String
        Public Property Descripcion As String
        Public Property Dia_Semana As String
        Public Property Hora_Inicio As TimeSpan
        Public Property Hora_Fin As TimeSpan
        Public Property Fecha_Inicio As DateTime
        Public Property Fecha_Fin As DateTime
        Public Property Estado As String

        Public Sub New()
            Estado = "Activa"
            Fecha_Inicio = DateTime.Today
            Fecha_Fin = DateTime.Today.AddMonths(3)
        End Sub

        Public ReadOnly Property HorarioFormateado As String
            Get
                Return Hora_Inicio.ToString("hh\:mm") & " - " & Hora_Fin.ToString("hh\:mm")
            End Get
        End Property

        Public Overrides Function ToString() As String
            Return Nombre & " (" & Dia_Semana & " " & HorarioFormateado & ")"
        End Function
    End Class
End Namespace
