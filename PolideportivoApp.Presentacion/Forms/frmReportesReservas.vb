Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Text
Imports System.Windows.Forms
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Negocio.Excepciones

Public Class frmReportesReservas
    Private ReadOnly _reporteService As ReporteService
    Private ReadOnly _canchaService As CanchaService
    Private ReadOnly _deporteService As TipoDeporteService

    Public Sub New()
        _reporteService = New ReporteService()
        _canchaService = New CanchaService()
        _deporteService = New TipoDeporteService()
        InitializeComponent()
    End Sub

    Private Sub frmReportesReservas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboEstado.SelectedIndex = 0
        dtpFechaDesde.Value = DateTime.Today.AddDays(-30)
        dtpFechaHasta.Value = DateTime.Today.AddDays(30)

        CargarDeportes()
        CargarCanchas()
        ConfigurarColumnasGrillas()
        ConsultarReportes()
    End Sub

    Private Sub CargarDeportes()
        Try
            Dim deportes = _deporteService.ListarTodos()
            Dim listaCombo As New List(Of TipoDeporte)()
            Dim dTodos As New TipoDeporte()
            dTodos.Id_tipo_deporte = 0
            dTodos.Nombre = "-- Todos --"
            listaCombo.Add(dTodos)
            listaCombo.AddRange(deportes)

            RemoveHandler cboDeporte.SelectedIndexChanged, AddressOf cboDeporte_SelectedIndexChanged
            cboDeporte.DataSource = listaCombo
            cboDeporte.DisplayMember = "Nombre"
            cboDeporte.ValueMember = "Id_tipo_deporte"
            cboDeporte.SelectedIndex = 0
            AddHandler cboDeporte.SelectedIndexChanged, AddressOf cboDeporte_SelectedIndexChanged
        Catch ex As Exception
            MessageBox.Show("Error al cargar deportes: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cboDeporte_SelectedIndexChanged(sender As Object, e As EventArgs)
        CargarCanchas()
    End Sub

    Private Sub CargarCanchas()
        Try
            Dim idDeporte As Integer = 0
            If cboDeporte.SelectedValue IsNot Nothing Then
                Integer.TryParse(cboDeporte.SelectedValue.ToString(), idDeporte)
            End If

            Dim canchas = _canchaService.Listar("", "", idDeporte)
            Dim listaCombo As New List(Of Cancha)()
            Dim cTodas As New Cancha()
            cTodas.Id_cancha = 0
            cTodas.Nombre = "-- Todas --"
            listaCombo.Add(cTodas)
            listaCombo.AddRange(canchas)

            cboCancha.DataSource = listaCombo
            cboCancha.DisplayMember = "Nombre"
            cboCancha.ValueMember = "Id_cancha"
            cboCancha.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar canchas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ConfigurarColumnasGrillas()
        ' Configuración Grilla 1: Listado General
        dgvListadoReservas.AutoGenerateColumns = False
        dgvListadoReservas.Columns.Clear()
        dgvListadoReservas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Id_reserva", .HeaderText = "N° Reserva", .Width = 85})
        dgvListadoReservas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Fecha_Reserva", .HeaderText = "Fecha Turno", .Width = 95, .DefaultCellStyle = New DataGridViewCellStyle() With {.Format = "dd/MM/yyyy"}})
        dgvListadoReservas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "HorarioFormateado", .HeaderText = "Horario", .Width = 100})
        dgvListadoReservas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Cancha", .HeaderText = "Cancha", .Width = 150})
        dgvListadoReservas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Deporte", .HeaderText = "Deporte", .Width = 100})
        dgvListadoReservas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Nombre_Cliente", .HeaderText = "Cliente", .Width = 150})
        dgvListadoReservas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Telefono_Cliente", .HeaderText = "Teléfono", .Width = 110})
        dgvListadoReservas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Estado", .HeaderText = "Estado", .Width = 95})
        dgvListadoReservas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Monto_Total", .HeaderText = "Monto", .Width = 95, .DefaultCellStyle = New DataGridViewCellStyle() With {.Format = "C2", .Alignment = DataGridViewContentAlignment.MiddleRight}})
        dgvListadoReservas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Creador_Reserva", .HeaderText = "Atendido Por", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill})

        ' Configuración Grilla 2: Estadísticas por Estado
        dgvEstadisticasEstado.AutoGenerateColumns = False
        dgvEstadisticasEstado.Columns.Clear()
        dgvEstadisticasEstado.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Estado", .HeaderText = "Estado de la Reserva", .Width = 200})
        dgvEstadisticasEstado.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Cantidad_Reservas", .HeaderText = "Cantidad de Reservas", .Width = 180, .DefaultCellStyle = New DataGridViewCellStyle() With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvEstadisticasEstado.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Monto_Total_Facturado", .HeaderText = "Monto Facturado", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .DefaultCellStyle = New DataGridViewCellStyle() With {.Format = "C2", .Alignment = DataGridViewContentAlignment.MiddleRight}})

        ' Configuración Grilla 3: Ranking de Canchas
        dgvRankingCanchas.AutoGenerateColumns = False
        dgvRankingCanchas.Columns.Clear()
        dgvRankingCanchas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Cancha", .HeaderText = "Cancha", .Width = 240})
        dgvRankingCanchas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Deporte", .HeaderText = "Deporte", .Width = 150})
        dgvRankingCanchas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Total_Turnos_Reservados", .HeaderText = "Turnos Reservados", .Width = 160, .DefaultCellStyle = New DataGridViewCellStyle() With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvRankingCanchas.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Total_Recaudado", .HeaderText = "Total Recaudado", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .DefaultCellStyle = New DataGridViewCellStyle() With {.Format = "C2", .Alignment = DataGridViewContentAlignment.MiddleRight}})

        ' Configuración Grilla 4: Historial por Cliente
        dgvClientes.AutoGenerateColumns = False
        dgvClientes.Columns.Clear()
        dgvClientes.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Nombre_Cliente", .HeaderText = "Nombre del Cliente", .Width = 220})
        dgvClientes.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Telefono_Cliente", .HeaderText = "Teléfono", .Width = 130})
        dgvClientes.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Total_Reservas", .HeaderText = "Total Reservas", .Width = 120, .DefaultCellStyle = New DataGridViewCellStyle() With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvClientes.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Reservas_Efectivas", .HeaderText = "Efectivas/Confirmadas", .Width = 150, .DefaultCellStyle = New DataGridViewCellStyle() With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvClientes.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Reservas_Canceladas", .HeaderText = "Canceladas", .Width = 110, .DefaultCellStyle = New DataGridViewCellStyle() With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvClientes.Columns.Add(New DataGridViewTextBoxColumn() With {.DataPropertyName = "Total_Gastado", .HeaderText = "Total Gastado", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .DefaultCellStyle = New DataGridViewCellStyle() With {.Format = "C2", .Alignment = DataGridViewContentAlignment.MiddleRight}})
    End Sub

    Private Sub chkFiltrarFechas_CheckedChanged(sender As Object, e As EventArgs) Handles chkFiltrarFechas.CheckedChanged
        If dtpFechaDesde Is Nothing OrElse dtpFechaHasta Is Nothing Then Return
        dtpFechaDesde.Enabled = chkFiltrarFechas.Checked
        dtpFechaHasta.Enabled = chkFiltrarFechas.Checked
    End Sub

    Private Sub cmdConsultar_Click(sender As Object, e As EventArgs) Handles cmdConsultar.Click
        ConsultarReportes()
    End Sub

    Public Sub ConsultarReportes()
        Try
            Dim fechaDesde As Nullable(Of DateTime) = Nothing
            Dim fechaHasta As Nullable(Of DateTime) = Nothing

            If chkFiltrarFechas.Checked Then
                If dtpFechaDesde.Value.Date > dtpFechaHasta.Value.Date Then
                    MessageBox.Show("La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.", "Filtro de Fechas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                fechaDesde = dtpFechaDesde.Value.Date
                fechaHasta = dtpFechaHasta.Value.Date
            End If

            Dim estado = If(cboEstado.SelectedItem IsNot Nothing, cboEstado.SelectedItem.ToString(), "TODOS")
            Dim cliente = txtCliente.Text.Trim()

            Dim idDeporte As Integer = 0
            If cboDeporte.SelectedValue IsNot Nothing Then
                Integer.TryParse(cboDeporte.SelectedValue.ToString(), idDeporte)
            End If

            Dim idCancha As Integer = 0
            If cboCancha.SelectedValue IsNot Nothing Then
                Integer.TryParse(cboCancha.SelectedValue.ToString(), idCancha)
            End If

            Dim listaReservas = _reporteService.ObtenerReservasFiltradas(fechaDesde, fechaHasta, estado, idCancha, idDeporte, cliente)
            dgvListadoReservas.DataSource = listaReservas

            Dim listaEstados = _reporteService.ObtenerEstadisticasPorEstado(fechaDesde, fechaHasta)
            dgvEstadisticasEstado.DataSource = listaEstados

            Dim listaRanking = _reporteService.ObtenerRankingCanchas(fechaDesde, fechaHasta)
            dgvRankingCanchas.DataSource = listaRanking

            Dim listaClientes = _reporteService.ObtenerReservasPorCliente(cliente)
            dgvClientes.DataSource = listaClientes

            ActualizarTotales(listaReservas)
        Catch ex As ValidacionException
            MessageBox.Show(ex.Message, "Parámetros Inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Error al generar reportes:" & Environment.NewLine & ex.Message, "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ActualizarTotales(listaReservas As List(Of ReporteReservaItem))
        Dim totalRegistros As Integer = listaReservas.Count
        Dim totalFacturado As Decimal = 0

        For Each r In listaReservas
            If r.Estado <> "Cancelada" Then
                totalFacturado += r.Monto_Total
            End If
        Next

        lblTotalRegistros.Text = "Total de Turnos: " & totalRegistros.ToString()
        lblTotalFacturado.Text = "Monto Total Recaudado: " & totalFacturado.ToString("C2")
    End Sub

    Private Sub cmdLimpiar_Click(sender As Object, e As EventArgs) Handles cmdLimpiar.Click
        chkFiltrarFechas.Checked = False
        cboEstado.SelectedIndex = 0
        cboDeporte.SelectedIndex = 0
        cboCancha.SelectedIndex = 0
        txtCliente.Clear()
        ConsultarReportes()
    End Sub

    Private Sub cmdExportarCSV_Click(sender As Object, e As EventArgs) Handles cmdExportarCSV.Click
        Dim dgvActual As DataGridView = ObtenerGrillaActiva()

        If dgvActual Is Nothing OrElse dgvActual.Rows.Count = 0 Then
            MessageBox.Show("No hay datos en la pestaña actual para exportar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        sfdExportar.FileName = "Reporte_" & tabReportes.SelectedTab.Text.Replace(" ", "_") & "_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".csv"

        If sfdExportar.ShowDialog(Me) = DialogResult.OK Then
            Try
                ExportarDataGridViewACSV(dgvActual, sfdExportar.FileName)
                MessageBox.Show("Reporte exportado exitosamente a:" & Environment.NewLine & sfdExportar.FileName,
                                "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Error al exportar archivo:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Function ObtenerGrillaActiva() As DataGridView
        Select Case tabReportes.SelectedIndex
            Case 0 : Return dgvListadoReservas
            Case 1 : Return dgvEstadisticasEstado
            Case 2 : Return dgvRankingCanchas
            Case 3 : Return dgvClientes
            Case Else : Return dgvListadoReservas
        End Select
    End Function

    Private Sub ExportarDataGridViewACSV(dgv As DataGridView, rutaArchivo As String)
        Dim sb As New StringBuilder()

        ' Encabezados
        Dim encabezados As New List(Of String)()
        For Each col As DataGridViewColumn In dgv.Columns
            If col.Visible Then
                encabezados.Add("""" & col.HeaderText.Replace("""", """""") & """")
            End If
        Next
        sb.AppendLine(String.Join(";", encabezados.ToArray()))

        ' Filas
        For Each row As DataGridViewRow In dgv.Rows
            If Not row.IsNewRow Then
                Dim valores As New List(Of String)()
                For Each col As DataGridViewColumn In dgv.Columns
                    If col.Visible Then
                        Dim val = row.Cells(col.Index).FormattedValue
                        Dim texto = If(val IsNot Nothing, val.ToString(), "")
                        valores.Add("""" & texto.Replace("""", """""") & """")
                    End If
                Next
                sb.AppendLine(String.Join(";", valores.ToArray()))
            End If
        Next

        ' Escribir con UTF-8 con BOM para que Microsoft Excel en español reconozca tildes, eñes y signos monetarios
        File.WriteAllText(rutaArchivo, sb.ToString(), New UTF8Encoding(True))
    End Sub

    Private Sub cmdCerrar_Click(sender As Object, e As EventArgs) Handles cmdCerrar.Click
        Me.Close()
    End Sub
End Class
