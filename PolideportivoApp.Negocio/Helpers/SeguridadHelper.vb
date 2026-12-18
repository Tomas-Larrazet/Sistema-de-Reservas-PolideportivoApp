Imports System
Imports System.Security.Cryptography
Imports System.Text

Namespace Helpers
    ''' <summary>
    ''' Provee utilidades criptográficas para el cifrado de credenciales.
    ''' </summary>
    Public Class SeguridadHelper
        ''' <summary>
        ''' Calcula el hash SHA-256 en formato hexadecimal (64 caracteres) de una cadena.
        ''' </summary>
        Public Shared Function HashSHA256(texto As String) As String
            If String.IsNullOrEmpty(texto) Then Return String.Empty

            Using sha As SHA256 = SHA256.Create()
                Dim bytes As Byte() = Encoding.UTF8.GetBytes(texto)
                Dim hash As Byte() = sha.ComputeHash(bytes)
                Dim sb As New StringBuilder(hash.Length * 2)
                For Each b As Byte In hash
                    sb.Append(b.ToString("x2"))
                Next
                Return sb.ToString()
            End Using
        End Function
    End Class
End Namespace
