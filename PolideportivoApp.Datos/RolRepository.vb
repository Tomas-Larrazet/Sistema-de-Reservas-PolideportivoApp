Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports PolideportivoApp.Datos.Entidades

Public Class RolRepository
    Public Function ListarTodos() As List(Of Rol)
        Dim lista As New List(Of Rol)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Rol", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "L")
                con.Open()

                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim rol As New Rol()
                        rol.Id_rol = Convert.ToInt32(dr("Id_rol"))
                        rol.Nombre_Rol = dr("Nombre_Rol").ToString()
                        If Convert.IsDBNull(dr("Descripcion")) Then
                            rol.Descripcion = ""
                        Else
                            rol.Descripcion = dr("Descripcion").ToString()
                        End If
                        lista.Add(rol)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function
End Class
