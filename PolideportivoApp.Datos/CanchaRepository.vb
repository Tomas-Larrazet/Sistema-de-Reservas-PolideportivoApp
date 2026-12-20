Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports PolideportivoApp.Datos.Entidades

Public Class CanchaRepository
    Public Function Insertar(cancha As Cancha) As Integer
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Cancha", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "A")
                cmd.Parameters.AddWithValue("@Nombre", cancha.Nombre.Trim())
                If String.IsNullOrEmpty(cancha.Descripcion) Then
                    cmd.Parameters.AddWithValue("@Descripcion", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@Descripcion", cancha.Descripcion.Trim())
                End If
                cmd.Parameters.AddWithValue("@Precio_Hora", cancha.Precio_Hora)
                If String.IsNullOrEmpty(cancha.Ubicacion) Then
                    cmd.Parameters.AddWithValue("@Ubicacion", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@Ubicacion", cancha.Ubicacion.Trim())
                End If
                cmd.Parameters.AddWithValue("@Id_tipo_deporte", cancha.Id_tipo_deporte)
                cmd.Parameters.AddWithValue("@Estado", cancha.Estado)

                con.Open()
                Dim nuevoId = cmd.ExecuteScalar()
                If nuevoId IsNot Nothing AndAlso Not Convert.IsDBNull(nuevoId) Then
                    Return Convert.ToInt32(nuevoId)
                End If
                Return 0
            End Using
        End Using
    End Function

    Public Function Modificar(cancha As Cancha) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Cancha", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "M")
                cmd.Parameters.AddWithValue("@Id_cancha", cancha.Id_cancha)
                cmd.Parameters.AddWithValue("@Nombre", cancha.Nombre.Trim())
                If String.IsNullOrEmpty(cancha.Descripcion) Then
                    cmd.Parameters.AddWithValue("@Descripcion", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@Descripcion", cancha.Descripcion.Trim())
                End If
                cmd.Parameters.AddWithValue("@Precio_Hora", cancha.Precio_Hora)
                If String.IsNullOrEmpty(cancha.Ubicacion) Then
                    cmd.Parameters.AddWithValue("@Ubicacion", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@Ubicacion", cancha.Ubicacion.Trim())
                End If
                cmd.Parameters.AddWithValue("@Id_tipo_deporte", cancha.Id_tipo_deporte)
                cmd.Parameters.AddWithValue("@Estado", cancha.Estado)

                con.Open()
                cmd.ExecuteNonQuery()
                Return True
            End Using
        End Using
    End Function

    Public Function DarDeBaja(idCancha As Integer) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Cancha", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "B")
                cmd.Parameters.AddWithValue("@Id_cancha", idCancha)

                con.Open()
                cmd.ExecuteNonQuery()
                Return True
            End Using
        End Using
    End Function

    Public Function Listar(Optional filtroNombre As String = "", Optional filtroEstado As String = "", Optional filtroTipoDeporte As Integer = 0) As List(Of Cancha)
        Dim lista As New List(Of Cancha)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Cancha", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "L")

                If String.IsNullOrEmpty(filtroNombre) OrElse String.IsNullOrEmpty(filtroNombre.Trim()) Then
                    cmd.Parameters.AddWithValue("@FiltroNombre", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@FiltroNombre", filtroNombre.Trim())
                End If

                If String.IsNullOrEmpty(filtroEstado) OrElse filtroEstado.ToUpper() = "TODAS" OrElse filtroEstado.ToUpper() = "TODOS" Then
                    cmd.Parameters.AddWithValue("@FiltroEstado", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@FiltroEstado", filtroEstado)
                End If

                If filtroTipoDeporte > 0 Then
                    cmd.Parameters.AddWithValue("@FiltroTipoDeporte", filtroTipoDeporte)
                Else
                    cmd.Parameters.AddWithValue("@FiltroTipoDeporte", DBNull.Value)
                End If

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim c As New Cancha()
                        c.Id_cancha = Convert.ToInt32(dr("Id_cancha"))
                        c.Nombre = dr("Nombre").ToString()
                        If Not Convert.IsDBNull(dr("Descripcion")) Then c.Descripcion = dr("Descripcion").ToString()
                        c.Precio_Hora = Convert.ToDecimal(dr("Precio_Hora"))
                        If Not Convert.IsDBNull(dr("Ubicacion")) Then c.Ubicacion = dr("Ubicacion").ToString()
                        c.Id_tipo_deporte = Convert.ToInt32(dr("Id_tipo_deporte"))
                        c.NombreDeporte = dr("NombreDeporte").ToString()
                        c.Estado = dr("Estado").ToString()
                        c.Fecha_Alta = Convert.ToDateTime(dr("Fecha_Alta"))
                        lista.Add(c)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function

    Public Function ObtenerPorId(idCancha As Integer) As Cancha
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Cancha", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "O")
                cmd.Parameters.AddWithValue("@Id_cancha", idCancha)

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        Dim c As New Cancha()
                        c.Id_cancha = Convert.ToInt32(dr("Id_cancha"))
                        c.Nombre = dr("Nombre").ToString()
                        If Not Convert.IsDBNull(dr("Descripcion")) Then c.Descripcion = dr("Descripcion").ToString()
                        c.Precio_Hora = Convert.ToDecimal(dr("Precio_Hora"))
                        If Not Convert.IsDBNull(dr("Ubicacion")) Then c.Ubicacion = dr("Ubicacion").ToString()
                        c.Id_tipo_deporte = Convert.ToInt32(dr("Id_tipo_deporte"))
                        c.NombreDeporte = dr("NombreDeporte").ToString()
                        c.Estado = dr("Estado").ToString()
                        c.Fecha_Alta = Convert.ToDateTime(dr("Fecha_Alta"))
                        Return c
                    End If
                End Using
            End Using
        End Using

        Return Nothing
    End Function
End Class
