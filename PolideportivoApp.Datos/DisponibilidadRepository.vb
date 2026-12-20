Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports PolideportivoApp.Datos.Entidades

Public Class DisponibilidadRepository
    Public Function Insertar(disp As Disponibilidad) As Integer
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Disponibilidad", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "A")
                cmd.Parameters.AddWithValue("@Id_cancha", disp.Id_cancha)
                cmd.Parameters.AddWithValue("@Dia_Semana", disp.Dia_Semana)
                cmd.Parameters.AddWithValue("@Hora_Inicio", disp.Hora_Inicio)
                cmd.Parameters.AddWithValue("@Hora_Fin", disp.Hora_Fin)
                cmd.Parameters.AddWithValue("@Disponible", disp.Disponible)

                con.Open()
                Dim nuevoId = cmd.ExecuteScalar()
                If nuevoId IsNot Nothing AndAlso Not Convert.IsDBNull(nuevoId) Then
                    Return Convert.ToInt32(nuevoId)
                End If
                Return 0
            End Using
        End Using
    End Function

    Public Function Modificar(disp As Disponibilidad) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Disponibilidad", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "M")
                cmd.Parameters.AddWithValue("@Id_disponibilidad", disp.Id_disponibilidad)
                cmd.Parameters.AddWithValue("@Dia_Semana", disp.Dia_Semana)
                cmd.Parameters.AddWithValue("@Hora_Inicio", disp.Hora_Inicio)
                cmd.Parameters.AddWithValue("@Hora_Fin", disp.Hora_Fin)
                cmd.Parameters.AddWithValue("@Disponible", disp.Disponible)

                con.Open()
                cmd.ExecuteNonQuery()
                Return True
            End Using
        End Using
    End Function

    Public Function DarDeBaja(idDisponibilidad As Integer) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Disponibilidad", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "B")
                cmd.Parameters.AddWithValue("@Id_disponibilidad", idDisponibilidad)

                con.Open()
                cmd.ExecuteNonQuery()
                Return True
            End Using
        End Using
    End Function

    Public Function ListarPorCancha(idCancha As Integer) As List(Of Disponibilidad)
        Dim lista As New List(Of Disponibilidad)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Disponibilidad", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "L")
                cmd.Parameters.AddWithValue("@Id_cancha", idCancha)

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim d As New Disponibilidad()
                        d.Id_disponibilidad = Convert.ToInt32(dr("Id_disponibilidad"))
                        d.Id_cancha = Convert.ToInt32(dr("Id_cancha"))
                        d.Dia_Semana = dr("Dia_Semana").ToString()
                        d.Hora_Inicio = CType(dr("Hora_Inicio"), TimeSpan)
                        d.Hora_Fin = CType(dr("Hora_Fin"), TimeSpan)
                        d.Disponible = Convert.ToBoolean(dr("Disponible"))
                        lista.Add(d)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function

    Public Function ObtenerSlotsDisponibles(idCancha As Integer, fecha As DateTime) As List(Of Disponibilidad)
        Dim lista As New List(Of Disponibilidad)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Disponibilidad", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "S")
                cmd.Parameters.AddWithValue("@Id_cancha", idCancha)
                cmd.Parameters.AddWithValue("@Fecha", fecha.Date)

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim d As New Disponibilidad()
                        d.Id_disponibilidad = Convert.ToInt32(dr("Id_disponibilidad"))
                        d.Id_cancha = idCancha
                        d.Dia_Semana = dr("Dia_Semana").ToString()
                        d.Hora_Inicio = CType(dr("Hora_Inicio"), TimeSpan)
                        d.Hora_Fin = CType(dr("Hora_Fin"), TimeSpan)
                        d.Disponible = True
                        If Not Convert.IsDBNull(dr("Precio_Hora")) Then
                            d.Precio_Hora = Convert.ToDecimal(dr("Precio_Hora"))
                        End If
                        lista.Add(d)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function
End Class
