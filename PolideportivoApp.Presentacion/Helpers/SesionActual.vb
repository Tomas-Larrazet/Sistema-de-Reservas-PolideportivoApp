Imports PolideportivoApp.Datos.Entidades

Namespace Helpers
    Public Class SesionActual
        Public Shared Property UsuarioLogueado As Usuario

        Public Shared ReadOnly Property EstaAutenticado As Boolean
            Get
                Return UsuarioLogueado IsNot Nothing
            End Get
        End Property

        Public Shared ReadOnly Property EsAdministrador As Boolean
            Get
                Return UsuarioLogueado IsNot Nothing AndAlso UsuarioLogueado.Nombre_Rol.ToUpper() = "ADMINISTRADOR"
            End Get
        End Property

        Public Shared Sub CerrarSesion()
            UsuarioLogueado = Nothing
        End Sub
    End Class
End Namespace
