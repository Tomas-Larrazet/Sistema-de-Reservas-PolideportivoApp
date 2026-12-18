<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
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
    Friend WithEvents lblSubtituloHeader As System.Windows.Forms.Label
    Friend WithEvents cmdRefrescar As System.Windows.Forms.Button

    ' Panel Admin
    Friend WithEvents pnlAdmin As System.Windows.Forms.Panel
    Friend WithEvents tlpAdmin As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents grpGananciasMes As System.Windows.Forms.GroupBox
    Friend WithEvents lblGananciasMonto As System.Windows.Forms.Label
    Friend WithEvents lblGananciasDetalle As System.Windows.Forms.Label
    Friend WithEvents pnlChartGanancias As System.Windows.Forms.Panel
    Friend WithEvents grpHoraMasReservada As System.Windows.Forms.GroupBox
    Friend WithEvents lblHoraValor As System.Windows.Forms.Label
    Friend WithEvents lblHoraDetalle As System.Windows.Forms.Label
    Friend WithEvents pnlChartHoras As System.Windows.Forms.Panel
    Friend WithEvents grpCanchaMasReservada As System.Windows.Forms.GroupBox
    Friend WithEvents lblCanchaValor As System.Windows.Forms.Label
    Friend WithEvents lblCanchaDetalle As System.Windows.Forms.Label
    Friend WithEvents pnlChartCanchas As System.Windows.Forms.Panel

    ' Panel Canchero
    Friend WithEvents pnlCanchero As System.Windows.Forms.Panel
    Friend WithEvents grpReservasHoy As System.Windows.Forms.GroupBox
    Friend WithEvents dgvReservasHoy As System.Windows.Forms.DataGridView
    Friend WithEvents colHorario As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colCancha As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colDeporte As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colCliente As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTelefono As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colEstado As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents lblSinReservasHoy As System.Windows.Forms.Label

    ' Panel Profesor
    Friend WithEvents pnlProfesor As System.Windows.Forms.Panel
    Friend WithEvents grpActividadProxima As System.Windows.Forms.GroupBox
    Friend WithEvents lblNombreActividad As System.Windows.Forms.Label
    Friend WithEvents lblHorarioActividad As System.Windows.Forms.Label
    Friend WithEvents lblCanchaActividad As System.Windows.Forms.Label
    Friend WithEvents lblDescripcionActividad As System.Windows.Forms.Label
    Friend WithEvents lblVigenciaActividad As System.Windows.Forms.Label
    Friend WithEvents lblSinActividad As System.Windows.Forms.Label

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim dataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim dataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.cmdRefrescar = New System.Windows.Forms.Button()
        Me.lblSubtituloHeader = New System.Windows.Forms.Label()
        Me.lblTituloHeader = New System.Windows.Forms.Label()
        Me.pnlAdmin = New System.Windows.Forms.Panel()
        Me.tlpAdmin = New System.Windows.Forms.TableLayoutPanel()
        Me.grpGananciasMes = New System.Windows.Forms.GroupBox()
        Me.pnlChartGanancias = New System.Windows.Forms.Panel()
        Me.lblGananciasDetalle = New System.Windows.Forms.Label()
        Me.lblGananciasMonto = New System.Windows.Forms.Label()
        Me.grpHoraMasReservada = New System.Windows.Forms.GroupBox()
        Me.pnlChartHoras = New System.Windows.Forms.Panel()
        Me.lblHoraDetalle = New System.Windows.Forms.Label()
        Me.lblHoraValor = New System.Windows.Forms.Label()
        Me.grpCanchaMasReservada = New System.Windows.Forms.GroupBox()
        Me.pnlChartCanchas = New System.Windows.Forms.Panel()
        Me.lblCanchaDetalle = New System.Windows.Forms.Label()
        Me.lblCanchaValor = New System.Windows.Forms.Label()
        Me.pnlCanchero = New System.Windows.Forms.Panel()
        Me.grpReservasHoy = New System.Windows.Forms.GroupBox()
        Me.lblSinReservasHoy = New System.Windows.Forms.Label()
        Me.dgvReservasHoy = New System.Windows.Forms.DataGridView()
        Me.colHorario = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCancha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDeporte = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCliente = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTelefono = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colEstado = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pnlProfesor = New System.Windows.Forms.Panel()
        Me.grpActividadProxima = New System.Windows.Forms.GroupBox()
        Me.lblSinActividad = New System.Windows.Forms.Label()
        Me.lblVigenciaActividad = New System.Windows.Forms.Label()
        Me.lblDescripcionActividad = New System.Windows.Forms.Label()
        Me.lblCanchaActividad = New System.Windows.Forms.Label()
        Me.lblHorarioActividad = New System.Windows.Forms.Label()
        Me.lblNombreActividad = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.pnlAdmin.SuspendLayout()
        Me.tlpAdmin.SuspendLayout()
        Me.grpGananciasMes.SuspendLayout()
        Me.pnlChartGanancias.SuspendLayout()
        Me.grpHoraMasReservada.SuspendLayout()
        Me.pnlChartHoras.SuspendLayout()
        Me.grpCanchaMasReservada.SuspendLayout()
        Me.pnlChartCanchas.SuspendLayout()
        Me.pnlCanchero.SuspendLayout()
        Me.grpReservasHoy.SuspendLayout()
        CType(Me.dgvReservasHoy, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlProfesor.SuspendLayout()
        Me.grpActividadProxima.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.cmdRefrescar)
        Me.pnlHeader.Controls.Add(Me.lblSubtituloHeader)
        Me.pnlHeader.Controls.Add(Me.lblTituloHeader)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1008, 80)
        Me.pnlHeader.TabIndex = 0
        '
        'cmdRefrescar
        '
        Me.cmdRefrescar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdRefrescar.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.cmdRefrescar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdRefrescar.FlatAppearance.BorderSize = 0
        Me.cmdRefrescar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdRefrescar.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdRefrescar.ForeColor = System.Drawing.Color.White
        Me.cmdRefrescar.Location = New System.Drawing.Point(870, 22)
        Me.cmdRefrescar.Name = "cmdRefrescar"
        Me.cmdRefrescar.Size = New System.Drawing.Size(115, 36)
        Me.cmdRefrescar.TabIndex = 2
        Me.cmdRefrescar.Text = "Actualizar"
        Me.cmdRefrescar.UseVisualStyleBackColor = False
        '
        'lblSubtituloHeader
        '
        Me.lblSubtituloHeader.AutoSize = True
        Me.lblSubtituloHeader.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubtituloHeader.ForeColor = System.Drawing.Color.Gainsboro
        Me.lblSubtituloHeader.Location = New System.Drawing.Point(26, 46)
        Me.lblSubtituloHeader.Name = "lblSubtituloHeader"
        Me.lblSubtituloHeader.Size = New System.Drawing.Size(264, 17)
        Me.lblSubtituloHeader.TabIndex = 1
        Me.lblSubtituloHeader.Text = "Estadísticas y estado de operaciones del club"
        '
        'lblTituloHeader
        '
        Me.lblTituloHeader.AutoSize = True
        Me.lblTituloHeader.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloHeader.ForeColor = System.Drawing.Color.White
        Me.lblTituloHeader.Location = New System.Drawing.Point(24, 14)
        Me.lblTituloHeader.Name = "lblTituloHeader"
        Me.lblTituloHeader.Size = New System.Drawing.Size(206, 30)
        Me.lblTituloHeader.TabIndex = 0
        Me.lblTituloHeader.Text = "Panel de Bienvenida"
        '
        'pnlAdmin
        '
        Me.pnlAdmin.Controls.Add(Me.tlpAdmin)
        Me.pnlAdmin.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlAdmin.Location = New System.Drawing.Point(0, 80)
        Me.pnlAdmin.Name = "pnlAdmin"
        Me.pnlAdmin.Padding = New System.Windows.Forms.Padding(12)
        Me.pnlAdmin.Size = New System.Drawing.Size(1008, 600)
        Me.pnlAdmin.TabIndex = 1
        '
        'tlpAdmin
        '
        Me.tlpAdmin.ColumnCount = 2
        Me.tlpAdmin.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpAdmin.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpAdmin.Controls.Add(Me.grpGananciasMes, 0, 0)
        Me.tlpAdmin.Controls.Add(Me.grpHoraMasReservada, 1, 0)
        Me.tlpAdmin.Controls.Add(Me.grpCanchaMasReservada, 0, 1)
        Me.tlpAdmin.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpAdmin.Location = New System.Drawing.Point(12, 12)
        Me.tlpAdmin.Name = "tlpAdmin"
        Me.tlpAdmin.RowCount = 2
        Me.tlpAdmin.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52.0!))
        Me.tlpAdmin.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48.0!))
        Me.tlpAdmin.Size = New System.Drawing.Size(984, 576)
        Me.tlpAdmin.TabIndex = 0
        '
        'grpGananciasMes
        '
        Me.grpGananciasMes.BackColor = System.Drawing.Color.White
        Me.grpGananciasMes.Controls.Add(Me.pnlChartGanancias)
        Me.grpGananciasMes.Controls.Add(Me.lblGananciasDetalle)
        Me.grpGananciasMes.Controls.Add(Me.lblGananciasMonto)
        Me.grpGananciasMes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpGananciasMes.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpGananciasMes.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.grpGananciasMes.Location = New System.Drawing.Point(6, 6)
        Me.grpGananciasMes.Margin = New System.Windows.Forms.Padding(6)
        Me.grpGananciasMes.Name = "grpGananciasMes"
        Me.grpGananciasMes.Size = New System.Drawing.Size(480, 285)
        Me.grpGananciasMes.TabIndex = 0
        Me.grpGananciasMes.TabStop = False
        Me.grpGananciasMes.Text = "Ganancias del Mes Actual"
        '
        'pnlChartGanancias
        '
        Me.pnlChartGanancias.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlChartGanancias.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlChartGanancias.Location = New System.Drawing.Point(16, 95)
        Me.pnlChartGanancias.Name = "pnlChartGanancias"
        Me.pnlChartGanancias.Size = New System.Drawing.Size(448, 178)
        Me.pnlChartGanancias.TabIndex = 2
        '
        'lblGananciasDetalle
        '
        Me.lblGananciasDetalle.AutoSize = True
        Me.lblGananciasDetalle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGananciasDetalle.ForeColor = System.Drawing.Color.Gray
        Me.lblGananciasDetalle.Location = New System.Drawing.Point(16, 68)
        Me.lblGananciasDetalle.Name = "lblGananciasDetalle"
        Me.lblGananciasDetalle.Size = New System.Drawing.Size(213, 17)
        Me.lblGananciasDetalle.TabIndex = 1
        Me.lblGananciasDetalle.Text = "0 reservas cobradas o confirmadas"
        '
        'lblGananciasMonto
        '
        Me.lblGananciasMonto.AutoSize = True
        Me.lblGananciasMonto.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGananciasMonto.ForeColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.lblGananciasMonto.Location = New System.Drawing.Point(14, 26)
        Me.lblGananciasMonto.Name = "lblGananciasMonto"
        Me.lblGananciasMonto.Size = New System.Drawing.Size(95, 37)
        Me.lblGananciasMonto.TabIndex = 0
        Me.lblGananciasMonto.Text = "$ 0,00"
        '
        'grpHoraMasReservada
        '
        Me.grpHoraMasReservada.BackColor = System.Drawing.Color.White
        Me.grpHoraMasReservada.Controls.Add(Me.pnlChartHoras)
        Me.grpHoraMasReservada.Controls.Add(Me.lblHoraDetalle)
        Me.grpHoraMasReservada.Controls.Add(Me.lblHoraValor)
        Me.grpHoraMasReservada.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpHoraMasReservada.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpHoraMasReservada.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.grpHoraMasReservada.Location = New System.Drawing.Point(500, 6)
        Me.grpHoraMasReservada.Margin = New System.Windows.Forms.Padding(6)
        Me.grpHoraMasReservada.Name = "grpHoraMasReservada"
        Me.grpHoraMasReservada.Size = New System.Drawing.Size(480, 285)
        Me.grpHoraMasReservada.TabIndex = 1
        Me.grpHoraMasReservada.TabStop = False
        Me.grpHoraMasReservada.Text = "Hora Pico Más Reservada"
        '
        'pnlChartHoras
        '
        Me.pnlChartHoras.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlChartHoras.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlChartHoras.Location = New System.Drawing.Point(16, 95)
        Me.pnlChartHoras.Name = "pnlChartHoras"
        Me.pnlChartHoras.Size = New System.Drawing.Size(448, 178)
        Me.pnlChartHoras.TabIndex = 2
        '
        'lblHoraDetalle
        '
        Me.lblHoraDetalle.AutoSize = True
        Me.lblHoraDetalle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHoraDetalle.ForeColor = System.Drawing.Color.Gray
        Me.lblHoraDetalle.Location = New System.Drawing.Point(16, 68)
        Me.lblHoraDetalle.Name = "lblHoraDetalle"
        Me.lblHoraDetalle.Size = New System.Drawing.Size(155, 17)
        Me.lblHoraDetalle.TabIndex = 1
        Me.lblHoraDetalle.Text = "Total de turnos: 0 reservas"
        '
        'lblHoraValor
        '
        Me.lblHoraValor.AutoSize = True
        Me.lblHoraValor.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHoraValor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblHoraValor.Location = New System.Drawing.Point(14, 26)
        Me.lblHoraValor.Name = "lblHoraValor"
        Me.lblHoraValor.Size = New System.Drawing.Size(215, 37)
        Me.lblHoraValor.TabIndex = 0
        Me.lblHoraValor.Text = "20:00 - 21:00 hs"
        '
        'grpCanchaMasReservada
        '
        Me.grpCanchaMasReservada.BackColor = System.Drawing.Color.White
        Me.tlpAdmin.SetColumnSpan(Me.grpCanchaMasReservada, 2)
        Me.grpCanchaMasReservada.Controls.Add(Me.pnlChartCanchas)
        Me.grpCanchaMasReservada.Controls.Add(Me.lblCanchaDetalle)
        Me.grpCanchaMasReservada.Controls.Add(Me.lblCanchaValor)
        Me.grpCanchaMasReservada.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpCanchaMasReservada.Font = New System.Drawing.Font("Segoe UI Semibold", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpCanchaMasReservada.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.grpCanchaMasReservada.Location = New System.Drawing.Point(6, 297)
        Me.grpCanchaMasReservada.Margin = New System.Windows.Forms.Padding(6)
        Me.grpCanchaMasReservada.Name = "grpCanchaMasReservada"
        Me.grpCanchaMasReservada.Size = New System.Drawing.Size(974, 275)
        Me.grpCanchaMasReservada.TabIndex = 2
        Me.grpCanchaMasReservada.TabStop = False
        Me.grpCanchaMasReservada.Text = "Cancha Más Reservada (Mes Actual)"
        '
        'pnlChartCanchas
        '
        Me.pnlChartCanchas.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlChartCanchas.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlChartCanchas.Location = New System.Drawing.Point(16, 92)
        Me.pnlChartCanchas.Name = "pnlChartCanchas"
        Me.pnlChartCanchas.Size = New System.Drawing.Size(942, 170)
        Me.pnlChartCanchas.TabIndex = 2
        '
        'lblCanchaDetalle
        '
        Me.lblCanchaDetalle.AutoSize = True
        Me.lblCanchaDetalle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCanchaDetalle.ForeColor = System.Drawing.Color.Gray
        Me.lblCanchaDetalle.Location = New System.Drawing.Point(16, 66)
        Me.lblCanchaDetalle.Name = "lblCanchaDetalle"
        Me.lblCanchaDetalle.Size = New System.Drawing.Size(121, 17)
        Me.lblCanchaDetalle.TabIndex = 1
        Me.lblCanchaDetalle.Text = "0 turnos reservados"
        '
        'lblCanchaValor
        '
        Me.lblCanchaValor.AutoSize = True
        Me.lblCanchaValor.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCanchaValor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(173, Byte), Integer))
        Me.lblCanchaValor.Location = New System.Drawing.Point(14, 26)
        Me.lblCanchaValor.Name = "lblCanchaValor"
        Me.lblCanchaValor.Size = New System.Drawing.Size(176, 37)
        Me.lblCanchaValor.TabIndex = 0
        Me.lblCanchaValor.Text = "Cancha F5-A"
        '
        'pnlCanchero
        '
        Me.pnlCanchero.Controls.Add(Me.grpReservasHoy)
        Me.pnlCanchero.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCanchero.Location = New System.Drawing.Point(0, 80)
        Me.pnlCanchero.Name = "pnlCanchero"
        Me.pnlCanchero.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlCanchero.Size = New System.Drawing.Size(1008, 600)
        Me.pnlCanchero.TabIndex = 2
        '
        'grpReservasHoy
        '
        Me.grpReservasHoy.BackColor = System.Drawing.Color.White
        Me.grpReservasHoy.Controls.Add(Me.lblSinReservasHoy)
        Me.grpReservasHoy.Controls.Add(Me.dgvReservasHoy)
        Me.grpReservasHoy.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpReservasHoy.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpReservasHoy.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.grpReservasHoy.Location = New System.Drawing.Point(16, 16)
        Me.grpReservasHoy.Name = "grpReservasHoy"
        Me.grpReservasHoy.Padding = New System.Windows.Forms.Padding(12)
        Me.grpReservasHoy.Size = New System.Drawing.Size(976, 568)
        Me.grpReservasHoy.TabIndex = 0
        Me.grpReservasHoy.TabStop = False
        Me.grpReservasHoy.Text = "Reservas del Día de Hoy"
        '
        'lblSinReservasHoy
        '
        Me.lblSinReservasHoy.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblSinReservasHoy.AutoSize = True
        Me.lblSinReservasHoy.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSinReservasHoy.ForeColor = System.Drawing.Color.Gray
        Me.lblSinReservasHoy.Location = New System.Drawing.Point(338, 269)
        Me.lblSinReservasHoy.Name = "lblSinReservasHoy"
        Me.lblSinReservasHoy.Size = New System.Drawing.Size(306, 21)
        Me.lblSinReservasHoy.TabIndex = 1
        Me.lblSinReservasHoy.Text = "No hay reservas programadas para el resto del día."
        Me.lblSinReservasHoy.Visible = False
        '
        'dgvReservasHoy
        '
        Me.dgvReservasHoy.AllowUserToAddRows = False
        Me.dgvReservasHoy.AllowUserToDeleteRows = False
        Me.dgvReservasHoy.AllowUserToResizeRows = False
        Me.dgvReservasHoy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvReservasHoy.BackgroundColor = System.Drawing.Color.White
        Me.dgvReservasHoy.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvReservasHoy.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvReservasHoy.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        dataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        dataGridViewCellStyle1.Padding = New System.Windows.Forms.Padding(4)
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvReservasHoy.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1
        Me.dgvReservasHoy.ColumnHeadersHeight = 35
        Me.dgvReservasHoy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvReservasHoy.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colHorario, Me.colCancha, Me.colDeporte, Me.colCliente, Me.colTelefono, Me.colEstado})
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.White
        dataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(234, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(250, Byte), Integer))
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvReservasHoy.DefaultCellStyle = dataGridViewCellStyle2
        Me.dgvReservasHoy.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvReservasHoy.EnableHeadersVisualStyles = False
        Me.dgvReservasHoy.Location = New System.Drawing.Point(12, 32)
        Me.dgvReservasHoy.MultiSelect = False
        Me.dgvReservasHoy.Name = "dgvReservasHoy"
        Me.dgvReservasHoy.ReadOnly = True
        Me.dgvReservasHoy.RowHeadersVisible = False
        Me.dgvReservasHoy.RowTemplate.Height = 30
        Me.dgvReservasHoy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvReservasHoy.Size = New System.Drawing.Size(952, 524)
        Me.dgvReservasHoy.TabIndex = 0
        '
        'colHorario
        '
        Me.colHorario.DataPropertyName = "HorarioFormato"
        Me.colHorario.FillWeight = 85.0!
        Me.colHorario.HeaderText = "Horario"
        Me.colHorario.Name = "colHorario"
        Me.colHorario.ReadOnly = True
        '
        'colCancha
        '
        Me.colCancha.DataPropertyName = "NombreCancha"
        Me.colCancha.FillWeight = 110.0!
        Me.colCancha.HeaderText = "Cancha"
        Me.colCancha.Name = "colCancha"
        Me.colCancha.ReadOnly = True
        '
        'colDeporte
        '
        Me.colDeporte.DataPropertyName = "TipoDeporte"
        Me.colDeporte.FillWeight = 80.0!
        Me.colDeporte.HeaderText = "Deporte"
        Me.colDeporte.Name = "colDeporte"
        Me.colDeporte.ReadOnly = True
        '
        'colCliente
        '
        Me.colCliente.DataPropertyName = "NombreCliente"
        Me.colCliente.FillWeight = 130.0!
        Me.colCliente.HeaderText = "Cliente"
        Me.colCliente.Name = "colCliente"
        Me.colCliente.ReadOnly = True
        '
        'colTelefono
        '
        Me.colTelefono.DataPropertyName = "Telefono_Cliente"
        Me.colTelefono.FillWeight = 95.0!
        Me.colTelefono.HeaderText = "Teléfono"
        Me.colTelefono.Name = "colTelefono"
        Me.colTelefono.ReadOnly = True
        '
        'colEstado
        '
        Me.colEstado.DataPropertyName = "Estado"
        Me.colEstado.FillWeight = 85.0!
        Me.colEstado.HeaderText = "Estado"
        Me.colEstado.Name = "colEstado"
        Me.colEstado.ReadOnly = True
        '
        'pnlProfesor
        '
        Me.pnlProfesor.Controls.Add(Me.grpActividadProxima)
        Me.pnlProfesor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlProfesor.Location = New System.Drawing.Point(0, 80)
        Me.pnlProfesor.Name = "pnlProfesor"
        Me.pnlProfesor.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlProfesor.Size = New System.Drawing.Size(1008, 600)
        Me.pnlProfesor.TabIndex = 3
        '
        'grpActividadProxima
        '
        Me.grpActividadProxima.BackColor = System.Drawing.Color.White
        Me.grpActividadProxima.Controls.Add(Me.lblSinActividad)
        Me.grpActividadProxima.Controls.Add(Me.lblVigenciaActividad)
        Me.grpActividadProxima.Controls.Add(Me.lblDescripcionActividad)
        Me.grpActividadProxima.Controls.Add(Me.lblCanchaActividad)
        Me.grpActividadProxima.Controls.Add(Me.lblHorarioActividad)
        Me.grpActividadProxima.Controls.Add(Me.lblNombreActividad)
        Me.grpActividadProxima.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpActividadProxima.Font = New System.Drawing.Font("Segoe UI Semibold", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpActividadProxima.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.grpActividadProxima.Location = New System.Drawing.Point(16, 16)
        Me.grpActividadProxima.Name = "grpActividadProxima"
        Me.grpActividadProxima.Size = New System.Drawing.Size(976, 568)
        Me.grpActividadProxima.TabIndex = 0
        Me.grpActividadProxima.TabStop = False
        Me.grpActividadProxima.Text = "Tu Próxima Actividad Programada"
        '
        'lblSinActividad
        '
        Me.lblSinActividad.AutoSize = True
        Me.lblSinActividad.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSinActividad.ForeColor = System.Drawing.Color.Gray
        Me.lblSinActividad.Location = New System.Drawing.Point(36, 70)
        Me.lblSinActividad.Name = "lblSinActividad"
        Me.lblSinActividad.Size = New System.Drawing.Size(329, 21)
        Me.lblSinActividad.TabIndex = 5
        Me.lblSinActividad.Text = "No tienes actividades programadas actualmente."
        Me.lblSinActividad.Visible = False
        '
        'lblVigenciaActividad
        '
        Me.lblVigenciaActividad.AutoSize = True
        Me.lblVigenciaActividad.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVigenciaActividad.ForeColor = System.Drawing.Color.Gray
        Me.lblVigenciaActividad.Location = New System.Drawing.Point(36, 280)
        Me.lblVigenciaActividad.Name = "lblVigenciaActividad"
        Me.lblVigenciaActividad.Size = New System.Drawing.Size(161, 19)
        Me.lblVigenciaActividad.TabIndex = 4
        Me.lblVigenciaActividad.Text = "Vigencia: DD/MM/AAAA"
        '
        'lblDescripcionActividad
        '
        Me.lblDescripcionActividad.AutoSize = True
        Me.lblDescripcionActividad.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDescripcionActividad.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.lblDescripcionActividad.Location = New System.Drawing.Point(36, 215)
        Me.lblDescripcionActividad.Name = "lblDescripcionActividad"
        Me.lblDescripcionActividad.Size = New System.Drawing.Size(87, 20)
        Me.lblDescripcionActividad.TabIndex = 3
        Me.lblDescripcionActividad.Text = "Descripción"
        '
        'lblCanchaActividad
        '
        Me.lblCanchaActividad.AutoSize = True
        Me.lblCanchaActividad.Font = New System.Drawing.Font("Segoe UI Semibold", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCanchaActividad.ForeColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblCanchaActividad.Location = New System.Drawing.Point(36, 160)
        Me.lblCanchaActividad.Name = "lblCanchaActividad"
        Me.lblCanchaActividad.Size = New System.Drawing.Size(147, 25)
        Me.lblCanchaActividad.TabIndex = 2
        Me.lblCanchaActividad.Text = "Cancha: Nombre"
        '
        'lblHorarioActividad
        '
        Me.lblHorarioActividad.AutoSize = True
        Me.lblHorarioActividad.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHorarioActividad.ForeColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.lblHorarioActividad.Location = New System.Drawing.Point(36, 105)
        Me.lblHorarioActividad.Name = "lblHorarioActividad"
        Me.lblHorarioActividad.Size = New System.Drawing.Size(262, 28)
        Me.lblHorarioActividad.TabIndex = 1
        Me.lblHorarioActividad.Text = "Lunes de 10:00 a 11:00 hs"
        '
        'lblNombreActividad
        '
        Me.lblNombreActividad.AutoSize = True
        Me.lblNombreActividad.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNombreActividad.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.lblNombreActividad.Location = New System.Drawing.Point(34, 50)
        Me.lblNombreActividad.Name = "lblNombreActividad"
        Me.lblNombreActividad.Size = New System.Drawing.Size(315, 37)
        Me.lblNombreActividad.TabIndex = 0
        Me.lblNombreActividad.Text = "Nombre de la Actividad"
        '
        'frmDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1008, 680)
        Me.Controls.Add(Me.pnlProfesor)
        Me.Controls.Add(Me.pnlCanchero)
        Me.Controls.Add(Me.pnlAdmin)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "frmDashboard"
        Me.Text = "Panel de Inicio"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlAdmin.ResumeLayout(False)
        Me.tlpAdmin.ResumeLayout(False)
        Me.grpGananciasMes.ResumeLayout(False)
        Me.grpGananciasMes.PerformLayout()
        Me.pnlChartGanancias.ResumeLayout(False)
        Me.grpHoraMasReservada.ResumeLayout(False)
        Me.grpHoraMasReservada.PerformLayout()
        Me.pnlChartHoras.ResumeLayout(False)
        Me.grpCanchaMasReservada.ResumeLayout(False)
        Me.grpCanchaMasReservada.PerformLayout()
        Me.pnlChartCanchas.ResumeLayout(False)
        Me.pnlCanchero.ResumeLayout(False)
        Me.grpReservasHoy.ResumeLayout(False)
        Me.grpReservasHoy.PerformLayout()
        CType(Me.dgvReservasHoy, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlProfesor.ResumeLayout(False)
        Me.grpActividadProxima.ResumeLayout(False)
        Me.grpActividadProxima.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
End Class
