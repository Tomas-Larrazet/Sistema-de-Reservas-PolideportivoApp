Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports PolideportivoApp.Datos.Entidades

Public Class ReporteRepository
    Public Function ObtenerReservasFiltradas(fechaDesde As Nullable(Of DateTime),
                                             fechaHasta As Nullable(Of DateTime),
                                             estado As String,
                                             idCancha As Integer,
                                             idTipoDeporte As Integer,
                                             criterioCliente As String) As List(Of ReporteReservaItem)
        Dim lista As New List(Of ReporteReservaItem)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Reportes", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Tipo", 1)
                cmd.Parameters.AddWithValue("@FechaDesde", If(fechaDesde.HasValue, CType(fechaDesde.Value.Date, Object), DBNull.Value))
                cmd.Parameters.AddWithValue("@FechaHasta", If(fechaHasta.HasValue, CType(fechaHasta.Value.Date, Object), DBNull.Value))
                cmd.Parameters.AddWithValue("@Estado", If(String.IsNullOrWhiteSpace(estado), DBNull.Value, CType(estado, Object)))
                cmd.Parameters.AddWithValue("@Id_cancha", If(idCancha > 0, CType(idCancha, Object), DBNull.Value))
                cmd.Parameters.AddWithValue("@Id_tipo_deporte", If(idTipoDeporte > 0, CType(idTipoDeporte, Object), DBNull.Value))
                cmd.Parameters.AddWithValue("@Criterio", If(String.IsNullOrWhiteSpace(criterioCliente), DBNull.Value, CType(criterioCliente.Trim(), Object)))

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim item As New ReporteReservaItem()
                        item.Id_reserva = Convert.ToInt32(dr("Id_reserva"))
                        item.Fecha_Creacion = Convert.ToDateTime(dr("Fecha_Creacion"))
                        item.Nombre_Cliente = dr("Nombre_Cliente").ToString()
                        item.Telefono_Cliente = dr("Telefono_Cliente").ToString()
                        item.Estado = dr("Estado").ToString()
                        item.Monto_Total = Convert.ToDecimal(dr("Monto_Total"))
                        item.Creador_Reserva = dr("Creador_Reserva").ToString()
                        item.Cancha = dr("Cancha").ToString()
                        item.Deporte = dr("Deporte").ToString()
                        item.Fecha_Reserva = Convert.ToDateTime(dr("Fecha_Reserva"))
                        item.Hora_Inicio = CType(dr("Hora_Inicio"), TimeSpan)
                        item.Hora_Fin = CType(dr("Hora_Fin"), TimeSpan)
                        lista.Add(item)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function

    Public Function ObtenerEstadisticasPorEstado(fechaDesde As Nullable(Of DateTime),
                                                 fechaHasta As Nullable(Of DateTime)) As List(Of EstadisticaEstadoItem)
        Dim lista As New List(Of EstadisticaEstadoItem)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Reportes", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Tipo", 2)
                cmd.Parameters.AddWithValue("@FechaDesde", If(fechaDesde.HasValue, CType(fechaDesde.Value.Date, Object), DBNull.Value))
                cmd.Parameters.AddWithValue("@FechaHasta", If(fechaHasta.HasValue, CType(fechaHasta.Value.Date, Object), DBNull.Value))

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim item As New EstadisticaEstadoItem()
                        item.Estado = dr("Estado").ToString()
                        item.Cantidad_Reservas = Convert.ToInt32(dr("Cantidad_Reservas"))
                        item.Monto_Total_Facturado = Convert.ToDecimal(dr("Monto_Total_Facturado"))
                        lista.Add(item)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function

    Public Function ObtenerRankingCanchas(fechaDesde As Nullable(Of DateTime),
                                          fechaHasta As Nullable(Of DateTime)) As List(Of RankingCanchaItem)
        Dim lista As New List(Of RankingCanchaItem)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Reportes", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Tipo", 3)
                cmd.Parameters.AddWithValue("@FechaDesde", If(fechaDesde.HasValue, CType(fechaDesde.Value.Date, Object), DBNull.Value))
                cmd.Parameters.AddWithValue("@FechaHasta", If(fechaHasta.HasValue, CType(fechaHasta.Value.Date, Object), DBNull.Value))

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim item As New RankingCanchaItem()
                        item.Cancha = dr("Cancha").ToString()
                        item.Deporte = dr("Deporte").ToString()
                        item.Total_Turnos_Reservados = Convert.ToInt32(dr("Total_Turnos_Reservados"))
                        item.Total_Recaudado = Convert.ToDecimal(dr("Total_Recaudado"))
                        lista.Add(item)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function

    Public Function ObtenerReservasPorCliente(criterio As String) As List(Of ReporteClienteItem)
        Dim lista As New List(Of ReporteClienteItem)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Reportes", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Tipo", 4)
                cmd.Parameters.AddWithValue("@Criterio", If(String.IsNullOrWhiteSpace(criterio), DBNull.Value, CType(criterio.Trim(), Object)))

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim item As New ReporteClienteItem()
                        item.Nombre_Cliente = dr("Nombre_Cliente").ToString()
                        item.Telefono_Cliente = dr("Telefono_Cliente").ToString()
                        item.Total_Reservas = Convert.ToInt32(dr("Total_Reservas"))
                        item.Reservas_Efectivas = Convert.ToInt32(dr("Reservas_Efectivas"))
                        item.Reservas_Canceladas = Convert.ToInt32(dr("Reservas_Canceladas"))
                        item.Total_Gastado = Convert.ToDecimal(dr("Total_Gastado"))
                        lista.Add(item)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function
End Class
