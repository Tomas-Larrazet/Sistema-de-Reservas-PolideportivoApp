<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReportesReservas
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTituloHeader As System.Windows.Forms.Label
    Friend WithEvents lblDescripcionHeader As System.Windows.Forms.Label
    Friend WithEvents grpFiltros As System.Windows.Forms.GroupBox
    Friend WithEvents chkFiltrarFechas As System.Windows.Forms.CheckBox
    Friend WithEvents lblFechaDesde As System.Windows.Forms.Label
    Friend WithEvents dtpFechaDesde As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblFechaHasta As System.Windows.Forms.Label
    Friend WithEvents dtpFechaHasta As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblEstado As System.Windows.Forms.Label
    Friend WithEvents cboEstado As System.Windows.Forms.ComboBox
    Friend WithEvents lblDeporte As System.Windows.Forms.Label
    Friend WithEvents cboDeporte As System.Windows.Forms.ComboBox
    Friend WithEvents lblCancha As System.Windows.Forms.Label
    Friend WithEvents cboCancha As System.Windows.Forms.ComboBox
    Friend WithEvents lblCliente As System.Windows.Forms.Label
    Friend WithEvents txtCliente As System.Windows.Forms.TextBox
    Friend WithEvents cmdConsultar As System.Windows.Forms.Button
    Friend WithEvents cmdLimpiar As System.Windows.Forms.Button
    Friend WithEvents tabReportes As System.Windows.Forms.TabControl
    Friend WithEvents tabListadoGeneral As System.Windows.Forms.TabPage
    Friend WithEvents tabEstadisticasEstado As System.Windows.Forms.TabPage
    Friend WithEvents tabRankingCanchas As System.Windows.Forms.TabPage
    Friend WithEvents tabClientes As System.Windows.Forms.TabPage
    Friend WithEvents dgvListadoReservas As System.Windows.Forms.DataGridView
    Friend WithEvents dgvEstadisticasEstado As System.Windows.Forms.DataGridView
    Friend WithEvents dgvRankingCanchas As System.Windows.Forms.DataGridView
    Friend WithEvents dgvClientes As System.Windows.Forms.DataGridView
    Friend WithEvents pnlTotales As System.Windows.Forms.Panel
    Friend WithEvents lblTotalRegistros As System.Windows.Forms.Label
    Friend WithEvents lblTotalFacturado As System.Windows.Forms.Label
    Friend WithEvents cmdExportarCSV As System.Windows.Forms.Button
    Friend WithEvents cmdCerrar As System.Windows.Forms.Button
    Friend WithEvents sfdExportar As System.Windows.Forms.SaveFileDialog

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim dataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim dataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim dataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim dataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblDescripcionHeader = New System.Windows.Forms.Label()
        Me.lblTituloHeader = New System.Windows.Forms.Label()
        Me.grpFiltros = New System.Windows.Forms.GroupBox()
        Me.cmdLimpiar = New System.Windows.Forms.Button()
        Me.cmdConsultar = New System.Windows.Forms.Button()
        Me.txtCliente = New System.Windows.Forms.TextBox()
        Me.lblCliente = New System.Windows.Forms.Label()
        Me.cboCancha = New System.Windows.Forms.ComboBox()
        Me.lblCancha = New System.Windows.Forms.Label()
        Me.cboDeporte = New System.Windows.Forms.ComboBox()
        Me.lblDeporte = New System.Windows.Forms.Label()
        Me.cboEstado = New System.Windows.Forms.ComboBox()
        Me.lblEstado = New System.Windows.Forms.Label()
        Me.dtpFechaHasta = New System.Windows.Forms.DateTimePicker()
        Me.lblFechaHasta = New System.Windows.Forms.Label()
        Me.dtpFechaDesde = New System.Windows.Forms.DateTimePicker()
        Me.lblFechaDesde = New System.Windows.Forms.Label()
        Me.chkFiltrarFechas = New System.Windows.Forms.CheckBox()
        Me.tabReportes = New System.Windows.Forms.TabControl()
        Me.tabListadoGeneral = New System.Windows.Forms.TabPage()
        Me.dgvListadoReservas = New System.Windows.Forms.DataGridView()
        Me.tabEstadisticasEstado = New System.Windows.Forms.TabPage()
        Me.dgvEstadisticasEstado = New System.Windows.Forms.DataGridView()
        Me.tabRankingCanchas = New System.Windows.Forms.TabPage()
        Me.dgvRankingCanchas = New System.Windows.Forms.DataGridView()
        Me.tabClientes = New System.Windows.Forms.TabPage()
        Me.dgvClientes = New System.Windows.Forms.DataGridView()
        Me.pnlTotales = New System.Windows.Forms.Panel()
        Me.cmdCerrar = New System.Windows.Forms.Button()
        Me.cmdExportarCSV = New System.Windows.Forms.Button()
        Me.lblTotalFacturado = New System.Windows.Forms.Label()
        Me.lblTotalRegistros = New System.Windows.Forms.Label()
        Me.sfdExportar = New System.Windows.Forms.SaveFileDialog()
        Me.pnlHeader.SuspendLayout()
        Me.grpFiltros.SuspendLayout()
        Me.tabReportes.SuspendLayout()
        Me.tabListadoGeneral.SuspendLayout()
        CType(Me.dgvListadoReservas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabEstadisticasEstado.SuspendLayout()
        CType(Me.dgvEstadisticasEstado, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabRankingCanchas.SuspendLayout()
        CType(Me.dgvRankingCanchas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabClientes.SuspendLayout()
        CType(Me.dgvClientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTotales.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblDescripcionHeader)
        Me.pnlHeader.Controls.Add(Me.lblTituloHeader)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1044, 65)
        Me.pnlHeader.TabIndex = 0
        '
        'lblDescripcionHeader
        '
        Me.lblDescripcionHeader.AutoSize = True
        Me.lblDescripcionHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblDescripcionHeader.Location = New System.Drawing.Point(22, 38)
        Me.lblDescripcionHeader.Name = "lblDescripcionHeader"
        Me.lblDescripcionHeader.Size = New System.Drawing.Size(515, 15)
        Me.lblDescripcionHeader.TabIndex = 1
        Me.lblDescripcionHeader.Text = "Consulta de historial de turnos, estadísticas por estado, ranking de canchas y clientes frecuentes."
        '
        'lblTituloHeader
        '
        Me.lblTituloHeader.AutoSize = True
        Me.lblTituloHeader.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTituloHeader.ForeColor = System.Drawing.Color.White
        Me.lblTituloHeader.Location = New System.Drawing.Point(20, 10)
        Me.lblTituloHeader.Name = "lblTituloHeader"
        Me.lblTituloHeader.Size = New System.Drawing.Size(347, 25)
        Me.lblTituloHeader.TabIndex = 0
        Me.lblTituloHeader.Text = "REPORTES Y LISTADOS DE RESERVAS"
        '
        'grpFiltros
        '
        Me.grpFiltros.BackColor = System.Drawing.Color.White
        Me.grpFiltros.Controls.Add(Me.cmdLimpiar)
        Me.grpFiltros.Controls.Add(Me.cmdConsultar)
        Me.grpFiltros.Controls.Add(Me.txtCliente)
        Me.grpFiltros.Controls.Add(Me.lblCliente)
        Me.grpFiltros.Controls.Add(Me.cboCancha)
        Me.grpFiltros.Controls.Add(Me.lblCancha)
        Me.grpFiltros.Controls.Add(Me.cboDeporte)
        Me.grpFiltros.Controls.Add(Me.lblDeporte)
        Me.grpFiltros.Controls.Add(Me.cboEstado)
        Me.grpFiltros.Controls.Add(Me.lblEstado)
        Me.grpFiltros.Controls.Add(Me.dtpFechaHasta)
        Me.grpFiltros.Controls.Add(Me.lblFechaHasta)
        Me.grpFiltros.Controls.Add(Me.dtpFechaDesde)
        Me.grpFiltros.Controls.Add(Me.lblFechaDesde)
        Me.grpFiltros.Controls.Add(Me.chkFiltrarFechas)
        Me.grpFiltros.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpFiltros.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpFiltros.Location = New System.Drawing.Point(0, 65)
        Me.grpFiltros.Name = "grpFiltros"
        Me.grpFiltros.Size = New System.Drawing.Size(1044, 95)
        Me.grpFiltros.TabIndex = 1
        Me.grpFiltros.TabStop = False
        Me.grpFiltros.Text = " Parámetros de Búsqueda y Filtros "
        '
        'cboEstado
        '
        Me.cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboEstado.FormattingEnabled = True
        Me.cboEstado.Items.AddRange(New Object() {"TODOS", "Pendiente", "Confirmada", "Efectuada", "Cancelada"})
        Me.cboEstado.Location = New System.Drawing.Point(420, 52)
        Me.cboEstado.Name = "cboEstado"
        Me.cboEstado.Size = New System.Drawing.Size(105, 23)
        Me.cboEstado.TabIndex = 6
        '
        'lblEstado
        '
        Me.lblEstado.AutoSize = True
        Me.lblEstado.Location = New System.Drawing.Point(417, 30)
        Me.lblEstado.Name = "lblEstado"
        Me.lblEstado.Size = New System.Drawing.Size(45, 15)
        Me.lblEstado.TabIndex = 5
        Me.lblEstado.Text = "Estado:"
        '
        'cboDeporte
        '
        Me.cboDeporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDeporte.FormattingEnabled = True
        Me.cboDeporte.Location = New System.Drawing.Point(535, 52)
        Me.cboDeporte.Name = "cboDeporte"
        Me.cboDeporte.Size = New System.Drawing.Size(115, 23)
        Me.cboDeporte.TabIndex = 8
        '
        'lblDeporte
        '
        Me.lblDeporte.AutoSize = True
        Me.lblDeporte.Location = New System.Drawing.Point(532, 30)
        Me.lblDeporte.Name = "lblDeporte"
        Me.lblDeporte.Size = New System.Drawing.Size(52, 15)
        Me.lblDeporte.TabIndex = 7
        Me.lblDeporte.Text = "Deporte:"
        '
        'cboCancha
        '
        Me.cboCancha.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCancha.FormattingEnabled = True
        Me.cboCancha.Location = New System.Drawing.Point(660, 52)
        Me.cboCancha.Name = "cboCancha"
        Me.cboCancha.Size = New System.Drawing.Size(130, 23)
        Me.cboCancha.TabIndex = 10
        '
        'lblCancha
        '
        Me.lblCancha.AutoSize = True
        Me.lblCancha.Location = New System.Drawing.Point(657, 30)
        Me.lblCancha.Name = "lblCancha"
        Me.lblCancha.Size = New System.Drawing.Size(50, 15)
        Me.lblCancha.TabIndex = 9
        Me.lblCancha.Text = "Cancha:"
        '
        'txtCliente
        '
        Me.txtCliente.Location = New System.Drawing.Point(800, 52)
        Me.txtCliente.Name = "txtCliente"
        Me.txtCliente.Size = New System.Drawing.Size(120, 23)
        Me.txtCliente.TabIndex = 12
        '
        'lblCliente
        '
        Me.lblCliente.AutoSize = True
        Me.lblCliente.Location = New System.Drawing.Point(797, 30)
        Me.lblCliente.Name = "lblCliente"
        Me.lblCliente.Size = New System.Drawing.Size(101, 15)
        Me.lblCliente.TabIndex = 11
        Me.lblCliente.Text = "Cliente / Teléfono:"
        '
        'cmdConsultar
        '
        Me.cmdConsultar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdConsultar.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.cmdConsultar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdConsultar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdConsultar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdConsultar.ForeColor = System.Drawing.Color.White
        Me.cmdConsultar.Location = New System.Drawing.Point(930, 48)
        Me.cmdConsultar.Name = "cmdConsultar"
        Me.cmdConsultar.Size = New System.Drawing.Size(100, 32)
        Me.cmdConsultar.TabIndex = 13
        Me.cmdConsultar.Text = "🔍 &Consultar"
        Me.cmdConsultar.UseVisualStyleBackColor = False
        '
        'cmdLimpiar
        '
        Me.cmdLimpiar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdLimpiar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdLimpiar.Location = New System.Drawing.Point(1036, 48)
        Me.cmdLimpiar.Name = "cmdLimpiar"
        Me.cmdLimpiar.Size = New System.Drawing.Size(75, 32)
        Me.cmdLimpiar.TabIndex = 14
        Me.cmdLimpiar.Text = "&Limpiar"
        Me.cmdLimpiar.UseVisualStyleBackColor = True
        '
        'dtpFechaHasta
        '
        Me.dtpFechaHasta.Enabled = False
        Me.dtpFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFechaHasta.Location = New System.Drawing.Point(310, 52)
        Me.dtpFechaHasta.Name = "dtpFechaHasta"
        Me.dtpFechaHasta.Size = New System.Drawing.Size(125, 23)
        Me.dtpFechaHasta.TabIndex = 4
        '
        'lblFechaHasta
        '
        Me.lblFechaHasta.AutoSize = True
        Me.lblFechaHasta.Location = New System.Drawing.Point(307, 30)
        Me.lblFechaHasta.Name = "lblFechaHasta"
        Me.lblFechaHasta.Size = New System.Drawing.Size(74, 15)
        Me.lblFechaHasta.TabIndex = 3
        Me.lblFechaHasta.Text = "Fecha Hasta:"
        '
        'dtpFechaDesde
        '
        Me.dtpFechaDesde.Enabled = False
        Me.dtpFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFechaDesde.Location = New System.Drawing.Point(165, 52)
        Me.dtpFechaDesde.Name = "dtpFechaDesde"
        Me.dtpFechaDesde.Size = New System.Drawing.Size(125, 23)
        Me.dtpFechaDesde.TabIndex = 2
        '
        'lblFechaDesde
        '
        Me.lblFechaDesde.AutoSize = True
        Me.lblFechaDesde.Location = New System.Drawing.Point(162, 30)
        Me.lblFechaDesde.Name = "lblFechaDesde"
        Me.lblFechaDesde.Size = New System.Drawing.Size(76, 15)
        Me.lblFechaDesde.TabIndex = 1
        Me.lblFechaDesde.Text = "Fecha Desde:"
        '
        'chkFiltrarFechas
        '
        Me.chkFiltrarFechas.AutoSize = True
        Me.chkFiltrarFechas.Location = New System.Drawing.Point(25, 54)
        Me.chkFiltrarFechas.Name = "chkFiltrarFechas"
        Me.chkFiltrarFechas.Size = New System.Drawing.Size(117, 19)
        Me.chkFiltrarFechas.TabIndex = 0
        Me.chkFiltrarFechas.Text = "Filtrar por Fechas"
        Me.chkFiltrarFechas.UseVisualStyleBackColor = True
        '
        'tabReportes
        '
        Me.tabReportes.Controls.Add(Me.tabListadoGeneral)
        Me.tabReportes.Controls.Add(Me.tabEstadisticasEstado)
        Me.tabReportes.Controls.Add(Me.tabRankingCanchas)
        Me.tabReportes.Controls.Add(Me.tabClientes)
        Me.tabReportes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabReportes.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.tabReportes.Location = New System.Drawing.Point(0, 160)
        Me.tabReportes.Name = "tabReportes"
        Me.tabReportes.SelectedIndex = 0
        Me.tabReportes.Size = New System.Drawing.Size(1044, 430)
        Me.tabReportes.TabIndex = 2
        '
        'tabListadoGeneral
        '
        Me.tabListadoGeneral.Controls.Add(Me.dgvListadoReservas)
        Me.tabListadoGeneral.Location = New System.Drawing.Point(4, 26)
        Me.tabListadoGeneral.Name = "tabListadoGeneral"
        Me.tabListadoGeneral.Padding = New System.Windows.Forms.Padding(3)
        Me.tabListadoGeneral.Size = New System.Drawing.Size(1036, 400)
        Me.tabListadoGeneral.TabIndex = 0
        Me.tabListadoGeneral.Text = "📋 Listado Detallado de Reservas"
        Me.tabListadoGeneral.UseVisualStyleBackColor = True
        '
        'dgvListadoReservas
        '
        Me.dgvListadoReservas.AllowUserToAddRows = False
        Me.dgvListadoReservas.AllowUserToDeleteRows = False
        Me.dgvListadoReservas.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dgvListadoReservas.BorderStyle = System.Windows.Forms.BorderStyle.None
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(245, Byte), Integer))
        dataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvListadoReservas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1
        Me.dgvListadoReservas.ColumnHeadersHeight = 30
        Me.dgvListadoReservas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvListadoReservas.EnableHeadersVisualStyles = False
        Me.dgvListadoReservas.Location = New System.Drawing.Point(3, 3)
        Me.dgvListadoReservas.MultiSelect = False
        Me.dgvListadoReservas.Name = "dgvListadoReservas"
        Me.dgvListadoReservas.ReadOnly = True
        Me.dgvListadoReservas.RowHeadersVisible = False
        Me.dgvListadoReservas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvListadoReservas.Size = New System.Drawing.Size(1030, 394)
        Me.dgvListadoReservas.TabIndex = 0
        '
        'tabEstadisticasEstado
        '
        Me.tabEstadisticasEstado.Controls.Add(Me.dgvEstadisticasEstado)
        Me.tabEstadisticasEstado.Location = New System.Drawing.Point(4, 26)
        Me.tabEstadisticasEstado.Name = "tabEstadisticasEstado"
        Me.tabEstadisticasEstado.Padding = New System.Windows.Forms.Padding(3)
        Me.tabEstadisticasEstado.Size = New System.Drawing.Size(1036, 400)
        Me.tabEstadisticasEstado.TabIndex = 1
        Me.tabEstadisticasEstado.Text = "📊 Resumen por Estado"
        Me.tabEstadisticasEstado.UseVisualStyleBackColor = True
        '
        'dgvEstadisticasEstado
        '
        Me.dgvEstadisticasEstado.AllowUserToAddRows = False
        Me.dgvEstadisticasEstado.AllowUserToDeleteRows = False
        Me.dgvEstadisticasEstado.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dgvEstadisticasEstado.BorderStyle = System.Windows.Forms.BorderStyle.None
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(245, Byte), Integer))
        dataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvEstadisticasEstado.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2
        Me.dgvEstadisticasEstado.ColumnHeadersHeight = 30
        Me.dgvEstadisticasEstado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvEstadisticasEstado.EnableHeadersVisualStyles = False
        Me.dgvEstadisticasEstado.Location = New System.Drawing.Point(3, 3)
        Me.dgvEstadisticasEstado.MultiSelect = False
        Me.dgvEstadisticasEstado.Name = "dgvEstadisticasEstado"
        Me.dgvEstadisticasEstado.ReadOnly = True
        Me.dgvEstadisticasEstado.RowHeadersVisible = False
        Me.dgvEstadisticasEstado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvEstadisticasEstado.Size = New System.Drawing.Size(1030, 394)
        Me.dgvEstadisticasEstado.TabIndex = 0
        '
        'tabRankingCanchas
        '
        Me.tabRankingCanchas.Controls.Add(Me.dgvRankingCanchas)
        Me.tabRankingCanchas.Location = New System.Drawing.Point(4, 26)
        Me.tabRankingCanchas.Name = "tabRankingCanchas"
        Me.tabRankingCanchas.Padding = New System.Windows.Forms.Padding(3)
        Me.tabRankingCanchas.Size = New System.Drawing.Size(1036, 400)
        Me.tabRankingCanchas.TabIndex = 2
        Me.tabRankingCanchas.Text = "🏆 Ranking de Canchas"
        Me.tabRankingCanchas.UseVisualStyleBackColor = True
        '
        'dgvRankingCanchas
        '
        Me.dgvRankingCanchas.AllowUserToAddRows = False
        Me.dgvRankingCanchas.AllowUserToDeleteRows = False
        Me.dgvRankingCanchas.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dgvRankingCanchas.BorderStyle = System.Windows.Forms.BorderStyle.None
        dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(245, Byte), Integer))
        dataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvRankingCanchas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3
        Me.dgvRankingCanchas.ColumnHeadersHeight = 30
        Me.dgvRankingCanchas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvRankingCanchas.EnableHeadersVisualStyles = False
        Me.dgvRankingCanchas.Location = New System.Drawing.Point(3, 3)
        Me.dgvRankingCanchas.MultiSelect = False
        Me.dgvRankingCanchas.Name = "dgvRankingCanchas"
        Me.dgvRankingCanchas.ReadOnly = True
        Me.dgvRankingCanchas.RowHeadersVisible = False
        Me.dgvRankingCanchas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRankingCanchas.Size = New System.Drawing.Size(1030, 394)
        Me.dgvRankingCanchas.TabIndex = 0
        '
        'tabClientes
        '
        Me.tabClientes.Controls.Add(Me.dgvClientes)
        Me.tabClientes.Location = New System.Drawing.Point(4, 26)
        Me.tabClientes.Name = "tabClientes"
        Me.tabClientes.Padding = New System.Windows.Forms.Padding(3)
        Me.tabClientes.Size = New System.Drawing.Size(1036, 400)
        Me.tabClientes.TabIndex = 3
        Me.tabClientes.Text = "👤 Historial por Cliente"
        Me.tabClientes.UseVisualStyleBackColor = True
        '
        'dgvClientes
        '
        Me.dgvClientes.AllowUserToAddRows = False
        Me.dgvClientes.AllowUserToDeleteRows = False
        Me.dgvClientes.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dgvClientes.BorderStyle = System.Windows.Forms.BorderStyle.None
        dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(245, Byte), Integer))
        dataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvClientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4
        Me.dgvClientes.ColumnHeadersHeight = 30
        Me.dgvClientes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvClientes.EnableHeadersVisualStyles = False
        Me.dgvClientes.Location = New System.Drawing.Point(3, 3)
        Me.dgvClientes.MultiSelect = False
        Me.dgvClientes.Name = "dgvClientes"
        Me.dgvClientes.ReadOnly = True
        Me.dgvClientes.RowHeadersVisible = False
        Me.dgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvClientes.Size = New System.Drawing.Size(1030, 394)
        Me.dgvClientes.TabIndex = 0
        '
        'pnlTotales
        '
        Me.pnlTotales.BackColor = System.Drawing.Color.White
        Me.pnlTotales.Controls.Add(Me.cmdCerrar)
        Me.pnlTotales.Controls.Add(Me.cmdExportarCSV)
        Me.pnlTotales.Controls.Add(Me.lblTotalFacturado)
        Me.pnlTotales.Controls.Add(Me.lblTotalRegistros)
        Me.pnlTotales.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlTotales.Location = New System.Drawing.Point(0, 590)
        Me.pnlTotales.Name = "pnlTotales"
        Me.pnlTotales.Size = New System.Drawing.Size(1044, 55)
        Me.pnlTotales.TabIndex = 3
        '
        'cmdCerrar
        '
        Me.cmdCerrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdCerrar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdCerrar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmdCerrar.Location = New System.Drawing.Point(925, 12)
        Me.cmdCerrar.Name = "cmdCerrar"
        Me.cmdCerrar.Size = New System.Drawing.Size(100, 32)
        Me.cmdCerrar.TabIndex = 3
        Me.cmdCerrar.Text = "&Cerrar"
        Me.cmdCerrar.UseVisualStyleBackColor = True
        '
        'cmdExportarCSV
        '
        Me.cmdExportarCSV.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdExportarCSV.BackColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.cmdExportarCSV.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdExportarCSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdExportarCSV.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdExportarCSV.ForeColor = System.Drawing.Color.White
        Me.cmdExportarCSV.Location = New System.Drawing.Point(750, 12)
        Me.cmdExportarCSV.Name = "cmdExportarCSV"
        Me.cmdExportarCSV.Size = New System.Drawing.Size(165, 32)
        Me.cmdExportarCSV.TabIndex = 2
        Me.cmdExportarCSV.Text = "📥 &Exportar a CSV"
        Me.cmdExportarCSV.UseVisualStyleBackColor = False
        '
        'lblTotalFacturado
        '
        Me.lblTotalFacturado.AutoSize = True
        Me.lblTotalFacturado.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalFacturado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.lblTotalFacturado.Location = New System.Drawing.Point(260, 18)
        Me.lblTotalFacturado.Name = "lblTotalFacturado"
        Me.lblTotalFacturado.Size = New System.Drawing.Size(168, 19)
        Me.lblTotalFacturado.TabIndex = 1
        Me.lblTotalFacturado.Text = "Monto Recaudado: $0.00"
        '
        'lblTotalRegistros
        '
        Me.lblTotalRegistros.AutoSize = True
        Me.lblTotalRegistros.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalRegistros.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.lblTotalRegistros.Location = New System.Drawing.Point(20, 18)
        Me.lblTotalRegistros.Name = "lblTotalRegistros"
        Me.lblTotalRegistros.Size = New System.Drawing.Size(155, 19)
        Me.lblTotalRegistros.TabIndex = 0
        Me.lblTotalRegistros.Text = "Total de Registros: 0"
        '
        'sfdExportar
        '
        Me.sfdExportar.DefaultExt = "csv"
        Me.sfdExportar.Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*"
        Me.sfdExportar.Title = "Guardar Reporte"
        '
        'frmReportesReservas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1044, 645)
        Me.Controls.Add(Me.tabReportes)
        Me.Controls.Add(Me.pnlTotales)
        Me.Controls.Add(Me.grpFiltros)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "frmReportesReservas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Reportes y Listados de Reservas - Polideportivo"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.grpFiltros.ResumeLayout(False)
        Me.grpFiltros.PerformLayout()
        Me.tabReportes.ResumeLayout(False)
        Me.tabListadoGeneral.ResumeLayout(False)
        CType(Me.dgvListadoReservas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabEstadisticasEstado.ResumeLayout(False)
        CType(Me.dgvEstadisticasEstado, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabRankingCanchas.ResumeLayout(False)
        CType(Me.dgvRankingCanchas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabClientes.ResumeLayout(False)
        CType(Me.dgvClientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTotales.ResumeLayout(False)
        Me.pnlTotales.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
End Class
