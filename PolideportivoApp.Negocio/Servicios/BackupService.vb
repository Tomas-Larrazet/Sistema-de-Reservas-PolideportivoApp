Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports PolideportivoApp.Datos
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio.Excepciones
Imports PolideportivoApp.Negocio.Helpers

''' <summary>
''' Servicio de negocio para la generación de respaldos de base de datos con doble autorización (Admin + Gerente).
''' </summary>
Public Class BackupService
    Public Function ValidarClaveGerente(clave As String) As Boolean
        If String.IsNullOrEmpty(clave) Then Return False

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Seguridad_Usuario", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Accion", "VALIDAR_ROL")
                cmd.Parameters.AddWithValue("@Nombre_Rol", "GERENTE")
                cmd.Parameters.AddWithValue("@Contrasena", SeguridadHelper.HashSHA256(clave))

                con.Open()
                Dim res = cmd.ExecuteScalar()
                If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then
                    Return Convert.ToInt32(res) = 1
                End If
                Return False
            End Using
        End Using
    End Function

    Public Function ValidarClaveAdmin(idUsuario As Integer, clave As String) As Boolean
        If String.IsNullOrEmpty(clave) Then
            Return False
        End If

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Seguridad_Usuario", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Accion", "VALIDAR_ROL")
                cmd.Parameters.AddWithValue("@Nombre_Rol", "ADMINISTRADOR")
                If idUsuario > 0 Then
                    cmd.Parameters.AddWithValue("@Id_usuario", idUsuario)
                Else
                    cmd.Parameters.AddWithValue("@Id_usuario", DBNull.Value)
                End If
                cmd.Parameters.AddWithValue("@Contrasena", SeguridadHelper.HashSHA256(clave))

                con.Open()
                Dim res = cmd.ExecuteScalar()
                If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then
                    Return Convert.ToInt32(res) = 1
                End If
                Return False
            End Using
        End Using
    End Function

    Public Function RealizarBackup(rutaArchivo As String, idUsuario As Integer, claveAdmin As String, claveGerente As String, descripcion As String, Optional rolUsuarioActual As String = "ADMINISTRADOR") As Boolean
        If String.IsNullOrWhiteSpace(rutaArchivo) Then
            Throw New ValidacionException("La ruta del archivo de backup es obligatoria.")
        End If

        If String.IsNullOrWhiteSpace(claveAdmin) Then
            Throw New ValidacionException("Debe ingresar la contrasena de Administrador para autorizar el respaldo.")
        End If

        Dim idAdminValidar As Integer = If(Not String.IsNullOrEmpty(rolUsuarioActual) AndAlso rolUsuarioActual.ToUpper() = "ADMINISTRADOR", idUsuario, 0)
        If Not ValidarClaveAdmin(idAdminValidar, claveAdmin) Then
            Throw New ValidacionException("Contrasena de Administrador incorrecta. Operacion no autorizada.")
        End If

        If String.IsNullOrWhiteSpace(claveGerente) Then
            Throw New ValidacionException("Debe ingresar la contrasena del Gerente para co-autorizar el respaldo.")
        End If

        If Not ValidarClaveGerente(claveGerente) Then
            Throw New ValidacionException("Contrasena de Gerente incorrecta. Se requiere co-autorizacion del Gerente.")
        End If

        If String.IsNullOrWhiteSpace(descripcion) OrElse descripcion.Trim().Length < 5 Then
            Throw New ValidacionException("Debe ingresar una descripcion o motivo del backup de al menos 5 caracteres.")
        End If

        Dim dir = Path.GetDirectoryName(rutaArchivo)
        If Not String.IsNullOrEmpty(dir) AndAlso Not Directory.Exists(dir) Then
            Directory.CreateDirectory(dir)
        End If

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            con.Open()
            Try
                EjecutarBackupSql(con, rutaArchivo)
            Catch ex As SqlException When ex.Number = 3201 OrElse ex.Message.Contains("Operating system error 5") OrElse ex.Message.Contains("Acceso denegado")
                ' Si el servicio SQL Server no tiene permiso en la carpeta elegida (ej. perfil de usuario),
                ' respaldar en una carpeta puente accesible y mover el archivo con permisos del usuario actual.
                Dim carpetaPuente As String = "C:\Users\Public\Backups_Polideportivo_Temp"
                If Not Directory.Exists(carpetaPuente) Then
                    Directory.CreateDirectory(carpetaPuente)
                End If
                Dim rutaTemp As String = Path.Combine(carpetaPuente, Path.GetFileName(rutaArchivo))
                Try
                    EjecutarBackupSql(con, rutaTemp)
                    File.Copy(rutaTemp, rutaArchivo, True)
                Finally
                    If File.Exists(rutaTemp) Then
                        Try
                            File.Delete(rutaTemp)
                        Catch
                        End Try
                    End If
                End Try
            End Try
        End Using

        ' Registrar en el historial de backups
        Try
            Dim fi As New FileInfo(rutaArchivo)
            Dim tamMb As Decimal = If(fi.Exists, Math.Round(CDec(fi.Length / (1024.0 * 1024.0)), 2), 0D)
            RegistrarHistorial(idUsuario, rutaArchivo, Path.GetFileName(rutaArchivo), tamMb, descripcion.Trim())
        Catch
            ' Si falla el registro en la tabla de historial, el backup físico ya se completó
        End Try

        Return True
    End Function

    Private Sub EjecutarBackupSql(con As SqlConnection, rutaDestino As String)
        Dim rutaEscapada = rutaDestino.Replace("'", "''")
        Dim consultaSql As String = "BACKUP DATABASE [PolideportivoDB] TO DISK = N'" & rutaEscapada & "' WITH FORMAT, INIT, NAME = N'PolideportivoDB-Completo', SKIP, NOREWIND, NOUNLOAD, STATS = 10;"
        Using cmd As New SqlCommand(consultaSql, con)
            cmd.CommandTimeout = 300
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ''' <summary>
    ''' Restaura la base de datos PolideportivoDB desde un archivo .bak con doble autorización (Admin + Gerente).
    ''' </summary>
    Public Function RestaurarBackup(rutaArchivo As String, idUsuario As Integer, claveAdmin As String, claveGerente As String, Optional rolUsuarioActual As String = "ADMINISTRADOR") As Boolean
        Dim rolUpper As String = If(rolUsuarioActual, "").Trim().ToUpper()
        If rolUpper <> "ADMINISTRADOR" AndAlso rolUpper <> "GERENTE" Then
            Throw New ValidacionException("Solo el Administrador o el Gerente están autorizados para restaurar la base de datos.")
        End If

        If String.IsNullOrWhiteSpace(rutaArchivo) Then
            Throw New ValidacionException("Debe seleccionar el archivo .bak a restaurar.")
        End If

        If Not File.Exists(rutaArchivo) Then
            Throw New ValidacionException("El archivo de respaldo seleccionado no existe en disco.")
        End If

        If Not rutaArchivo.EndsWith(".bak", StringComparison.OrdinalIgnoreCase) Then
            Throw New ValidacionException("El archivo seleccionado debe tener extensión .bak.")
        End If

        If String.IsNullOrWhiteSpace(claveAdmin) Then
            Throw New ValidacionException("Debe ingresar la contraseña de Administrador para autorizar la restauración.")
        End If

        Dim idAdminValidar As Integer = If(rolUpper = "ADMINISTRADOR", idUsuario, 0)
        If Not ValidarClaveAdmin(idAdminValidar, claveAdmin) Then
            Throw New ValidacionException("Contraseña de Administrador incorrecta. Operación no autorizada.")
        End If

        If String.IsNullOrWhiteSpace(claveGerente) Then
            Throw New ValidacionException("Debe ingresar la contraseña de Gerente para co-autorizar la restauración.")
        End If

        If Not ValidarClaveGerente(claveGerente) Then
            Throw New ValidacionException("Contraseña de Gerente incorrecta. Se requiere co-autorización del Gerente.")
        End If

        Dim rutaParaSql As String = rutaArchivo
        Dim archivoTemporal As String = Nothing

        If Not rutaArchivo.StartsWith("C:\Users\Public\", StringComparison.OrdinalIgnoreCase) Then
            Dim carpetaPuente As String = "C:\Users\Public\Backups_Polideportivo_Temp"
            If Not Directory.Exists(carpetaPuente) Then
                Directory.CreateDirectory(carpetaPuente)
            End If
            archivoTemporal = Path.Combine(carpetaPuente, "Restore_" & Guid.NewGuid().ToString("N").Substring(0, 8) & ".bak")
            File.Copy(rutaArchivo, archivoTemporal, True)
            rutaParaSql = archivoTemporal
        End If

        Try
            SqlConnection.ClearAllPools()
            Dim csBuilder As New SqlConnectionStringBuilder(ConexionBD.ObtenerCadena())
            csBuilder.InitialCatalog = "master"
            csBuilder.Pooling = False

            Using con As New SqlConnection(csBuilder.ConnectionString)
                con.Open()
                Dim rutaEscapada = rutaParaSql.Replace("'", "''")
                Try
                    Using cmdSingle As New SqlCommand("ALTER DATABASE [PolideportivoDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;", con)
                        cmdSingle.CommandTimeout = 60
                        cmdSingle.ExecuteNonQuery()
                    End Using

                    Using cmdRestore As New SqlCommand("RESTORE DATABASE [PolideportivoDB] FROM DISK = N'" & rutaEscapada & "' WITH REPLACE;", con)
                        cmdRestore.CommandTimeout = 300
                        cmdRestore.ExecuteNonQuery()
                    End Using
                Finally
                    Try
                        Using cmdMulti As New SqlCommand("ALTER DATABASE [PolideportivoDB] SET MULTI_USER;", con)
                            cmdMulti.CommandTimeout = 60
                            cmdMulti.ExecuteNonQuery()
                        End Using
                    Catch
                    End Try
                End Try
            End Using
        Finally
            If Not String.IsNullOrEmpty(archivoTemporal) AndAlso File.Exists(archivoTemporal) Then
                Try
                    File.Delete(archivoTemporal)
                Catch
                End Try
            End If
        End Try

        Return True
    End Function

    Public Function RegistrarHistorial(idUsuario As Integer, rutaArchivo As String, nombreArchivo As String, tamanoMb As Decimal, descripcion As String) As Integer
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Historial_Backup", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "A")
                cmd.Parameters.AddWithValue("@Id_usuario", idUsuario)
                cmd.Parameters.AddWithValue("@Ruta_Archivo", rutaArchivo)
                cmd.Parameters.AddWithValue("@Nombre_Archivo", nombreArchivo)
                cmd.Parameters.AddWithValue("@Tamano_MB", tamanoMb)
                cmd.Parameters.AddWithValue("@Descripcion", descripcion)

                con.Open()
                Dim res = cmd.ExecuteScalar()
                If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then
                    Return Convert.ToInt32(res)
                End If
                Return 0
            End Using
        End Using
    End Function

    Public Function ListarHistorial() As List(Of HistorialBackupItem)
        Dim lista As New List(Of HistorialBackupItem)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Historial_Backup", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "L")
                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim item As New HistorialBackupItem()
                        item.Id_backup = Convert.ToInt32(dr("Id_backup"))
                        item.Fecha_Hora = Convert.ToDateTime(dr("Fecha_Hora"))
                        item.Nombre_Archivo = dr("Nombre_Archivo").ToString()
                        item.Ruta_Archivo = dr("Ruta_Archivo").ToString()
                        If Not Convert.IsDBNull(dr("Tamano_MB")) Then
                            item.Tamano_MB = Convert.ToDecimal(dr("Tamano_MB"))
                        End If
                        item.Descripcion = dr("Descripcion").ToString()
                        item.UsuarioResponsable = dr("UsuarioResponsable").ToString()
                        item.EmailUsuario = dr("EmailUsuario").ToString()
                        lista.Add(item)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function
End Class
