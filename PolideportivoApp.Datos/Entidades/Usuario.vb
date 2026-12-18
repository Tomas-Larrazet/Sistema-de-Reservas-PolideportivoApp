Imports System

Namespace Entidades
    Public Class Usuario
        Public Property Id_usuario As Integer
        Public Property Dni As String
        Public Property Nombre As String
        Public Property Apellido As String
        Public Property Email As String
        Public Property Contrasena As String
        Public Property Telefono As String
        Public Property Pregunta_Seguridad As String
        Public Property Respuesta_Seguridad As String
        Public Property Fecha_Registro As DateTime
        Public Property Id_rol As Integer
        Public Property Nombre_Rol As String
        Public Property Activo As Boolean

        Public Sub New()
            Me.Activo = True
            Me.Fecha_Registro = DateTime.Now
        End Sub

        Public ReadOnly Property NombreCompleto As String
            Get
                Return (Apellido & ", " & Nombre).Trim()
            End Get
        End Property

        Public ReadOnly Property EstadoTexto As String
            Get
                If Activo Then
                    Return "Activo"
                Else
                    Return "Inactivo"
                End If
            End Get
        End Property
    End Class
End Namespace
