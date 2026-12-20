Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports PolideportivoApp.Datos.Entidades

Public Class ActividadRepository
    Public Function Insertar(actividad As Actividad, Optional idUsuarioEjecutor As Integer = 0) As Integer
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Actividad", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "A")
                cmd.Parameters.AddWithValue("@Id_profesor", actividad.Id_profesor)
                cmd.Parameters.AddWithValue("@Id_cancha", actividad.Id_cancha)
                cmd.Parameters.AddWithValue("@Nombre", actividad.Nombre.Trim())
                If String.IsNullOrEmpty(actividad.Descripcion) Then
                    cmd.Parameters.AddWithValue("@Descripcion", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@Descripcion", actividad.Descripcion.Trim())
                End If
                cmd.Parameters.AddWithValue("@Dia_Semana", actividad.Dia_Semana)
                cmd.Parameters.AddWithValue("@Hora_Inicio", actividad.Hora_Inicio)
                cmd.Parameters.AddWithValue("@Hora_Fin", actividad.Hora_Fin)
                cmd.Parameters.AddWithValue("@Fecha_Inicio", actividad.Fecha_Inicio.Date)
                cmd.Parameters.AddWithValue("@Fecha_Fin", actividad.Fecha_Fin.Date)
                cmd.Parameters.AddWithValue("@Estado", actividad.Estado)
                If idUsuarioEjecutor > 0 Then
                    cmd.Parameters.AddWithValue("@Id_usuario_ejecutor", idUsuarioEjecutor)
                Else
                    cmd.Parameters.AddWithValue("@Id_usuario_ejecutor", DBNull.Value)
                End If

                con.Open()
                Dim nuevoId = cmd.ExecuteScalar()
                If nuevoId IsNot Nothing AndAlso Not Convert.IsDBNull(nuevoId) Then
                    Return Convert.ToInt32(nuevoId)
                End If
                Return 0
            End Using
        End Using
    End Function

    Public Function Modificar(actividad As Actividad) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Actividad", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "M")
                cmd.Parameters.AddWithValue("@Id_actividad", actividad.Id_actividad)
                cmd.Parameters.AddWithValue("@Id_profesor", actividad.Id_profesor)
                cmd.Parameters.AddWithValue("@Id_cancha", actividad.Id_cancha)
                cmd.Parameters.AddWithValue("@Nombre", actividad.Nombre.Trim())
                If String.IsNullOrEmpty(actividad.Descripcion) Then
                    cmd.Parameters.AddWithValue("@Descripcion", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@Descripcion", actividad.Descripcion.Trim())
                End If
                cmd.Parameters.AddWithValue("@Dia_Semana", actividad.Dia_Semana)
                cmd.Parameters.AddWithValue("@Hora_Inicio", actividad.Hora_Inicio)
                cmd.Parameters.AddWithValue("@Hora_Fin", actividad.Hora_Fin)
                cmd.Parameters.AddWithValue("@Fecha_Inicio", actividad.Fecha_Inicio.Date)
                cmd.Parameters.AddWithValue("@Fecha_Fin", actividad.Fecha_Fin.Date)
                cmd.Parameters.AddWithValue("@Estado", actividad.Estado)

                con.Open()
                cmd.ExecuteNonQuery()
                Return True
            End Using
        End Using
    End Function

    Public Function Cancelar(idActividad As Integer) As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Actividad", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "B")
                cmd.Parameters.AddWithValue("@Id_actividad", idActividad)

                con.Open()
                cmd.ExecuteNonQuery()
                Return True
            End Using
        End Using
    End Function

    Public Function Listar(Optional filtroEstado As String = "", Optional filtroProfesor As Integer = 0, Optional filtroCancha As Integer = 0, Optional filtroDeporte As Integer = 0) As List(Of Actividad)
        Dim lista As New List(Of Actividad)()

        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Actividad", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "L")

                If String.IsNullOrEmpty(filtroEstado) OrElse filtroEstado.ToUpper() = "TODAS" OrElse filtroEstado.ToUpper() = "TODOS" Then
                    cmd.Parameters.AddWithValue("@FiltroEstado", DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@FiltroEstado", filtroEstado)
                End If

                If filtroProfesor > 0 Then
                    cmd.Parameters.AddWithValue("@FiltroProfesor", filtroProfesor)
                Else
                    cmd.Parameters.AddWithValue("@FiltroProfesor", DBNull.Value)
                End If

                If filtroCancha > 0 Then
                    cmd.Parameters.AddWithValue("@FiltroCancha", filtroCancha)
                Else
                    cmd.Parameters.AddWithValue("@FiltroCancha", DBNull.Value)
                End If

                If filtroDeporte > 0 Then
                    cmd.Parameters.AddWithValue("@FiltroDeporte", filtroDeporte)
                Else
                    cmd.Parameters.AddWithValue("@FiltroDeporte", DBNull.Value)
                End If

                con.Open()
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim a As New Actividad()
                        a.Id_actividad = Convert.ToInt32(dr("Id_actividad"))
                        a.Id_profesor = Convert.ToInt32(dr("Id_profesor"))
                        If Not Convert.IsDBNull(dr("NombreProfesor")) Then a.NombreProfesor = dr("NombreProfesor").ToString()
                        a.Id_cancha = Convert.ToInt32(dr("Id_cancha"))
                        a.NombreCancha = dr("NombreCancha").ToString()
                        If dr.GetSchemaTable().Select("ColumnName = 'NombreDeporte'").Length > 0 AndAlso Not Convert.IsDBNull(dr("NombreDeporte")) Then
                            a.NombreDeporte = dr("NombreDeporte").ToString()
                        End If
                        a.Nombre = dr("Nombre").ToString()
                        If Not Convert.IsDBNull(dr("Descripcion")) Then a.Descripcion = dr("Descripcion").ToString()
                        a.Dia_Semana = dr("Dia_Semana").ToString()
                        a.Hora_Inicio = CType(dr("Hora_Inicio"), TimeSpan)
                        a.Hora_Fin = CType(dr("Hora_Fin"), TimeSpan)
                        a.Fecha_Inicio = Convert.ToDateTime(dr("Fecha_Inicio"))
                        a.Fecha_Fin = Convert.ToDateTime(dr("Fecha_Fin"))
                        a.Estado = dr("Estado").ToString()
                        lista.Add(a)
                    End While
                End Using
            End Using
        End Using

        Return lista
    End Function

    Public Function VerificarSolapamiento(idCancha As Integer, diaSemana As String, horaInicio As TimeSpan, horaFin As TimeSpan, fechaInicio As DateTime, fechaFin As DateTime, Optional idActividad As Integer = 0, Optional idProfesor As Integer = 0, Optional ByRef tipoConflicto As String = "") As Boolean
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Actividad", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "V")
                cmd.Parameters.AddWithValue("@Id_cancha", idCancha)
                cmd.Parameters.AddWithValue("@Dia_Semana", diaSemana)
                cmd.Parameters.AddWithValue("@Hora_Inicio", horaInicio)
                cmd.Parameters.AddWithValue("@Hora_Fin", horaFin)
                cmd.Parameters.AddWithValue("@Fecha_Inicio", fechaInicio.Date)
                cmd.Parameters.AddWithValue("@Fecha_Fin", fechaFin.Date)

                If idActividad > 0 Then
                    cmd.Parameters.AddWithValue("@Id_actividad", idActividad)
                Else
                    cmd.Parameters.AddWithValue("@Id_actividad", DBNull.Value)
                End If

                If idProfesor > 0 Then
                    cmd.Parameters.AddWithValue("@Id_profesor", idProfesor)
                Else
                    cmd.Parameters.AddWithValue("@Id_profesor", DBNull.Value)
                End If

                Dim pSolapamiento As New SqlParameter("@HaySolapamiento", SqlDbType.Bit)
                pSolapamiento.Direction = ParameterDirection.Output
                cmd.Parameters.Add(pSolapamiento)

                Dim pTipoConflicto As New SqlParameter("@TipoConflicto", SqlDbType.VarChar, 50)
                pTipoConflicto.Direction = ParameterDirection.Output
                cmd.Parameters.Add(pTipoConflicto)

                con.Open()
                cmd.ExecuteNonQuery()

                If pTipoConflicto.Value IsNot Nothing AndAlso Not Convert.IsDBNull(pTipoConflicto.Value) Then
                    tipoConflicto = pTipoConflicto.Value.ToString()
                Else
                    tipoConflicto = ""
                End If

                If pSolapamiento.Value IsNot Nothing AndAlso Not Convert.IsDBNull(pSolapamiento.Value) Then
                    Return Convert.ToBoolean(pSolapamiento.Value)
                End If
                Return False
            End Using
        End Using
    End Function

    Public Function AutoFinalizarVencidas() As Integer
        Using con As SqlConnection = ConexionBD.ObtenerConexion()
            Using cmd As New SqlCommand("dbo.sp_ABM_Actividad", con)
                cmd.CommandType = CommandType.StoredProcedure
                cmd.Parameters.AddWithValue("@Operacion", "F")
                con.Open()
                Dim res = cmd.ExecuteScalar()
                If res IsNot Nothing AndAlso Not Convert.IsDBNull(res) Then
                    Return Convert.ToInt32(res)
                End If
                Return 0
            End Using
        End Using
    End Function
End Class
