Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports PolideportivoApp.Datos.Entidades

Public Class ReservaRepository
    Public Function Crear(reserva As Reserva) As Integer
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Reserva", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "A")
                cmd.Parameters.AddWithValue("@Nombre_Cliente", reserva.Nombre_Cliente.Trim())
                cmd.Parameters.AddWithValue("@Telefono_Cliente", reserva.Telefono_Cliente.Trim())
                cmd.Parameters.AddWithValue("@Id_disponibilidad", reserva.Id_disponibilidad)
                cmd.Parameters.AddWithValue("@Fecha_Reserva", reserva.Fecha_Reserva.Date)
                cmd.Parameters.AddWithValue("@Monto_Total", reserva.Monto_Total)
                cmd.Parameters.AddWithValue("@Id_usuario_creador", reserva.Id_usuario_creador)

                con.Open()
                Dim nuevoId = cmd.ExecuteScalar()
                If nuevoId IsNot Nothing AndAlso Not Convert.IsDBNull(nuevoId) Then
                    Return Convert.ToInt32(nuevoId)
                End If
                Return 0
            End Using
        End Using
    End Function

    Public Function ActualizarEstado(idReserva As Integer, nuevoEstado As String) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Reserva", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "M")
                cmd.Parameters.AddWithValue("@Id_reserva", idReserva)
                cmd.Parameters.AddWithValue("@Estado", nuevoEstado)

                con.Open()
                cmd.ExecuteNonQuery()
                Return True
            End Using
        End Using
    End Function

    Public Function Cancelar(idReserva As Integer) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Reserva", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "B")
                cmd.Parameters.AddWithValue("@Id_reserva", idReserva)

                con.Open()
                cmd.ExecuteNonQuery()
                Return True
            End Using
        End Using
    End Function

    Public Function AutoEfectuarVencidas() As Integer
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Reserva", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "V")
                con.Open()
                Dim res = cmd.ExecuteScalar()
                If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then
                    Return Convert.ToInt32(res)
                End If
                Return 0
            End Using
        End Using
    End Function

    Public Function ContarReservasCliente(telefono As String, fecha As DateTime, ByRef cantDia As Integer, ByRef cantSemana As Integer) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Reserva", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "C")
                cmd.Parameters.AddWithValue("@Telefono_Cliente", telefono.Trim())
                cmd.Parameters.AddWithValue("@Fecha_Reserva", fecha.Date)

                Dim pDia As New SqlParameter("@CantDia", SqlDbType.Int)
                pDia.Direction = ParameterDirection.Output
                cmd.Parameters.Add(pDia)

                Dim pSem As New SqlParameter("@CantSemana", SqlDbType.Int)
                pSem.Direction = ParameterDirection.Output
                cmd.Parameters.Add(pSem)

                con.Open()
                cmd.ExecuteNonQuery()

                cantDia = If(pDia.Value IsNot Nothing AndAlso Not Convert.IsDBNull(pDia.Value), Convert.ToInt32(pDia.Value), 0)
                cantSemana = If(pSem.Value IsNot Nothing AndAlso Not Convert.IsDBNull(pSem.Value), Convert.ToInt32(pSem.Value), 0)
                Return True
            End Using
        End Using
    End Function

    Public Function ObtenerPorId(idReserva As Integer) As Reserva
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Reserva", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "O")
                cmd.Parameters.AddWithValue("@Id_reserva", idReserva)

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        Dim r As New Reserva()
                        r.Id_reserva = Convert.ToInt32(dr("Id_reserva"))
                        r.Nombre_Cliente = dr("Nombre_Cliente").ToString()
                        r.Telefono_Cliente = dr("Telefono_Cliente").ToString()
                        r.NombreCancha = dr("NombreCancha").ToString()
                        r.TipoDeporte = dr("TipoDeporte").ToString()
                        r.Fecha_Reserva = Convert.ToDateTime(dr("Fecha_Reserva"))
                        r.Id_disponibilidad = Convert.ToInt32(dr("Id_disponibilidad"))
                        r.Hora_Inicio = CType(dr("Hora_Inicio"), TimeSpan)
                        r.Hora_Fin = CType(dr("Hora_Fin"), TimeSpan)
                        r.Estado = dr("Estado").ToString()
                        r.Monto_Total = Convert.ToDecimal(dr("Monto_Total"))
                        r.Fecha_Creacion = Convert.ToDateTime(dr("Fecha_Creacion"))
                        If Not Convert.IsDBNull(dr("UsuarioRegistro")) Then
                            r.UsuarioRegistro = dr("UsuarioRegistro").ToString()
                        End If
                        Return r
                    End If
                End Using
            End Using
        End Using
        Return Nothing
    End Function

    Public Function ListarHistorial(Optional filtroEstado As String = "", Optional fechaDesde As Nullable(Of DateTime) = Nothing, Optional fechaHasta As Nullable(Of DateTime) = Nothing, Optional filtroCancha As Integer = 0, Optional filtroCliente As String = "", Optional filtroDeporte As Integer = 0) As List(Of Reserva)
        Dim lista As New List(Of Reserva)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Reserva", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "L")

                If String.IsNullOrEmpty(filtroEstado) OrElse filtroEstado.ToUpper() = "TODOS" OrElse filtroEstado.ToUpper() = "TODAS" Then
                    cmd.Parameters.AddWithValue("@FiltroEstado", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@FiltroEstado", filtroEstado)
                End If

                If fechaDesde.HasValue Then
                    cmd.Parameters.AddWithValue("@FechaDesde", fechaDesde.Value.Date)
                Else
                    cmd.Parameters.AddWithValue("@FechaDesde", DBNull.Value)
                End If

                If fechaHasta.HasValue Then
                    cmd.Parameters.AddWithValue("@FechaHasta", fechaHasta.Value.Date)
                Else
                    cmd.Parameters.AddWithValue("@FechaHasta", DBNull.Value)
                End If

                If filtroCancha > 0 Then
                    cmd.Parameters.AddWithValue("@FiltroCancha", filtroCancha)
                Else
                    cmd.Parameters.AddWithValue("@FiltroCancha", DBNull.Value)
                End If

                If String.IsNullOrEmpty(filtroCliente) OrElse String.IsNullOrEmpty(filtroCliente.Trim()) Then
                    cmd.Parameters.AddWithValue("@FiltroCliente", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@FiltroCliente", filtroCliente.Trim())
                End If

                If filtroDeporte > 0 Then
                    cmd.Parameters.AddWithValue("@FiltroDeporte", filtroDeporte)
                Else
                    cmd.Parameters.AddWithValue("@FiltroDeporte", DBNull.Value)
                End If

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim r As New Reserva()
                        r.Id_reserva = Convert.ToInt32(dr("Id_reserva"))
                        r.Nombre_Cliente = dr("Nombre_Cliente").ToString()
                        r.Telefono_Cliente = dr("Telefono_Cliente").ToString()
                        r.NombreCancha = dr("NombreCancha").ToString()
                        r.TipoDeporte = dr("TipoDeporte").ToString()
                        r.Fecha_Reserva = Convert.ToDateTime(dr("Fecha_Reserva"))
                        r.Id_disponibilidad = Convert.ToInt32(dr("Id_disponibilidad"))
                        r.Hora_Inicio = CType(dr("Hora_Inicio"), TimeSpan)
                        r.Hora_Fin = CType(dr("Hora_Fin"), TimeSpan)
                        r.Estado = dr("Estado").ToString()
                        r.Monto_Total = Convert.ToDecimal(dr("Monto_Total"))
                        r.Fecha_Creacion = Convert.ToDateTime(dr("Fecha_Creacion"))
                        If Not Convert.IsDBNull(dr("UsuarioRegistro")) Then
                            r.UsuarioRegistro = dr("UsuarioRegistro").ToString()
                        End If
                        lista.Add(r)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function
End Class
