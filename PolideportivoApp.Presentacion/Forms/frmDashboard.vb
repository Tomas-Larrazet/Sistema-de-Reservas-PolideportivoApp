Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Windows.Forms
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Presentacion.Helpers

Public Class frmDashboard
    Private ReadOnly _dashboardService As DashboardService
    Private ReadOnly _reservaService As ReservaService

    Private _datosGanancias As List(Of DashboardItemGrafico)
    Private _datosHoras As List(Of DashboardItemGrafico)
    Private _datosCanchas As List(Of DashboardItemGrafico)

    Public Sub New()
        _dashboardService = New DashboardService()
        _reservaService = New ReservaService()
        InitializeComponent()
    End Sub

    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        ConfigurarVistaSegunRol()
        CargarDatosDashboard()
    End Sub

    Private Sub frmDashboard_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Me.WindowState = FormWindowState.Maximized
    End Sub

    Private Sub ConfigurarVistaSegunRol()
        If Not SesionActual.EstaAutenticado Then Return

        Dim usuario = SesionActual.UsuarioLogueado
        Dim rol = usuario.Nombre_Rol.ToUpper()

        lblTituloHeader.Text = "¡Bienvenido/a, " & usuario.Nombre & " " & usuario.Apellido & "!"
        lblSubtituloHeader.Text = "Panel de Control y Estadísticas | Rol: " & usuario.Nombre_Rol

        ' Ocultar todos los paneles inicialmente
        pnlAdmin.Visible = False
        pnlCanchero.Visible = False
        pnlProfesor.Visible = False

        Select Case rol
            Case "ADMINISTRADOR"
                pnlAdmin.Visible = True
                pnlAdmin.BringToFront()

            Case "GERENTE"
                pnlAdmin.Visible = True
                pnlAdmin.BringToFront()

            Case "CANCHERO"
                pnlCanchero.Visible = True
                pnlCanchero.BringToFront()

            Case "PROFESOR"
                pnlProfesor.Visible = True
                pnlProfesor.BringToFront()

            Case Else
                pnlCanchero.Visible = True
                pnlCanchero.BringToFront()
        End Select
    End Sub

    Public Sub CargarDatosDashboard()
        If _dashboardService Is Nothing Then Return
        If Not SesionActual.EstaAutenticado Then Return

        ' Auto-efectuar reservas vencidas antes de calcular y presentar estadísticas
        Try
            If _reservaService IsNot Nothing Then
                _reservaService.AutoEfectuarVencidas()
            End If
        Catch
        End Try

        Dim rol = SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper()

        Try
            Select Case rol
                Case "ADMINISTRADOR", "GERENTE"
                    CargarDatosAdmin()
                Case "CANCHERO"
                    CargarDatosCanchero()
                Case "PROFESOR"
                    CargarDatosProfesor()
            End Select
        Catch ex As Exception
            MessageBox.Show("No se pudieron cargar las estadísticas del panel de inicio:" & Environment.NewLine & ex.Message,
                            "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub CargarDatosAdmin()
        Dim stats = _dashboardService.ObtenerEstadisticasAdmin()
        If stats Is Nothing Then Return

        ' 1. Ganancias del Mes
        lblGananciasMonto.Text = stats.GananciasMes.ToString("C2", CultureInfo.CurrentCulture)
        lblGananciasDetalle.Text = stats.TotalReservasMes.ToString() & " reservas confirmadas/efectuadas este mes"

        ' 2. Hora Más Reservada
        If String.IsNullOrWhiteSpace(stats.FranjaHorariaMasReservada) OrElse stats.TotalReservasHora = 0 Then
            lblHoraValor.Text = "Sin datos aún"
            lblHoraDetalle.Text = "No se registraron reservas este mes"
        Else
            lblHoraValor.Text = stats.FranjaHorariaMasReservada & " hs"
            lblHoraDetalle.Text = "Pico de demanda: " & stats.TotalReservasHora.ToString() & " reservas registradas"
        End If

        ' 3. Cancha Más Reservada
        If String.IsNullOrWhiteSpace(stats.CanchaMasReservada) OrElse stats.TotalReservasCancha = 0 Then
            lblCanchaValor.Text = "Sin datos aún"
            lblCanchaDetalle.Text = "No hay reservas registradas en el mes"
        Else
            lblCanchaValor.Text = stats.CanchaMasReservada
            lblCanchaDetalle.Text = "Deporte: " & stats.TipoDeporteCancha & " | " & stats.TotalReservasCancha.ToString() & " turnos reservados"
        End If

        ' Guardar datos para repintar los gráficos
        _datosGanancias = stats.GananciasPorDeporte
        _datosHoras = stats.TopHoras
        _datosCanchas = stats.TopCanchas

        pnlChartGanancias.Invalidate()
        pnlChartHoras.Invalidate()
        pnlChartCanchas.Invalidate()
    End Sub

    ' --- Gráfico 1: Ganancias por Deporte (Barras horizontales comparativas con totales) ---
    Private Sub pnlChartGanancias_Paint(sender As Object, e As PaintEventArgs) Handles pnlChartGanancias.Paint
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(pnlChartGanancias.BackColor)

        If _datosGanancias Is Nothing OrElse _datosGanancias.Count = 0 Then
            DibujarMensajeSinDatos(g, pnlChartGanancias.ClientRectangle, "Sin datos de ganancias este mes")
            Return
        End If

        Dim maxVal As Decimal = 0D
        Dim totalSuma As Decimal = 0D
        For Each item In _datosGanancias
            If item.Valor > maxVal Then maxVal = item.Valor
            totalSuma += item.Valor
        Next

        If maxVal = 0D Then
            DibujarMensajeSinDatos(g, pnlChartGanancias.ClientRectangle, "Sin facturación registrada")
            Return
        End If

        Dim rect = pnlChartGanancias.ClientRectangle
        Dim margenIzquierdo As Integer = 85
        Dim margenDerecho As Integer = 120
        Dim margenSuperior As Integer = 10
        Dim margenInferior As Integer = 8
        Dim anchoBarras = rect.Width - margenIzquierdo - margenDerecho
        If anchoBarras < 40 Then anchoBarras = 40

        Dim numBarras = Math.Min(_datosGanancias.Count, 4)
        Dim altoFila = (rect.Height - margenSuperior - margenInferior) \ numBarras
        Dim altoBarra = Math.Min(22, altoFila - 10)

        Dim colores() As Color = {Color.FromArgb(46, 204, 113), Color.FromArgb(52, 152, 219), Color.FromArgb(155, 89, 182), Color.FromArgb(241, 196, 15)}
        Dim fontEtiqueta As New Font("Segoe UI", 8.5!, FontStyle.Bold)
        Dim fontValor As New Font("Segoe UI", 8.5!, FontStyle.Regular)
        Dim brushTexto As New SolidBrush(Color.FromArgb(50, 50, 50))
        Dim brushSubtexto As New SolidBrush(Color.FromArgb(100, 100, 100))
        Dim brushFondoBarra As New SolidBrush(Color.FromArgb(235, 238, 242))

        For i As Integer = 0 To numBarras - 1
            Dim item = _datosGanancias(i)
            Dim y = margenSuperior + (i * altoFila) + ((altoFila - altoBarra) \ 2)
            Dim prop As Double = If(maxVal > 0, CDbl(item.Valor / maxVal), 0.0)
            Dim w As Integer = CInt(Math.Round(anchoBarras * prop))
            If w < 4 AndAlso item.Valor > 0 Then w = 4

            ' Etiqueta Deporte a la izquierda
            Dim rectEtiqueta As New Rectangle(5, y, margenIzquierdo - 10, altoBarra)
            Dim sfEtiqueta As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}
            g.DrawString(item.Etiqueta, fontEtiqueta, brushTexto, rectEtiqueta, sfEtiqueta)

            ' Fondo barra
            g.FillRectangle(brushFondoBarra, margenIzquierdo, y, anchoBarras, altoBarra)

            ' Barra coloreada
            Dim col = colores(i Mod colores.Length)
            Using b As New SolidBrush(col)
                g.FillRectangle(b, margenIzquierdo, y, w, altoBarra)
            End Using

            ' Texto del monto y porcentaje a la derecha
            Dim pct As Double = If(totalSuma > 0, (CDbl(item.Valor) / CDbl(totalSuma)) * 100.0, 0.0)
            Dim textoMonto As String = item.Valor.ToString("C0", CultureInfo.CurrentCulture) & " (" & pct.ToString("F0") & "%)"
            g.DrawString(textoMonto, fontValor, brushSubtexto, margenIzquierdo + anchoBarras + 6, y + 3)
        Next
    End Sub

    ' --- Gráfico 2: Top Horas Más Reservadas (Barras horizontales de frecuencia) ---
    Private Sub pnlChartHoras_Paint(sender As Object, e As PaintEventArgs) Handles pnlChartHoras.Paint
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(pnlChartHoras.BackColor)

        If _datosHoras Is Nothing OrElse _datosHoras.Count = 0 Then
            DibujarMensajeSinDatos(g, pnlChartHoras.ClientRectangle, "Sin reservas registradas este mes")
            Return
        End If

        Dim maxVal As Decimal = 0D
        For Each item In _datosHoras
            If item.Valor > maxVal Then maxVal = item.Valor
        Next

        If maxVal = 0D Then
            DibujarMensajeSinDatos(g, pnlChartHoras.ClientRectangle, "Sin turnos registrados")
            Return
        End If

        Dim rect = pnlChartHoras.ClientRectangle
        Dim margenIzquierdo As Integer = 85
        Dim margenDerecho As Integer = 70
        Dim margenSuperior As Integer = 8
        Dim margenInferior As Integer = 8
        Dim anchoBarras = rect.Width - margenIzquierdo - margenDerecho
        If anchoBarras < 40 Then anchoBarras = 40

        Dim numBarras = Math.Min(_datosHoras.Count, 5)
        Dim altoFila = (rect.Height - margenSuperior - margenInferior) \ numBarras
        Dim altoBarra = Math.Min(18, altoFila - 6)

        Dim fontEtiqueta As New Font("Segoe UI", 8.0!, FontStyle.Bold)
        Dim fontValor As New Font("Segoe UI", 8.0!, FontStyle.Regular)
        Dim brushTexto As New SolidBrush(Color.FromArgb(50, 50, 50))
        Dim brushSubtexto As New SolidBrush(Color.FromArgb(90, 90, 90))
        Dim brushFondoBarra As New SolidBrush(Color.FromArgb(235, 238, 242))

        For i As Integer = 0 To numBarras - 1
            Dim item = _datosHoras(i)
            Dim y = margenSuperior + (i * altoFila) + ((altoFila - altoBarra) \ 2)
            Dim prop As Double = If(maxVal > 0, CDbl(item.Valor / maxVal), 0.0)
            Dim w As Integer = CInt(Math.Round(anchoBarras * prop))
            If w < 4 AndAlso item.Valor > 0 Then w = 4

            ' Etiqueta Franja horaria
            Dim rectEtiqueta As New Rectangle(5, y, margenIzquierdo - 10, altoBarra)
            Dim sfEtiqueta As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}
            g.DrawString(item.Etiqueta, fontEtiqueta, brushTexto, rectEtiqueta, sfEtiqueta)

            ' Fondo barra
            g.FillRectangle(brushFondoBarra, margenIzquierdo, y, anchoBarras, altoBarra)

            ' Barra azul degradada o color pico
            Dim colBarra = If(i = 0, Color.FromArgb(41, 128, 185), Color.FromArgb(100, 165, 215))
            Using b As New SolidBrush(colBarra)
                g.FillRectangle(b, margenIzquierdo, y, w, altoBarra)
            End Using

            ' Texto del total de turnos a la derecha
            Dim textoTurnos As String = CInt(item.Valor).ToString() & " turnos"
            g.DrawString(textoTurnos, fontValor, brushSubtexto, margenIzquierdo + anchoBarras + 6, y + 2)
        Next
    End Sub

    ' --- Gráfico 3: Canchas Más Reservadas (Barras comparativas amplias) ---
    Private Sub pnlChartCanchas_Paint(sender As Object, e As PaintEventArgs) Handles pnlChartCanchas.Paint
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(pnlChartCanchas.BackColor)

        If _datosCanchas Is Nothing OrElse _datosCanchas.Count = 0 Then
            DibujarMensajeSinDatos(g, pnlChartCanchas.ClientRectangle, "Sin reservas en canchas este mes")
            Return
        End If

        Dim maxVal As Decimal = 0D
        For Each item In _datosCanchas
            If item.Valor > maxVal Then maxVal = item.Valor
        Next

        If maxVal = 0D Then
            DibujarMensajeSinDatos(g, pnlChartCanchas.ClientRectangle, "Sin turnos registrados")
            Return
        End If

        Dim rect = pnlChartCanchas.ClientRectangle
        Dim margenIzquierdo As Integer = 120
        Dim margenDerecho As Integer = 90
        Dim margenSuperior As Integer = 8
        Dim margenInferior As Integer = 8
        Dim anchoBarras = rect.Width - margenIzquierdo - margenDerecho
        If anchoBarras < 40 Then anchoBarras = 40

        Dim numBarras = Math.Min(_datosCanchas.Count, 5)
        Dim altoFila = (rect.Height - margenSuperior - margenInferior) \ numBarras
        Dim altoBarra = Math.Min(18, altoFila - 6)

        Dim fontEtiqueta As New Font("Segoe UI", 8.5!, FontStyle.Bold)
        Dim fontValor As New Font("Segoe UI", 8.5!, FontStyle.Regular)
        Dim brushTexto As New SolidBrush(Color.FromArgb(50, 50, 50))
        Dim brushSubtexto As New SolidBrush(Color.FromArgb(90, 90, 90))
        Dim brushFondoBarra As New SolidBrush(Color.FromArgb(235, 238, 242))

        For i As Integer = 0 To numBarras - 1
            Dim item = _datosCanchas(i)
            Dim y = margenSuperior + (i * altoFila) + ((altoFila - altoBarra) \ 2)
            Dim prop As Double = If(maxVal > 0, CDbl(item.Valor / maxVal), 0.0)
            Dim w As Integer = CInt(Math.Round(anchoBarras * prop))
            If w < 4 AndAlso item.Valor > 0 Then w = 4

            ' Etiqueta Cancha
            Dim rectEtiqueta As New Rectangle(5, y, margenIzquierdo - 10, altoBarra)
            Dim sfEtiqueta As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}
            g.DrawString(item.Etiqueta, fontEtiqueta, brushTexto, rectEtiqueta, sfEtiqueta)

            ' Fondo barra
            g.FillRectangle(brushFondoBarra, margenIzquierdo, y, anchoBarras, altoBarra)

            ' Barra púrpura (primera más destacada)
            Dim colBarra = If(i = 0, Color.FromArgb(142, 68, 173), Color.FromArgb(175, 122, 197))
            Using b As New SolidBrush(colBarra)
                g.FillRectangle(b, margenIzquierdo, y, w, altoBarra)
            End Using

            ' Texto con cantidad de reservas
            Dim textoTurnos As String = CInt(item.Valor).ToString() & " reservas"
            g.DrawString(textoTurnos, fontValor, brushSubtexto, margenIzquierdo + anchoBarras + 6, y + 2)
        Next
    End Sub

    Private Sub DibujarMensajeSinDatos(g As Graphics, rect As Rectangle, mensaje As String)
        Using f As New Font("Segoe UI", 9.0!, FontStyle.Italic)
            Using b As New SolidBrush(Color.Gray)
                Dim sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                g.DrawString(mensaje, f, b, rect, sf)
            End Using
        End Using
    End Sub

    Private Sub CargarDatosCanchero()
        Dim reservas = _dashboardService.ObtenerReservasHoyCanchero()
        dgvReservasHoy.DataSource = Nothing
        dgvReservasHoy.AutoGenerateColumns = False

        If reservas IsNot Nothing AndAlso reservas.Count > 0 Then
            lblSinReservasHoy.Visible = False
            dgvReservasHoy.Visible = True
            dgvReservasHoy.DataSource = reservas
        Else
            lblSinReservasHoy.Visible = True
            dgvReservasHoy.Visible = False
        End If
    End Sub

    Private Sub CargarDatosProfesor()
        Dim idProfesor = SesionActual.UsuarioLogueado.Id_usuario
        Dim actividad = _dashboardService.ObtenerProximaActividadProfesor(idProfesor)

        If actividad IsNot Nothing Then
            lblSinActividad.Visible = False
            lblNombreActividad.Visible = True
            lblHorarioActividad.Visible = True
            lblCanchaActividad.Visible = True
            lblDescripcionActividad.Visible = True
            lblVigenciaActividad.Visible = True

            lblNombreActividad.Text = actividad.Nombre
            lblHorarioActividad.Text = "⏰ " & actividad.HorarioFormato & " hs"
            lblCanchaActividad.Text = "📍 " & actividad.NombreCancha & " (" & actividad.TipoDeporte & ")"
            lblDescripcionActividad.Text = If(String.IsNullOrWhiteSpace(actividad.Descripcion), "Sin observaciones adicionales.", actividad.Descripcion)
            lblVigenciaActividad.Text = "Vigencia: Desde " & actividad.Fecha_Inicio.ToString("dd/MM/yyyy") & " hasta " & actividad.Fecha_Fin.ToString("dd/MM/yyyy")
        Else
            lblSinActividad.Visible = True
            lblNombreActividad.Visible = False
            lblHorarioActividad.Visible = False
            lblCanchaActividad.Visible = False
            lblDescripcionActividad.Visible = False
            lblVigenciaActividad.Visible = False
        End If
    End Sub

    Private Sub cmdRefrescar_Click(sender As Object, e As EventArgs) Handles cmdRefrescar.Click
        CargarDatosDashboard()
    End Sub

    Private Sub dgvReservasHoy_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvReservasHoy.CellFormatting
        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvReservasHoy.Rows.Count Then
            If dgvReservasHoy.Columns(e.ColumnIndex).Name = "colEstado" AndAlso e.Value IsNot Nothing Then
                Dim estado = e.Value.ToString()
                Select Case estado.ToUpper()
                    Case "CONFIRMADA"
                        e.CellStyle.ForeColor = Color.FromArgb(39, 174, 96)
                        e.CellStyle.Font = New Font(dgvReservasHoy.Font, FontStyle.Bold)
                    Case "PENDIENTE"
                        e.CellStyle.ForeColor = Color.FromArgb(230, 126, 34)
                        e.CellStyle.Font = New Font(dgvReservasHoy.Font, FontStyle.Bold)
                    Case "EFECTUADA"
                        e.CellStyle.ForeColor = Color.FromArgb(41, 128, 185)
                    Case "CANCELADA"
                        e.CellStyle.ForeColor = Color.FromArgb(231, 76, 60)
                End Select
            End If
        End If
    End Sub
End Class