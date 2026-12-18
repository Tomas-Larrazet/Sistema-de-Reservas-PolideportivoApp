Imports System

Namespace Entidades
    Public Class Reserva
        Public Property Id_reserva As Integer
        Public Property Nombre_Cliente As String
        Public Property Telefono_Cliente As String
        Public Property Id_usuario_creador As Integer
        Public Property UsuarioRegistro As String
        Public Property Estado As String
        Public Property Monto_Total As Decimal
        Public Property Fecha_Creacion As DateTime

        ' Datos del detalle plano para vistas de grilla
        Public Property Id_disponibilidad As Integer
        Public Property Fecha_Reserva As DateTime
        Public Property NombreCancha As String
        Public Property TipoDeporte As String
        Public Property Hora_Inicio As TimeSpan
        Public Property Hora_Fin As TimeSpan

        Public Sub New()
            Estado = "Pendiente"
            Monto_Total = 0
            Fecha_Creacion = DateTime.Now
        End Sub

        Public ReadOnly Property HorarioFormateado As String
            Get
                Return Hora_Inicio.ToString("hh\:mm") & " - " & Hora_Fin.ToString("hh\:mm")
            End Get
        End Property

        Public Overrides Function ToString() As String
            Return "Reserva #" & Id_reserva.ToString() & " - " & Nombre_Cliente & " (" & Estado & ")"
        End Function
    End Class
End Namespace
