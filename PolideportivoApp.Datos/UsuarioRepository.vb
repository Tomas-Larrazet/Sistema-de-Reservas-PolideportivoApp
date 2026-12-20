Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports PolideportivoApp.Datos.Entidades

Public Class UsuarioRepository
    Public Function Insertar(usuario As Usuario) As Integer
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Usuario", con)
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@Operacion", "A")
                cmd.Parameters.AddWithValue("@Dni", If(usuario.Dni, "").Trim())
                cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre)
                cmd.Parameters.AddWithValue("@Apellido", usuario.Apellido)
                cmd.Parameters.AddWithValue("@Email", usuario.Email)
                cmd.Parameters.AddWithValue("@Contrasena", usuario.Contrasena)
                If String.IsNullOrEmpty(usuario.Telefono) Then
                    cmd.Parameters.AddWithValue("@Telefono", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono)
                End If
                cmd.Parameters.AddWithValue("@Pregunta_Seguridad", usuario.Pregunta_Seguridad)
                cmd.Parameters.AddWithValue("@Respuesta_Seguridad", usuario.Respuesta_Seguridad)
                cmd.Parameters.AddWithValue("@Id_rol", usuario.Id_rol)
                cmd.Parameters.AddWithValue("@Activo", 1)

                con.Open()
                Dim nuevoId = cmd.ExecuteScalar()
                If nuevoId IsNot Nothing AndAlso Not Convert.IsDBNull(nuevoId) Then
                    Return Convert.ToInt32(nuevoId)
                End If
                Return 0
            End Using
        End Using
    End Function

    Public Function Modificar(usuario As Usuario) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Usuario", con)
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@Operacion", "M")
                cmd.Parameters.AddWithValue("@Id_usuario", usuario.Id_usuario)
                cmd.Parameters.AddWithValue("@Dni", If(usuario.Dni, "").Trim())
                cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre)
                cmd.Parameters.AddWithValue("@Apellido", usuario.Apellido)
                cmd.Parameters.AddWithValue("@Email", usuario.Email)
                If String.IsNullOrEmpty(usuario.Contrasena) Then
                    cmd.Parameters.AddWithValue("@Contrasena", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@Contrasena", usuario.Contrasena)
                End If
                If String.IsNullOrEmpty(usuario.Telefono) Then
                    cmd.Parameters.AddWithValue("@Telefono", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@Telefono", usuario.Telefono)
                End If
                cmd.Parameters.AddWithValue("@Pregunta_Seguridad", usuario.Pregunta_Seguridad)
                cmd.Parameters.AddWithValue("@Respuesta_Seguridad", usuario.Respuesta_Seguridad)
                cmd.Parameters.AddWithValue("@Id_rol", usuario.Id_rol)
                cmd.Parameters.AddWithValue("@Activo", usuario.Activo)

                con.Open()
                cmd.ExecuteNonQuery()
                Return True
            End Using
        End Using
    End Function

    Public Function DarDeBajaLogica(idUsuario As Integer) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Usuario", con)
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@Operacion", "B")
                cmd.Parameters.AddWithValue("@Id_usuario", idUsuario)

                con.Open()
                cmd.ExecuteNonQuery()
                Return True
            End Using
        End Using
    End Function

    Public Function Buscar(criterio As String, soloActivos As Boolean) As List(Of Usuario)
        Dim lista As New List(Of Usuario)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Usuario", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "L")

                If String.IsNullOrEmpty(criterio) OrElse String.IsNullOrEmpty(criterio.Trim()) Then
                    cmd.Parameters.AddWithValue("@Criterio", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@Criterio", criterio.Trim())
                End If
                cmd.Parameters.AddWithValue("@SoloActivos", soloActivos)

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim u As New Usuario()
                        u.Id_usuario = Convert.ToInt32(dr("Id_usuario"))
                        u.Dni = If(Convert.IsDBNull(dr("Dni")), "", dr("Dni").ToString())
                        u.Nombre = dr("Nombre").ToString()
                        u.Apellido = dr("Apellido").ToString()
                        u.Email = dr("Email").ToString()
                        If Convert.IsDBNull(dr("Telefono")) Then
                            u.Telefono = ""
                        Else
                            u.Telefono = dr("Telefono").ToString()
                        End If
                        u.Pregunta_Seguridad = dr("Pregunta_Seguridad").ToString()
                        u.Respuesta_Seguridad = dr("Respuesta_Seguridad").ToString()
                        u.Fecha_Registro = Convert.ToDateTime(dr("Fecha_Registro"))
                        u.Id_rol = Convert.ToInt32(dr("Id_rol"))
                        u.Nombre_Rol = dr("Nombre_Rol").ToString()
                        u.Activo = Convert.ToBoolean(dr("Activo"))

                        lista.Add(u)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function

    Public Function ObtenerPorId(idUsuario As Integer) As Usuario
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Usuario", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "O")
                cmd.Parameters.AddWithValue("@Id_usuario", idUsuario)

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        Dim u As New Usuario()
                        u.Id_usuario = Convert.ToInt32(dr("Id_usuario"))
                        u.Dni = If(Convert.IsDBNull(dr("Dni")), "", dr("Dni").ToString())
                        u.Nombre = dr("Nombre").ToString()
                        u.Apellido = dr("Apellido").ToString()
                        u.Email = dr("Email").ToString()
                        If Convert.IsDBNull(dr("Telefono")) Then
                            u.Telefono = ""
                        Else
                            u.Telefono = dr("Telefono").ToString()
                        End If
                        u.Pregunta_Seguridad = dr("Pregunta_Seguridad").ToString()
                        u.Respuesta_Seguridad = dr("Respuesta_Seguridad").ToString()
                        u.Fecha_Registro = Convert.ToDateTime(dr("Fecha_Registro"))
                        u.Id_rol = Convert.ToInt32(dr("Id_rol"))
                        u.Nombre_Rol = dr("Nombre_Rol").ToString()
                        u.Activo = Convert.ToBoolean(dr("Activo"))
                        Return u
                    End If
                End Using
            End Using
        End Using

        Return Nothing
    End Function

    Public Function VerificarDniExiste(dni As String, Optional idUsuarioExcluir As Integer = 0) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Usuario", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "D")
                cmd.Parameters.AddWithValue("@Dni", dni.Trim())
                cmd.Parameters.AddWithValue("@Id_usuario", idUsuarioExcluir)

                con.Open()
                Dim resultado = cmd.ExecuteScalar()
                If resultado IsNot Nothing AndAlso Not Convert.IsDBNull(resultado) Then
                    Return Convert.ToInt32(resultado) = 1
                End If
                Return False
            End Using
        End Using
    End Function

    Public Function VerificarEmailExiste(email As String, Optional idUsuarioExcluir As Integer = 0) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Usuario", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "E")
                cmd.Parameters.AddWithValue("@Email", email.Trim())
                cmd.Parameters.AddWithValue("@Id_usuario", idUsuarioExcluir)

                con.Open()
                Dim resultado = cmd.ExecuteScalar()
                If resultado IsNot Nothing AndAlso Not Convert.IsDBNull(resultado) Then
                    Return Convert.ToInt32(resultado) = 1
                End If
                Return False
            End Using
        End Using
    End Function

    Public Function Login(email As String, contrasena As String) As Usuario
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Seguridad_Usuario", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Accion", "LOGIN")
                cmd.Parameters.AddWithValue("@Email", email.Trim())
                cmd.Parameters.AddWithValue("@Contrasena", contrasena)

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        Dim u As New Usuario()
                        u.Id_usuario = Convert.ToInt32(dr("Id_usuario"))
                        u.Dni = If(Convert.IsDBNull(dr("Dni")), "", dr("Dni").ToString())
                        u.Nombre = dr("Nombre").ToString()
                        u.Apellido = dr("Apellido").ToString()
                        u.Email = dr("Email").ToString()
                        If Convert.IsDBNull(dr("Telefono")) Then
                            u.Telefono = ""
                        Else
                            u.Telefono = dr("Telefono").ToString()
                        End If
                        u.Id_rol = Convert.ToInt32(dr("Id_rol"))
                        u.Nombre_Rol = dr("Nombre_Rol").ToString()
                        u.Activo = Convert.ToBoolean(dr("Activo"))
                        Return u
                    End If
                End Using
            End Using
        End Using

        Return Nothing
    End Function

    Public Function ObtenerPreguntaSeguridad(email As String, ByRef idUsuario As Integer, ByRef pregunta As String, ByRef nombre As String) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Seguridad_Usuario", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Accion", "PREGUNTA")
                cmd.Parameters.AddWithValue("@Email", email.Trim())

                Dim pPregunta As New SqlParameter("@PreguntaSeguridad", SqlDbType.VarChar, 255)
                pPregunta.Direction = ParameterDirection.Output
                cmd.Parameters.Add(pPregunta)

                Dim pId As New SqlParameter("@IdUsuarioOut", SqlDbType.Int)
                pId.Direction = ParameterDirection.Output
                cmd.Parameters.Add(pId)

                Dim pNombre As New SqlParameter("@NombreOut", SqlDbType.VarChar, 100)
                pNombre.Direction = ParameterDirection.Output
                cmd.Parameters.Add(pNombre)

                con.Open()
                cmd.ExecuteNonQuery()

                If pId.Value IsNot Nothing AndAlso Not Convert.IsDBNull(pId.Value) Then
                    idUsuario = Convert.ToInt32(pId.Value)
                    pregunta = If(pPregunta.Value IsNot Nothing, pPregunta.Value.ToString(), "")
                    nombre = If(pNombre.Value IsNot Nothing, pNombre.Value.ToString(), "")
                    Return True
                End If
                Return False
            End Using
        End Using
    End Function

    Public Function RestablecerContrasena(idUsuario As Integer, respuestaSeguridad As String, nuevaContrasena As String) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Seguridad_Usuario", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Accion", "RESET")
                cmd.Parameters.AddWithValue("@Id_usuario", idUsuario)
                cmd.Parameters.AddWithValue("@Respuesta", respuestaSeguridad.Trim())
                cmd.Parameters.AddWithValue("@Contrasena", nuevaContrasena)

                Dim pExito As New SqlParameter("@Exito", SqlDbType.Bit)
                pExito.Direction = ParameterDirection.Output
                cmd.Parameters.Add(pExito)

                con.Open()
                cmd.ExecuteNonQuery()

                If pExito.Value IsNot Nothing AndAlso Not Convert.IsDBNull(pExito.Value) Then
                    Return Convert.ToBoolean(pExito.Value)
                End If
                Return False
            End Using
        End Using
    End Function
End Class
