Imports System
Imports System.Configuration
Imports System.Data.SqlClient

''' <summary>
''' Administra la obtención de cadenas de conexión y apertura de conexiones hacia SQL Server.
''' </summary>
Public Class ConexionBD
    Private Shared ReadOnly CadenaConexionPorDefecto As String = "Data Source=.\SQLEXPRESS;Initial Catalog=PolideportivoDB;Integrated Security=True;Encrypt=False"

    Public Shared Function ObtenerCadena() As String
        Try
            Dim configuracion = ConfigurationManager.ConnectionStrings("PolideportivoDB")
            If configuracion IsNot Nothing AndAlso Not String.IsNullOrEmpty(configuracion.ConnectionString) Then
                Return configuracion.ConnectionString
            End If
        Catch ex As Exception
            ' Si falla la lectura del config, se usa la cadena por defecto
        End Try
        Return CadenaConexionPorDefecto
    End Function

    Public Shared Function ObtenerConexion() As SqlConnection
        Dim con As New SqlConnection(ObtenerCadena())
        Return con
    End Function

    Public Shared Function ProbarConexion(ByRef mensajeError As String) As Boolean
        Try
            Using con As SqlConnection = ObtenerConexion()
                con.Open()
                mensajeError = String.Empty
                Return True
            End Using
        Catch ex As Exception
            mensajeError = ex.Message
            Return False
        End Try
    End Function
End Class
