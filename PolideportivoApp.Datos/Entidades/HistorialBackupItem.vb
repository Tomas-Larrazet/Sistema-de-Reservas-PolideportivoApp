Imports System

Namespace Entidades
    Public Class HistorialBackupItem
        Public Property Id_backup As Integer
        Public Property Fecha_Hora As DateTime
        Public Property Nombre_Archivo As String
        Public Property Ruta_Archivo As String
        Public Property Tamano_MB As Decimal
        Public Property Descripcion As String
        Public Property UsuarioResponsable As String
        Public Property EmailUsuario As String
    End Class
End Namespace
