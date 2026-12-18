Namespace Entidades
    Public Class Rol
        Public Property Id_rol As Integer
        Public Property Nombre_Rol As String
        Public Property Descripcion As String

        Public Sub New()
        End Sub

        Public Sub New(id As Integer, nombre As String, Optional desc As String = "")
            Me.Id_rol = id
            Me.Nombre_Rol = nombre
            Me.Descripcion = desc
        End Sub

        Public Overrides Function ToString() As String
            Return Nombre_Rol
        End Function
    End Class
End Namespace
