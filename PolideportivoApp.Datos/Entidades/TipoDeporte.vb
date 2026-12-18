Namespace Entidades
    Public Class TipoDeporte
        Public Property Id_tipo_deporte As Integer
        Public Property Nombre As String
        Public Property Descripcion As String

        Public Sub New()
        End Sub

        Public Sub New(id As Integer, nombre As String, Optional descripcion As String = "")
            Me.Id_tipo_deporte = id
            Me.Nombre = nombre
            Me.Descripcion = descripcion
        End Sub

        Public Overrides Function ToString() As String
            Return Nombre
        End Function
    End Class
End Namespace
