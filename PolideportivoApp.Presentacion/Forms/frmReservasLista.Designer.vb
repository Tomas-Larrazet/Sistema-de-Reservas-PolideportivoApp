<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReservasLista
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
    Friend WithEvents pnlFiltros As System.Windows.Forms.Panel
    Friend WithEvents lblDesde As System.Windows.Forms.Label
    Friend WithEvents dtpDesde As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblHasta As System.Windows.Forms.Label
    Friend WithEvents dtpHasta As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblDeporte As System.Windows.Forms.Label
    Friend WithEvents cboFiltroDeporte As System.Windows.Forms.ComboBox
    Friend WithEvents lblCancha As System.Windows.Forms.Label
    Friend WithEvents cboFiltroCancha As System.Windows.Forms.ComboBox
    Friend WithEvents lblEstado As System.Windows.Forms.Label
    Friend WithEvents cboFiltroEstado As System.Windows.Forms.ComboBox
    Friend WithEvents lblCliente As System.Windows.Forms.Label
    Friend WithEvents txtFiltroCliente As System.Windows.Forms.TextBox
    Friend WithEvents cmdBuscar As System.Windows.Forms.Button
    Friend WithEvents cmdLimpiar As System.Windows.Forms.Button
    Friend WithEvents dgvReservas As System.Windows.Forms.DataGridView
    Friend WithEvents colId As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colFecha As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colHorario As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colCancha As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colDeporte As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colCliente As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTelefono As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colMonto As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colEstado As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colUsuario As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents pnlAcciones As System.Windows.Forms.Panel
    Friend WithEvents cmdNuevo As System.Windows.Forms.Button
    Friend WithEvents cmdConfirmar As System.Windows.Forms.Button
    Friend WithEvents cmdEfectuada As System.Windows.Forms.Button
    Friend WithEvents cmdCancelarReserva As System.Windows.Forms.Button
    Friend WithEvents cmdActualizar As System.Windows.Forms.Button
    Friend WithEvents cmdCerrar As System.Windows.Forms.Button
    Friend WithEvents lblTotalRegistros As System.Windows.Forms.Label

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim dataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim dataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblDescripcionHeader = New System.Windows.Forms.Label()
        Me.lblTituloHeader = New System.Windows.Forms.Label()
        Me.pnlFiltros = New System.Windows.Forms.Panel()
        Me.cmdLimpiar = New System.Windows.Forms.Button()
        Me.cmdBuscar = New System.Windows.Forms.Button()
        Me.txtFiltroCliente = New System.Windows.Forms.TextBox()
        Me.lblCliente = New System.Windows.Forms.Label()
        Me.cboFiltroEstado = New System.Windows.Forms.ComboBox()
        Me.lblEstado = New System.Windows.Forms.Label()
        Me.cboFiltroCancha = New System.Windows.Forms.ComboBox()
        Me.lblCancha = New System.Windows.Forms.Label()
        Me.cboFiltroDeporte = New System.Windows.Forms.ComboBox()
        Me.lblDeporte = New System.Windows.Forms.Label()
        Me.dtpHasta = New System.Windows.Forms.DateTimePicker()
        Me.lblHasta = New System.Windows.Forms.Label()
        Me.dtpDesde = New System.Windows.Forms.DateTimePicker()
        Me.lblDesde = New System.Windows.Forms.Label()
        Me.dgvReservas = New System.Windows.Forms.DataGridView()
        Me.colId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFecha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colHorario = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCancha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDeporte = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCliente = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTelefono = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMonto = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colEstado = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colUsuario = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pnlAcciones = New System.Windows.Forms.Panel()
        Me.cmdCancelarReserva = New System.Windows.Forms.Button()
        Me.cmdEfectuada = New System.Windows.Forms.Button()
        Me.cmdConfirmar = New System.Windows.Forms.Button()
        Me.cmdNuevo = New System.Windows.Forms.Button()
        Me.lblTotalRegistros = New System.Windows.Forms.Label()
        Me.cmdCerrar = New System.Windows.Forms.Button()
        Me.cmdActualizar = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.pnlFiltros.SuspendLayout()
        CType(Me.dgvReservas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAcciones.SuspendLayout()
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
        Me.pnlHeader.Size = New System.Drawing.Size(1020, 60)
        Me.pnlHeader.TabIndex = 0
        '
        'lblDescripcionHeader
        '
        Me.lblDescripcionHeader.AutoSize = True
        Me.lblDescripcionHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDescripcionHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblDescripcionHeader.Location = New System.Drawing.Point(18, 35)
        Me.lblDescripcionHeader.Name = "lblDescripcionHeader"
        Me.lblDescripcionHeader.Size = New System.Drawing.Size(360, 15)
        Me.lblDescripcionHeader.TabIndex = 1
        Me.lblDescripcionHeader.Text = "Consulta, registro y seguimiento de reservas de canchas deportivas"
        '
        'lblTituloHeader
        '
        Me.lblTituloHeader.AutoSize = True
        Me.lblTituloHeader.Font = New System.Drawing.Font("Segoe UI Semibold", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloHeader.ForeColor = System.Drawing.Color.White
        Me.lblTituloHeader.Location = New System.Drawing.Point(16, 9)
        Me.lblTituloHeader.Name = "lblTituloHeader"
        Me.lblTituloHeader.Size = New System.Drawing.Size(183, 25)
        Me.lblTituloHeader.TabIndex = 0
        Me.lblTituloHeader.Text = "Gestión de Reservas"
        '
        'pnlFiltros
        '
        Me.pnlFiltros.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pnlFiltros.Controls.Add(Me.cmdLimpiar)
        Me.pnlFiltros.Controls.Add(Me.cmdBuscar)
        Me.pnlFiltros.Controls.Add(Me.txtFiltroCliente)
        Me.pnlFiltros.Controls.Add(Me.lblCliente)
        Me.pnlFiltros.Controls.Add(Me.cboFiltroEstado)
        Me.pnlFiltros.Controls.Add(Me.lblEstado)
        Me.pnlFiltros.Controls.Add(Me.cboFiltroCancha)
        Me.pnlFiltros.Controls.Add(Me.lblCancha)
        Me.pnlFiltros.Controls.Add(Me.cboFiltroDeporte)
        Me.pnlFiltros.Controls.Add(Me.lblDeporte)
        Me.pnlFiltros.Controls.Add(Me.dtpHasta)
        Me.pnlFiltros.Controls.Add(Me.lblHasta)
        Me.pnlFiltros.Controls.Add(Me.dtpDesde)
        Me.pnlFiltros.Controls.Add(Me.lblDesde)
        Me.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlFiltros.Location = New System.Drawing.Point(0, 60)
        Me.pnlFiltros.Name = "pnlFiltros"
        Me.pnlFiltros.Size = New System.Drawing.Size(1020, 68)
        Me.pnlFiltros.TabIndex = 1
        '
        'cboFiltroDeporte
        '
        Me.cboFiltroDeporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFiltroDeporte.FormattingEnabled = True
        Me.cboFiltroDeporte.Location = New System.Drawing.Point(308, 35)
        Me.cboFiltroDeporte.Name = "cboFiltroDeporte"
        Me.cboFiltroDeporte.Size = New System.Drawing.Size(130, 23)
        Me.cboFiltroDeporte.TabIndex = 4
        '
        'lblDeporte
        '
        Me.lblDeporte.AutoSize = True
        Me.lblDeporte.Location = New System.Drawing.Point(305, 17)
        Me.lblDeporte.Name = "lblDeporte"
        Me.lblDeporte.Size = New System.Drawing.Size(52, 15)
        Me.lblDeporte.TabIndex = 3
        Me.lblDeporte.Text = "Deporte:"
        '
        'cboFiltroCancha
        '
        Me.cboFiltroCancha.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFiltroCancha.FormattingEnabled = True
        Me.cboFiltroCancha.Location = New System.Drawing.Point(448, 35)
        Me.cboFiltroCancha.Name = "cboFiltroCancha"
        Me.cboFiltroCancha.Size = New System.Drawing.Size(155, 23)
        Me.cboFiltroCancha.TabIndex = 6
        '
        'lblCancha
        '
        Me.lblCancha.AutoSize = True
        Me.lblCancha.Location = New System.Drawing.Point(445, 17)
        Me.lblCancha.Name = "lblCancha"
        Me.lblCancha.Size = New System.Drawing.Size(50, 15)
        Me.lblCancha.TabIndex = 5
        Me.lblCancha.Text = "Cancha:"
        '
        'cboFiltroEstado
        '
        Me.cboFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFiltroEstado.FormattingEnabled = True
        Me.cboFiltroEstado.Items.AddRange(New Object() {"Todos", "Pendiente", "Confirmada", "Efectuada", "Cancelada"})
        Me.cboFiltroEstado.Location = New System.Drawing.Point(613, 35)
        Me.cboFiltroEstado.Name = "cboFiltroEstado"
        Me.cboFiltroEstado.Size = New System.Drawing.Size(115, 23)
        Me.cboFiltroEstado.TabIndex = 8
        '
        'lblEstado
        '
        Me.lblEstado.AutoSize = True
        Me.lblEstado.Location = New System.Drawing.Point(610, 17)
        Me.lblEstado.Name = "lblEstado"
        Me.lblEstado.Size = New System.Drawing.Size(45, 15)
        Me.lblEstado.TabIndex = 7
        Me.lblEstado.Text = "Estado:"
        '
        'txtFiltroCliente
        '
        Me.txtFiltroCliente.Location = New System.Drawing.Point(738, 35)
        Me.txtFiltroCliente.Name = "txtFiltroCliente"
        Me.txtFiltroCliente.Size = New System.Drawing.Size(120, 23)
        Me.txtFiltroCliente.TabIndex = 10
        '
        'lblCliente
        '
        Me.lblCliente.AutoSize = True
        Me.lblCliente.Location = New System.Drawing.Point(735, 17)
        Me.lblCliente.Name = "lblCliente"
        Me.lblCliente.Size = New System.Drawing.Size(47, 15)
        Me.lblCliente.TabIndex = 9
        Me.lblCliente.Text = "Cliente:"
        '
        'cmdBuscar
        '
        Me.cmdBuscar.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.cmdBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdBuscar.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.cmdBuscar.ForeColor = System.Drawing.Color.White
        Me.cmdBuscar.Location = New System.Drawing.Point(868, 33)
        Me.cmdBuscar.Name = "cmdBuscar"
        Me.cmdBuscar.Size = New System.Drawing.Size(70, 26)
        Me.cmdBuscar.TabIndex = 11
        Me.cmdBuscar.Text = "Filtrar"
        Me.cmdBuscar.UseVisualStyleBackColor = False
        '
        'cmdLimpiar
        '
        Me.cmdLimpiar.BackColor = System.Drawing.Color.FromArgb(CType(CType(149, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.cmdLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdLimpiar.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.cmdLimpiar.ForeColor = System.Drawing.Color.White
        Me.cmdLimpiar.Location = New System.Drawing.Point(944, 33)
        Me.cmdLimpiar.Name = "cmdLimpiar"
        Me.cmdLimpiar.Size = New System.Drawing.Size(70, 26)
        Me.cmdLimpiar.TabIndex = 12
        Me.cmdLimpiar.Text = "Limpiar"
        Me.cmdLimpiar.UseVisualStyleBackColor = False
        '
        'dtpHasta
        '
        Me.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpHasta.Location = New System.Drawing.Point(165, 35)
        Me.dtpHasta.Name = "dtpHasta"
        Me.dtpHasta.Size = New System.Drawing.Size(130, 23)
        Me.dtpHasta.TabIndex = 3
        '
        'lblHasta
        '
        Me.lblHasta.AutoSize = True
        Me.lblHasta.Location = New System.Drawing.Point(162, 17)
        Me.lblHasta.Name = "lblHasta"
        Me.lblHasta.Size = New System.Drawing.Size(74, 15)
        Me.lblHasta.TabIndex = 2
        Me.lblHasta.Text = "Fecha Hasta:"
        '
        'dtpDesde
        '
        Me.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpDesde.Location = New System.Drawing.Point(19, 35)
        Me.dtpDesde.Name = "dtpDesde"
        Me.dtpDesde.Size = New System.Drawing.Size(130, 23)
        Me.dtpDesde.TabIndex = 1
        '
        'lblDesde
        '
        Me.lblDesde.AutoSize = True
        Me.lblDesde.Location = New System.Drawing.Point(16, 17)
        Me.lblDesde.Name = "lblDesde"
        Me.lblDesde.Size = New System.Drawing.Size(76, 15)
        Me.lblDesde.TabIndex = 0
        Me.lblDesde.Text = "Fecha Desde:"
        '
        'dgvReservas
        '
        Me.dgvReservas.AllowUserToAddRows = False
        Me.dgvReservas.AllowUserToDeleteRows = False
        Me.dgvReservas.AllowUserToResizeRows = False
        Me.dgvReservas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvReservas.BackgroundColor = System.Drawing.Color.White
        Me.dgvReservas.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvReservas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvReservas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        dataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvReservas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1
        Me.dgvReservas.ColumnHeadersHeight = 32
        Me.dgvReservas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvReservas.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colId, Me.colFecha, Me.colHorario, Me.colCancha, Me.colDeporte, Me.colCliente, Me.colTelefono, Me.colMonto, Me.colEstado, Me.colUsuario})
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        dataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(248, Byte), Integer))
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvReservas.DefaultCellStyle = dataGridViewCellStyle2
        Me.dgvReservas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvReservas.EnableHeadersVisualStyles = False
        Me.dgvReservas.Location = New System.Drawing.Point(0, 128)
        Me.dgvReservas.MultiSelect = False
        Me.dgvReservas.Name = "dgvReservas"
        Me.dgvReservas.ReadOnly = True
        Me.dgvReservas.RowHeadersVisible = False
        Me.dgvReservas.RowTemplate.Height = 28
        Me.dgvReservas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvReservas.Size = New System.Drawing.Size(1020, 392)
        Me.dgvReservas.TabIndex = 2
        '
        'colId
        '
        Me.colId.DataPropertyName = "Id_reserva"
        Me.colId.FillWeight = 30.0!
        Me.colId.HeaderText = "ID"
        Me.colId.Name = "colId"
        Me.colId.ReadOnly = True
        '
        'colFecha
        '
        Me.colFecha.DataPropertyName = "Fecha_Reserva"
        Me.colFecha.FillWeight = 60.0!
        Me.colFecha.HeaderText = "Fecha"
        Me.colFecha.Name = "colFecha"
        Me.colFecha.ReadOnly = True
        '
        'colHorario
        '
        Me.colHorario.DataPropertyName = "HorarioFormateado"
        Me.colHorario.FillWeight = 60.0!
        Me.colHorario.HeaderText = "Horario"
        Me.colHorario.Name = "colHorario"
        Me.colHorario.ReadOnly = True
        '
        'colCancha
        '
        Me.colCancha.DataPropertyName = "NombreCancha"
        Me.colCancha.FillWeight = 90.0!
        Me.colCancha.HeaderText = "Cancha"
        Me.colCancha.Name = "colCancha"
        Me.colCancha.ReadOnly = True
        '
        'colDeporte
        '
        Me.colDeporte.DataPropertyName = "TipoDeporte"
        Me.colDeporte.FillWeight = 65.0!
        Me.colDeporte.HeaderText = "Deporte"
        Me.colDeporte.Name = "colDeporte"
        Me.colDeporte.ReadOnly = True
        '
        'colCliente
        '
        Me.colCliente.DataPropertyName = "Nombre_Cliente"
        Me.colCliente.FillWeight = 100.0!
        Me.colCliente.HeaderText = "Cliente"
        Me.colCliente.Name = "colCliente"
        Me.colCliente.ReadOnly = True
        '
        'colTelefono
        '
        Me.colTelefono.DataPropertyName = "Telefono_Cliente"
        Me.colTelefono.FillWeight = 70.0!
        Me.colTelefono.HeaderText = "Teléfono"
        Me.colTelefono.Name = "colTelefono"
        Me.colTelefono.ReadOnly = True
        '
        'colMonto
        '
        Me.colMonto.DataPropertyName = "Monto_Total"
        Me.colMonto.FillWeight = 50.0!
        Me.colMonto.HeaderText = "Monto"
        Me.colMonto.Name = "colMonto"
        Me.colMonto.ReadOnly = True
        '
        'colEstado
        '
        Me.colEstado.DataPropertyName = "Estado"
        Me.colEstado.FillWeight = 60.0!
        Me.colEstado.HeaderText = "Estado"
        Me.colEstado.Name = "colEstado"
        Me.colEstado.ReadOnly = True
        '
        'colUsuario
        '
        Me.colUsuario.DataPropertyName = "UsuarioRegistro"
        Me.colUsuario.FillWeight = 80.0!
        Me.colUsuario.HeaderText = "Registrado Por"
        Me.colUsuario.Name = "colUsuario"
        Me.colUsuario.ReadOnly = True
        '
        'pnlAcciones
        '
        Me.pnlAcciones.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlAcciones.Controls.Add(Me.cmdCancelarReserva)
        Me.pnlAcciones.Controls.Add(Me.cmdEfectuada)
        Me.pnlAcciones.Controls.Add(Me.cmdConfirmar)
        Me.pnlAcciones.Controls.Add(Me.cmdNuevo)
        Me.pnlAcciones.Controls.Add(Me.lblTotalRegistros)
        Me.pnlAcciones.Controls.Add(Me.cmdCerrar)
        Me.pnlAcciones.Controls.Add(Me.cmdActualizar)
        Me.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlAcciones.Location = New System.Drawing.Point(0, 520)
        Me.pnlAcciones.Name = "pnlAcciones"
        Me.pnlAcciones.Size = New System.Drawing.Size(1020, 55)
        Me.pnlAcciones.TabIndex = 3
        '
        'cmdCancelarReserva
        '
        Me.cmdCancelarReserva.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cmdCancelarReserva.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdCancelarReserva.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdCancelarReserva.ForeColor = System.Drawing.Color.White
        Me.cmdCancelarReserva.Location = New System.Drawing.Point(494, 10)
        Me.cmdCancelarReserva.Name = "cmdCancelarReserva"
        Me.cmdCancelarReserva.Size = New System.Drawing.Size(120, 34)
        Me.cmdCancelarReserva.TabIndex = 3
        Me.cmdCancelarReserva.Text = "Cancelar Reserva"
        Me.cmdCancelarReserva.UseVisualStyleBackColor = False
        '
        'cmdEfectuada
        '
        Me.cmdEfectuada.BackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.cmdEfectuada.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdEfectuada.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdEfectuada.ForeColor = System.Drawing.Color.White
        Me.cmdEfectuada.Location = New System.Drawing.Point(368, 10)
        Me.cmdEfectuada.Name = "cmdEfectuada"
        Me.cmdEfectuada.Size = New System.Drawing.Size(120, 34)
        Me.cmdEfectuada.TabIndex = 2
        Me.cmdEfectuada.Text = "Marcar Efectuada"
        Me.cmdEfectuada.UseVisualStyleBackColor = False
        '
        'cmdConfirmar
        '
        Me.cmdConfirmar.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.cmdConfirmar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdConfirmar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdConfirmar.ForeColor = System.Drawing.Color.White
        Me.cmdConfirmar.Location = New System.Drawing.Point(262, 10)
        Me.cmdConfirmar.Name = "cmdConfirmar"
        Me.cmdConfirmar.Size = New System.Drawing.Size(100, 34)
        Me.cmdConfirmar.TabIndex = 1
        Me.cmdConfirmar.Text = "Confirmar"
        Me.cmdConfirmar.UseVisualStyleBackColor = False
        '
        'cmdNuevo
        '
        Me.cmdNuevo.BackColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.cmdNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdNuevo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdNuevo.ForeColor = System.Drawing.Color.White
        Me.cmdNuevo.Location = New System.Drawing.Point(135, 10)
        Me.cmdNuevo.Name = "cmdNuevo"
        Me.cmdNuevo.Size = New System.Drawing.Size(121, 34)
        Me.cmdNuevo.TabIndex = 0
        Me.cmdNuevo.Text = "+ Nueva Reserva"
        Me.cmdNuevo.UseVisualStyleBackColor = False
        '
        'lblTotalRegistros
        '
        Me.lblTotalRegistros.AutoSize = True
        Me.lblTotalRegistros.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Italic)
        Me.lblTotalRegistros.ForeColor = System.Drawing.Color.Gray
        Me.lblTotalRegistros.Location = New System.Drawing.Point(16, 20)
        Me.lblTotalRegistros.Name = "lblTotalRegistros"
        Me.lblTotalRegistros.Size = New System.Drawing.Size(110, 15)
        Me.lblTotalRegistros.TabIndex = 6
        Me.lblTotalRegistros.Text = "Total de reservas: 0"
        '
        'cmdCerrar
        '
        Me.cmdCerrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdCerrar.BackColor = System.Drawing.Color.FromArgb(CType(CType(149, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.cmdCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdCerrar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmdCerrar.ForeColor = System.Drawing.Color.White
        Me.cmdCerrar.Location = New System.Drawing.Point(917, 10)
        Me.cmdCerrar.Name = "cmdCerrar"
        Me.cmdCerrar.Size = New System.Drawing.Size(88, 34)
        Me.cmdCerrar.TabIndex = 5
        Me.cmdCerrar.Text = "Cerrar"
        Me.cmdCerrar.UseVisualStyleBackColor = False
        '
        'cmdActualizar
        '
        Me.cmdActualizar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdActualizar.BackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.cmdActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdActualizar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmdActualizar.ForeColor = System.Drawing.Color.White
        Me.cmdActualizar.Location = New System.Drawing.Point(823, 10)
        Me.cmdActualizar.Name = "cmdActualizar"
        Me.cmdActualizar.Size = New System.Drawing.Size(88, 34)
        Me.cmdActualizar.TabIndex = 4
        Me.cmdActualizar.Text = "Actualizar"
        Me.cmdActualizar.UseVisualStyleBackColor = False
        '
        'frmReservasLista
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1020, 575)
        Me.Controls.Add(Me.dgvReservas)
        Me.Controls.Add(Me.pnlAcciones)
        Me.Controls.Add(Me.pnlFiltros)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "frmReservasLista"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Gestión de Reservas"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlFiltros.ResumeLayout(False)
        Me.pnlFiltros.PerformLayout()
        CType(Me.dgvReservas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAcciones.ResumeLayout(False)
        Me.pnlAcciones.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
End Class
