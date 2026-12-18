Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports PolideportivoApp.Datos.Entidades

Public Class TipoDeporteRepository
    Public Function ListarTodos() As List(Of TipoDeporte)
        Dim lista As New List(Of TipoDeporte)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Listar_TiposDeporte", con)
                cmd.CommandType = CommandType.StoredProcedure
                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim td As New TipoDeporte()
                        td.Id_tipo_deporte = Convert.ToInt32(dr("Id_tipo_deporte"))
                        td.Nombre = dr("Nombre").ToString()
                        If Not Convert.IsDBNull(dr("Descripcion")) Then
                            td.Descripcion = dr("Descripcion").ToString()
                        End If
                        lista.Add(td)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function
End Class
