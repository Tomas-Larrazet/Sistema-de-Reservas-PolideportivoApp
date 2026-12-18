Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports PolideportivoApp.Datos.Entidades

Public Class DashboardRepository

    Public Function ObtenerEstadisticasAdmin() As DashboardAdminStats
        Dim stats As New DashboardAdminStats()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            con.Open()

            ' 1. Ganancias del mes
            Using cmd As New SqlCommand("dbo.sp_Dashboard_GananciasMes", con)
                cmd.CommandType = CommandType.StoredProcedure
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        stats.GananciasMes = If(Convert.IsDBNull(dr("GananciasMes")), 0D, Convert.ToDecimal(dr("GananciasMes")))
                        stats.TotalReservasMes = If(Convert.IsDBNull(dr("TotalReservasMes")), 0, Convert.ToInt32(dr("TotalReservasMes")))
                    End If
                End Using
            End Using

            ' 2. Hora más reservada
            Using cmd As New SqlCommand("dbo.sp_Dashboard_HoraMasReservada", con)
                cmd.CommandType = CommandType.StoredProcedure
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        stats.FranjaHorariaMasReservada = dr("FranjaHoraria").ToString()
                        stats.TotalReservasHora = Convert.ToInt32(dr("TotalReservas"))
                    Else
                        stats.FranjaHorariaMasReservada = "Sin datos aún"
                        stats.TotalReservasHora = 0
                    End If
                End Using
            End Using

            ' 3. Cancha más reservada
            Using cmd As New SqlCommand("dbo.sp_Dashboard_CanchaMasReservada", con)
                cmd.CommandType = CommandType.StoredProcedure
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        stats.CanchaMasReservada = dr("NombreCancha").ToString()
                        stats.TipoDeporteCancha = dr("TipoDeporte").ToString()
                        stats.TotalReservasCancha = Convert.ToInt32(dr("TotalReservas"))
                    Else
                        stats.CanchaMasReservada = "Sin datos aún"
                        stats.TipoDeporteCancha = ""
                        stats.TotalReservasCancha = 0
                    End If
                End Using
            End Using

            ' 4. Desglose de ganancias por deporte (para gráfico)
            Using cmd As New SqlCommand("dbo.sp_Dashboard_GananciasPorDeporte", con)
                cmd.CommandType = CommandType.StoredProcedure
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim item As New DashboardItemGrafico()
                        item.Etiqueta = dr("Deporte").ToString()
                        item.Valor = If(Convert.IsDBNull(dr("Total")), 0D, Convert.ToDecimal(dr("Total")))
                        stats.GananciasPorDeporte.Add(item)
                    End While
                End Using
            End Using

            ' 5. Top horas más reservadas (para gráfico)
            Using cmd As New SqlCommand("dbo.sp_Dashboard_TopHorasMes", con)
                cmd.CommandType = CommandType.StoredProcedure
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim item As New DashboardItemGrafico()
                        item.Etiqueta = dr("Franja").ToString()
                        item.Valor = Convert.ToDecimal(dr("Total"))
                        stats.TopHoras.Add(item)
                    End While
                End Using
            End Using

            ' 6. Top canchas más reservadas (para gráfico)
            Using cmd As New SqlCommand("dbo.sp_Dashboard_TopCanchasMes", con)
                cmd.CommandType = CommandType.StoredProcedure
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim item As New DashboardItemGrafico()
                        item.Etiqueta = dr("Cancha").ToString()
                        item.Valor = Convert.ToDecimal(dr("Total"))
                        stats.TopCanchas.Add(item)
                    End While
                End Using
            End Using
        End Using

        Return stats
    End Function

    Public Function ObtenerReservasHoyCanchero() As List(Of DashboardReservaHoy)
        Dim lista As New List(Of DashboardReservaHoy)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Dashboard_ReservasHoy", con)
                cmd.CommandType = CommandType.StoredProcedure
                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim item As New DashboardReservaHoy()
                        item.Id_reserva = Convert.ToInt32(dr("Id_reserva"))
                        item.NombreCliente = dr("NombreCliente").ToString()
                        item.Telefono_Cliente = dr("Telefono_Cliente").ToString()
                        item.NombreCancha = dr("NombreCancha").ToString()
                        item.TipoDeporte = dr("TipoDeporte").ToString()
                        item.Hora_Inicio = CType(dr("Hora_Inicio"), TimeSpan)
                        item.Hora_Fin = CType(dr("Hora_Fin"), TimeSpan)
                        item.Estado = dr("Estado").ToString()
                        lista.Add(item)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function

    Public Function ObtenerProximaActividadProfesor(idProfesor As Integer) As DashboardActividadProxima
        Dim actividad As DashboardActividadProxima = Nothing

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_Dashboard_ProximaActividad", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@IdProfesor", idProfesor)
                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    If dr.Read() Then
                        actividad = New DashboardActividadProxima()
                        actividad.Nombre = dr("Nombre").ToString()
                        actividad.Descripcion = If(Convert.IsDBNull(dr("Descripcion")), "", dr("Descripcion").ToString())
                        actividad.NombreCancha = dr("NombreCancha").ToString()
                        actividad.TipoDeporte = dr("TipoDeporte").ToString()
                        actividad.Dia_Semana = dr("Dia_Semana").ToString()
                        actividad.Hora_Inicio = CType(dr("Hora_Inicio"), TimeSpan)
                        actividad.Hora_Fin = CType(dr("Hora_Fin"), TimeSpan)
                        actividad.Fecha_Inicio = Convert.ToDateTime(dr("Fecha_Inicio"))
                        actividad.Fecha_Fin = Convert.ToDateTime(dr("Fecha_Fin"))
                    End If
                End Using
            End Using
        End Using

        Return actividad
    End Function

End Class
