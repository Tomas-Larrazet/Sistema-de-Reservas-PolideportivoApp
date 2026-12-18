<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCanchasLista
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
    Friend WithEvents lblBuscar As System.Windows.Forms.Label
    Friend WithEvents txtBuscar As System.Windows.Forms.TextBox
    Friend WithEvents lblDeporte As System.Windows.Forms.Label
    Friend WithEvents cboFiltroDeporte As System.Windows.Forms.ComboBox
    Friend WithEvents lblEstado As System.Windows.Forms.Label
    Friend WithEvents cboFiltroEstado As System.Windows.Forms.ComboBox
    Friend WithEvents cmdBuscar As System.Windows.Forms.Button
    Friend WithEvents cmdLimpiar As System.Windows.Forms.Button
    Friend WithEvents dgvCanchas As System.Windows.Forms.DataGridView
    Friend WithEvents colId As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colNombre As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colDeporte As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colPrecio As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colUbicacion As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colEstado As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colFechaAlta As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents pnlAcciones As System.Windows.Forms.Panel
    Friend WithEvents cmdNuevo As System.Windows.Forms.Button
    Friend WithEvents cmdModificar As System.Windows.Forms.Button
    Friend WithEvents cmdBaja As System.Windows.Forms.Button
    Friend WithEvents cmdHorarios As System.Windows.Forms.Button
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
        Me.cboFiltroEstado = New System.Windows.Forms.ComboBox()
        Me.lblEstado = New System.Windows.Forms.Label()
        Me.cboFiltroDeporte = New System.Windows.Forms.ComboBox()
        Me.lblDeporte = New System.Windows.Forms.Label()
        Me.txtBuscar = New System.Windows.Forms.TextBox()
        Me.lblBuscar = New System.Windows.Forms.Label()
        Me.dgvCanchas = New System.Windows.Forms.DataGridView()
        Me.colId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNombre = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDeporte = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colPrecio = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colUbicacion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colEstado = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFechaAlta = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pnlAcciones = New System.Windows.Forms.Panel()
        Me.cmdHorarios = New System.Windows.Forms.Button()
        Me.lblTotalRegistros = New System.Windows.Forms.Label()
        Me.cmdCerrar = New System.Windows.Forms.Button()
        Me.cmdActualizar = New System.Windows.Forms.Button()
        Me.cmdBaja = New System.Windows.Forms.Button()
        Me.cmdModificar = New System.Windows.Forms.Button()
        Me.cmdNuevo = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.pnlFiltros.SuspendLayout()
        CType(Me.dgvCanchas, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.pnlHeader.Size = New System.Drawing.Size(950, 60)
        Me.pnlHeader.TabIndex = 0
        '
        'lblDescripcionHeader
        '
        Me.lblDescripcionHeader.AutoSize = True
        Me.lblDescripcionHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDescripcionHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblDescripcionHeader.Location = New System.Drawing.Point(18, 35)
        Me.lblDescripcionHeader.Name = "lblDescripcionHeader"
        Me.lblDescripcionHeader.Size = New System.Drawing.Size(370, 15)
        Me.lblDescripcionHeader.TabIndex = 1
        Me.lblDescripcionHeader.Text = "Administración de canchas deportivas, tarifas y esquemas de horarios"
        '
        'lblTituloHeader
        '
        Me.lblTituloHeader.AutoSize = True
        Me.lblTituloHeader.Font = New System.Drawing.Font("Segoe UI Semibold", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloHeader.ForeColor = System.Drawing.Color.White
        Me.lblTituloHeader.Location = New System.Drawing.Point(16, 9)
        Me.lblTituloHeader.Name = "lblTituloHeader"
        Me.lblTituloHeader.Size = New System.Drawing.Size(182, 25)
        Me.lblTituloHeader.TabIndex = 0
        Me.lblTituloHeader.Text = "Gestión de Canchas"
        '
        'pnlFiltros
        '
        Me.pnlFiltros.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pnlFiltros.Controls.Add(Me.cmdLimpiar)
        Me.pnlFiltros.Controls.Add(Me.cmdBuscar)
        Me.pnlFiltros.Controls.Add(Me.cboFiltroEstado)
        Me.pnlFiltros.Controls.Add(Me.lblEstado)
        Me.pnlFiltros.Controls.Add(Me.cboFiltroDeporte)
        Me.pnlFiltros.Controls.Add(Me.lblDeporte)
        Me.pnlFiltros.Controls.Add(Me.txtBuscar)
        Me.pnlFiltros.Controls.Add(Me.lblBuscar)
        Me.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlFiltros.Location = New System.Drawing.Point(0, 60)
        Me.pnlFiltros.Name = "pnlFiltros"
        Me.pnlFiltros.Size = New System.Drawing.Size(950, 52)
        Me.pnlFiltros.TabIndex = 1
        '
        'cmdLimpiar
        '
        Me.cmdLimpiar.BackColor = System.Drawing.Color.FromArgb(CType(CType(149, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.cmdLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdLimpiar.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.cmdLimpiar.ForeColor = System.Drawing.Color.White
        Me.cmdLimpiar.Location = New System.Drawing.Point(836, 12)
        Me.cmdLimpiar.Name = "cmdLimpiar"
        Me.cmdLimpiar.Size = New System.Drawing.Size(80, 27)
        Me.cmdLimpiar.TabIndex = 7
        Me.cmdLimpiar.Text = "Limpiar"
        Me.cmdLimpiar.UseVisualStyleBackColor = False
        '
        'cmdBuscar
        '
        Me.cmdBuscar.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.cmdBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdBuscar.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.cmdBuscar.ForeColor = System.Drawing.Color.White
        Me.cmdBuscar.Location = New System.Drawing.Point(747, 12)
        Me.cmdBuscar.Name = "cmdBuscar"
        Me.cmdBuscar.Size = New System.Drawing.Size(83, 27)
        Me.cmdBuscar.TabIndex = 6
        Me.cmdBuscar.Text = "Buscar"
        Me.cmdBuscar.UseVisualStyleBackColor = False
        '
        'cboFiltroEstado
        '
        Me.cboFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFiltroEstado.FormattingEnabled = True
        Me.cboFiltroEstado.Items.AddRange(New Object() {"Todas", "Activa", "Inactiva"})
        Me.cboFiltroEstado.Location = New System.Drawing.Point(595, 14)
        Me.cboFiltroEstado.Name = "cboFiltroEstado"
        Me.cboFiltroEstado.Size = New System.Drawing.Size(130, 23)
        Me.cboFiltroEstado.TabIndex = 5
        '
        'lblEstado
        '
        Me.lblEstado.AutoSize = True
        Me.lblEstado.Location = New System.Drawing.Point(544, 18)
        Me.lblEstado.Name = "lblEstado"
        Me.lblEstado.Size = New System.Drawing.Size(45, 15)
        Me.lblEstado.TabIndex = 4
        Me.lblEstado.Text = "Estado:"
        '
        'cboFiltroDeporte
        '
        Me.cboFiltroDeporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFiltroDeporte.FormattingEnabled = True
        Me.cboFiltroDeporte.Location = New System.Drawing.Point(375, 14)
        Me.cboFiltroDeporte.Name = "cboFiltroDeporte"
        Me.cboFiltroDeporte.Size = New System.Drawing.Size(155, 23)
        Me.cboFiltroDeporte.TabIndex = 3
        '
        'lblDeporte
        '
        Me.lblDeporte.AutoSize = True
        Me.lblDeporte.Location = New System.Drawing.Point(317, 18)
        Me.lblDeporte.Name = "lblDeporte"
        Me.lblDeporte.Size = New System.Drawing.Size(52, 15)
        Me.lblDeporte.TabIndex = 2
        Me.lblDeporte.Text = "Deporte:"
        '
        'txtBuscar
        '
        Me.txtBuscar.Location = New System.Drawing.Point(68, 14)
        Me.txtBuscar.Name = "txtBuscar"
        Me.txtBuscar.Size = New System.Drawing.Size(235, 23)
        Me.txtBuscar.TabIndex = 1
        '
        'lblBuscar
        '
        Me.lblBuscar.AutoSize = True
        Me.lblBuscar.Location = New System.Drawing.Point(16, 18)
        Me.lblBuscar.Name = "lblBuscar"
        Me.lblBuscar.Size = New System.Drawing.Size(46, 15)
        Me.lblBuscar.TabIndex = 0
        Me.lblBuscar.Text = "Buscar:"
        '
        'dgvCanchas
        '
        Me.dgvCanchas.AllowUserToAddRows = False
        Me.dgvCanchas.AllowUserToDeleteRows = False
        Me.dgvCanchas.AllowUserToResizeRows = False
        Me.dgvCanchas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvCanchas.BackgroundColor = System.Drawing.Color.White
        Me.dgvCanchas.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvCanchas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvCanchas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        dataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvCanchas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1
        Me.dgvCanchas.ColumnHeadersHeight = 32
        Me.dgvCanchas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvCanchas.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colId, Me.colNombre, Me.colDeporte, Me.colPrecio, Me.colUbicacion, Me.colEstado, Me.colFechaAlta})
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        dataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(248, Byte), Integer))
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvCanchas.DefaultCellStyle = dataGridViewCellStyle2
        Me.dgvCanchas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvCanchas.EnableHeadersVisualStyles = False
        Me.dgvCanchas.Location = New System.Drawing.Point(0, 112)
        Me.dgvCanchas.MultiSelect = False
        Me.dgvCanchas.Name = "dgvCanchas"
        Me.dgvCanchas.ReadOnly = True
        Me.dgvCanchas.RowHeadersVisible = False
        Me.dgvCanchas.RowTemplate.Height = 28
        Me.dgvCanchas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvCanchas.Size = New System.Drawing.Size(950, 396)
        Me.dgvCanchas.TabIndex = 2
        '
        'colId
        '
        Me.colId.DataPropertyName = "Id_cancha"
        Me.colId.FillWeight = 30.0!
        Me.colId.HeaderText = "ID"
        Me.colId.Name = "colId"
        Me.colId.ReadOnly = True
        '
        'colNombre
        '
        Me.colNombre.DataPropertyName = "Nombre"
        Me.colNombre.FillWeight = 110.0!
        Me.colNombre.HeaderText = "Nombre Cancha"
        Me.colNombre.Name = "colNombre"
        Me.colNombre.ReadOnly = True
        '
        'colDeporte
        '
        Me.colDeporte.DataPropertyName = "NombreDeporte"
        Me.colDeporte.FillWeight = 90.0!
        Me.colDeporte.HeaderText = "Deporte"
        Me.colDeporte.Name = "colDeporte"
        Me.colDeporte.ReadOnly = True
        '
        'colPrecio
        '
        Me.colPrecio.DataPropertyName = "Precio_Hora"
        Me.colPrecio.FillWeight = 60.0!
        Me.colPrecio.HeaderText = "Precio / Hora"
        Me.colPrecio.Name = "colPrecio"
        Me.colPrecio.ReadOnly = True
        '
        'colUbicacion
        '
        Me.colUbicacion.DataPropertyName = "Ubicacion"
        Me.colUbicacion.FillWeight = 100.0!
        Me.colUbicacion.HeaderText = "Ubicación"
        Me.colUbicacion.Name = "colUbicacion"
        Me.colUbicacion.ReadOnly = True
        '
        'colEstado
        '
        Me.colEstado.DataPropertyName = "Estado"
        Me.colEstado.FillWeight = 60.0!
        Me.colEstado.HeaderText = "Estado"
        Me.colEstado.Name = "colEstado"
        Me.colEstado.ReadOnly = True
        '
        'colFechaAlta
        '
        Me.colFechaAlta.DataPropertyName = "Fecha_Alta"
        Me.colFechaAlta.FillWeight = 70.0!
        Me.colFechaAlta.HeaderText = "Fecha Alta"
        Me.colFechaAlta.Name = "colFechaAlta"
        Me.colFechaAlta.ReadOnly = True
        '
        'pnlAcciones
        '
        Me.pnlAcciones.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlAcciones.Controls.Add(Me.cmdHorarios)
        Me.pnlAcciones.Controls.Add(Me.lblTotalRegistros)
        Me.pnlAcciones.Controls.Add(Me.cmdCerrar)
        Me.pnlAcciones.Controls.Add(Me.cmdActualizar)
        Me.pnlAcciones.Controls.Add(Me.cmdBaja)
        Me.pnlAcciones.Controls.Add(Me.cmdModificar)
        Me.pnlAcciones.Controls.Add(Me.cmdNuevo)
        Me.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlAcciones.Location = New System.Drawing.Point(0, 508)
        Me.pnlAcciones.Name = "pnlAcciones"
        Me.pnlAcciones.Size = New System.Drawing.Size(950, 55)
        Me.pnlAcciones.TabIndex = 3
        '
        'cmdHorarios
        '
        Me.cmdHorarios.BackColor = System.Drawing.Color.FromArgb(CType(CType(142, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(173, Byte), Integer))
        Me.cmdHorarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdHorarios.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdHorarios.ForeColor = System.Drawing.Color.White
        Me.cmdHorarios.Location = New System.Drawing.Point(322, 10)
        Me.cmdHorarios.Name = "cmdHorarios"
        Me.cmdHorarios.Size = New System.Drawing.Size(120, 34)
        Me.cmdHorarios.TabIndex = 3
        Me.cmdHorarios.Text = "Config. Horarios"
        Me.cmdHorarios.UseVisualStyleBackColor = False
        '
        'lblTotalRegistros
        '
        Me.lblTotalRegistros.AutoSize = True
        Me.lblTotalRegistros.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Italic)
        Me.lblTotalRegistros.ForeColor = System.Drawing.Color.Gray
        Me.lblTotalRegistros.Location = New System.Drawing.Point(16, 20)
        Me.lblTotalRegistros.Name = "lblTotalRegistros"
        Me.lblTotalRegistros.Size = New System.Drawing.Size(107, 15)
        Me.lblTotalRegistros.TabIndex = 6
        Me.lblTotalRegistros.Text = "Total de canchas: 0"
        '
        'cmdCerrar
        '
        Me.cmdCerrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdCerrar.BackColor = System.Drawing.Color.FromArgb(CType(CType(149, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.cmdCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdCerrar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmdCerrar.ForeColor = System.Drawing.Color.White
        Me.cmdCerrar.Location = New System.Drawing.Point(847, 10)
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
        Me.cmdActualizar.Location = New System.Drawing.Point(753, 10)
        Me.cmdActualizar.Name = "cmdActualizar"
        Me.cmdActualizar.Size = New System.Drawing.Size(88, 34)
        Me.cmdActualizar.TabIndex = 4
        Me.cmdActualizar.Text = "Actualizar"
        Me.cmdActualizar.UseVisualStyleBackColor = False
        '
        'cmdBaja
        '
        Me.cmdBaja.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cmdBaja.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdBaja.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdBaja.ForeColor = System.Drawing.Color.White
        Me.cmdBaja.Location = New System.Drawing.Point(448, 10)
        Me.cmdBaja.Name = "cmdBaja"
        Me.cmdBaja.Size = New System.Drawing.Size(95, 34)
        Me.cmdBaja.TabIndex = 2
        Me.cmdBaja.Text = "Dar de Baja"
        Me.cmdBaja.UseVisualStyleBackColor = False
        '
        'cmdModificar
        '
        Me.cmdModificar.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.cmdModificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdModificar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdModificar.ForeColor = System.Drawing.Color.White
        Me.cmdModificar.Location = New System.Drawing.Point(228, 10)
        Me.cmdModificar.Name = "cmdModificar"
        Me.cmdModificar.Size = New System.Drawing.Size(88, 34)
        Me.cmdModificar.TabIndex = 1
        Me.cmdModificar.Text = "Modificar"
        Me.cmdModificar.UseVisualStyleBackColor = False
        '
        'cmdNuevo
        '
        Me.cmdNuevo.BackColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.cmdNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdNuevo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdNuevo.ForeColor = System.Drawing.Color.White
        Me.cmdNuevo.Location = New System.Drawing.Point(134, 10)
        Me.cmdNuevo.Name = "cmdNuevo"
        Me.cmdNuevo.Size = New System.Drawing.Size(88, 34)
        Me.cmdNuevo.TabIndex = 0
        Me.cmdNuevo.Text = "+ Nueva"
        Me.cmdNuevo.UseVisualStyleBackColor = False
        '
        'frmCanchasLista
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(950, 563)
        Me.Controls.Add(Me.dgvCanchas)
        Me.Controls.Add(Me.pnlAcciones)
        Me.Controls.Add(Me.pnlFiltros)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "frmCanchasLista"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Gestión de Canchas"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlFiltros.ResumeLayout(False)
        Me.pnlFiltros.PerformLayout()
        CType(Me.dgvCanchas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAcciones.ResumeLayout(False)
        Me.pnlAcciones.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
End Class
