<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDisponibilidad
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
    Friend WithEvents lblSubtitulo As System.Windows.Forms.Label
    Friend WithEvents grpNuevoSlot As System.Windows.Forms.GroupBox
    Friend WithEvents lblDia As System.Windows.Forms.Label
    Friend WithEvents cboDia As System.Windows.Forms.ComboBox
    Friend WithEvents lblHoraInicio As System.Windows.Forms.Label
    Friend WithEvents dtpHoraInicio As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblHoraFin As System.Windows.Forms.Label
    Friend WithEvents dtpHoraFin As System.Windows.Forms.DateTimePicker
    Friend WithEvents cmdAgregar As System.Windows.Forms.Button
    Friend WithEvents dgvDisponibilidad As System.Windows.Forms.DataGridView
    Friend WithEvents colId As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colDia As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colHoraInicio As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colHoraFin As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colDisponible As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents pnlAcciones As System.Windows.Forms.Panel
    Friend WithEvents cmdEliminar As System.Windows.Forms.Button
    Friend WithEvents cmdCerrar As System.Windows.Forms.Button
    Friend WithEvents lblTotalSlots As System.Windows.Forms.Label

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim dataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim dataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblSubtitulo = New System.Windows.Forms.Label()
        Me.lblTituloHeader = New System.Windows.Forms.Label()
        Me.grpNuevoSlot = New System.Windows.Forms.GroupBox()
        Me.cmdAgregar = New System.Windows.Forms.Button()
        Me.dtpHoraFin = New System.Windows.Forms.DateTimePicker()
        Me.lblHoraFin = New System.Windows.Forms.Label()
        Me.dtpHoraInicio = New System.Windows.Forms.DateTimePicker()
        Me.lblHoraInicio = New System.Windows.Forms.Label()
        Me.cboDia = New System.Windows.Forms.ComboBox()
        Me.lblDia = New System.Windows.Forms.Label()
        Me.dgvDisponibilidad = New System.Windows.Forms.DataGridView()
        Me.colId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDia = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colHoraInicio = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colHoraFin = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDisponible = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.pnlAcciones = New System.Windows.Forms.Panel()
        Me.lblTotalSlots = New System.Windows.Forms.Label()
        Me.cmdCerrar = New System.Windows.Forms.Button()
        Me.cmdEliminar = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.grpNuevoSlot.SuspendLayout()
        CType(Me.dgvDisponibilidad, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAcciones.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblSubtitulo)
        Me.pnlHeader.Controls.Add(Me.lblTituloHeader)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(650, 60)
        Me.pnlHeader.TabIndex = 0
        '
        'lblSubtitulo
        '
        Me.lblSubtitulo.AutoSize = True
        Me.lblSubtitulo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblSubtitulo.Location = New System.Drawing.Point(18, 35)
        Me.lblSubtitulo.Name = "lblSubtitulo"
        Me.lblSubtitulo.Size = New System.Drawing.Size(262, 15)
        Me.lblSubtitulo.TabIndex = 1
        Me.lblSubtitulo.Text = "Configurar esquema recurrente semanal de turnos"
        '
        'lblTituloHeader
        '
        Me.lblTituloHeader.AutoSize = True
        Me.lblTituloHeader.Font = New System.Drawing.Font("Segoe UI Semibold", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloHeader.ForeColor = System.Drawing.Color.White
        Me.lblTituloHeader.Location = New System.Drawing.Point(16, 9)
        Me.lblTituloHeader.Name = "lblTituloHeader"
        Me.lblTituloHeader.Size = New System.Drawing.Size(193, 25)
        Me.lblTituloHeader.TabIndex = 0
        Me.lblTituloHeader.Text = "Horarios de la Cancha"
        '
        'grpNuevoSlot
        '
        Me.grpNuevoSlot.Controls.Add(Me.cmdAgregar)
        Me.grpNuevoSlot.Controls.Add(Me.dtpHoraFin)
        Me.grpNuevoSlot.Controls.Add(Me.lblHoraFin)
        Me.grpNuevoSlot.Controls.Add(Me.dtpHoraInicio)
        Me.grpNuevoSlot.Controls.Add(Me.lblHoraInicio)
        Me.grpNuevoSlot.Controls.Add(Me.cboDia)
        Me.grpNuevoSlot.Controls.Add(Me.lblDia)
        Me.grpNuevoSlot.Dock = System.Windows.Forms.DockStyle.Top
        Me.grpNuevoSlot.Location = New System.Drawing.Point(0, 60)
        Me.grpNuevoSlot.Name = "grpNuevoSlot"
        Me.grpNuevoSlot.Size = New System.Drawing.Size(650, 78)
        Me.grpNuevoSlot.TabIndex = 1
        Me.grpNuevoSlot.TabStop = False
        Me.grpNuevoSlot.Text = "Agregar Horario Semanal"
        '
        'cmdAgregar
        '
        Me.cmdAgregar.BackColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.cmdAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdAgregar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdAgregar.ForeColor = System.Drawing.Color.White
        Me.cmdAgregar.Location = New System.Drawing.Point(490, 31)
        Me.cmdAgregar.Name = "cmdAgregar"
        Me.cmdAgregar.Size = New System.Drawing.Size(130, 30)
        Me.cmdAgregar.TabIndex = 6
        Me.cmdAgregar.Text = "+ Agregar Turno"
        Me.cmdAgregar.UseVisualStyleBackColor = False
        '
        'dtpHoraFin
        '
        Me.dtpHoraFin.CustomFormat = "HH:mm"
        Me.dtpHoraFin.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpHoraFin.Location = New System.Drawing.Point(365, 35)
        Me.dtpHoraFin.Name = "dtpHoraFin"
        Me.dtpHoraFin.ShowUpDown = True
        Me.dtpHoraFin.Size = New System.Drawing.Size(95, 23)
        Me.dtpHoraFin.TabIndex = 5
        '
        'lblHoraFin
        '
        Me.lblHoraFin.AutoSize = True
        Me.lblHoraFin.Location = New System.Drawing.Point(362, 17)
        Me.lblHoraFin.Name = "lblHoraFin"
        Me.lblHoraFin.Size = New System.Drawing.Size(55, 15)
        Me.lblHoraFin.TabIndex = 4
        Me.lblHoraFin.Text = "Hora Fin:"
        '
        'dtpHoraInicio
        '
        Me.dtpHoraInicio.CustomFormat = "HH:mm"
        Me.dtpHoraInicio.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpHoraInicio.Location = New System.Drawing.Point(235, 35)
        Me.dtpHoraInicio.Name = "dtpHoraInicio"
        Me.dtpHoraInicio.ShowUpDown = True
        Me.dtpHoraInicio.Size = New System.Drawing.Size(95, 23)
        Me.dtpHoraInicio.TabIndex = 3
        '
        'lblHoraInicio
        '
        Me.lblHoraInicio.AutoSize = True
        Me.lblHoraInicio.Location = New System.Drawing.Point(232, 17)
        Me.lblHoraInicio.Name = "lblHoraInicio"
        Me.lblHoraInicio.Size = New System.Drawing.Size(68, 15)
        Me.lblHoraInicio.TabIndex = 2
        Me.lblHoraInicio.Text = "Hora Inicio:"
        '
        'cboDia
        '
        Me.cboDia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDia.FormattingEnabled = True
        Me.cboDia.Items.AddRange(New Object() {"Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo"})
        Me.cboDia.Location = New System.Drawing.Point(21, 35)
        Me.cboDia.Name = "cboDia"
        Me.cboDia.Size = New System.Drawing.Size(185, 23)
        Me.cboDia.TabIndex = 1
        '
        'lblDia
        '
        Me.lblDia.AutoSize = True
        Me.lblDia.Location = New System.Drawing.Point(18, 17)
        Me.lblDia.Name = "lblDia"
        Me.lblDia.Size = New System.Drawing.Size(89, 15)
        Me.lblDia.TabIndex = 0
        Me.lblDia.Text = "Día de Semana:"
        '
        'dgvDisponibilidad
        '
        Me.dgvDisponibilidad.AllowUserToAddRows = False
        Me.dgvDisponibilidad.AllowUserToDeleteRows = False
        Me.dgvDisponibilidad.AllowUserToResizeRows = False
        Me.dgvDisponibilidad.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDisponibilidad.BackgroundColor = System.Drawing.Color.White
        Me.dgvDisponibilidad.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvDisponibilidad.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvDisponibilidad.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        dataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvDisponibilidad.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1
        Me.dgvDisponibilidad.ColumnHeadersHeight = 30
        Me.dgvDisponibilidad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDisponibilidad.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colId, Me.colDia, Me.colHoraInicio, Me.colHoraFin, Me.colDisponible})
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        dataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(248, Byte), Integer))
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDisponibilidad.DefaultCellStyle = dataGridViewCellStyle2
        Me.dgvDisponibilidad.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDisponibilidad.EnableHeadersVisualStyles = False
        Me.dgvDisponibilidad.Location = New System.Drawing.Point(0, 138)
        Me.dgvDisponibilidad.MultiSelect = False
        Me.dgvDisponibilidad.Name = "dgvDisponibilidad"
        Me.dgvDisponibilidad.ReadOnly = True
        Me.dgvDisponibilidad.RowHeadersVisible = False
        Me.dgvDisponibilidad.RowTemplate.Height = 26
        Me.dgvDisponibilidad.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDisponibilidad.Size = New System.Drawing.Size(650, 274)
        Me.dgvDisponibilidad.TabIndex = 2
        '
        'colId
        '
        Me.colId.DataPropertyName = "Id_disponibilidad"
        Me.colId.FillWeight = 40.0!
        Me.colId.HeaderText = "ID"
        Me.colId.Name = "colId"
        Me.colId.ReadOnly = True
        '
        'colDia
        '
        Me.colDia.DataPropertyName = "Dia_Semana"
        Me.colDia.FillWeight = 100.0!
        Me.colDia.HeaderText = "Día"
        Me.colDia.Name = "colDia"
        Me.colDia.ReadOnly = True
        '
        'colHoraInicio
        '
        Me.colHoraInicio.DataPropertyName = "Hora_Inicio"
        Me.colHoraInicio.FillWeight = 90.0!
        Me.colHoraInicio.HeaderText = "Hora Inicio"
        Me.colHoraInicio.Name = "colHoraInicio"
        Me.colHoraInicio.ReadOnly = True
        '
        'colHoraFin
        '
        Me.colHoraFin.DataPropertyName = "Hora_Fin"
        Me.colHoraFin.FillWeight = 90.0!
        Me.colHoraFin.HeaderText = "Hora Fin"
        Me.colHoraFin.Name = "colHoraFin"
        Me.colHoraFin.ReadOnly = True
        '
        'colDisponible
        '
        Me.colDisponible.DataPropertyName = "Disponible"
        Me.colDisponible.FillWeight = 60.0!
        Me.colDisponible.HeaderText = "Activo"
        Me.colDisponible.Name = "colDisponible"
        Me.colDisponible.ReadOnly = True
        '
        'pnlAcciones
        '
        Me.pnlAcciones.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlAcciones.Controls.Add(Me.lblTotalSlots)
        Me.pnlAcciones.Controls.Add(Me.cmdCerrar)
        Me.pnlAcciones.Controls.Add(Me.cmdEliminar)
        Me.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlAcciones.Location = New System.Drawing.Point(0, 412)
        Me.pnlAcciones.Name = "pnlAcciones"
        Me.pnlAcciones.Size = New System.Drawing.Size(650, 50)
        Me.pnlAcciones.TabIndex = 3
        '
        'lblTotalSlots
        '
        Me.lblTotalSlots.AutoSize = True
        Me.lblTotalSlots.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Italic)
        Me.lblTotalSlots.ForeColor = System.Drawing.Color.Gray
        Me.lblTotalSlots.Location = New System.Drawing.Point(18, 17)
        Me.lblTotalSlots.Name = "lblTotalSlots"
        Me.lblTotalSlots.Size = New System.Drawing.Size(107, 15)
        Me.lblTotalSlots.TabIndex = 2
        Me.lblTotalSlots.Text = "Total turnos: 0"
        '
        'cmdCerrar
        '
        Me.cmdCerrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdCerrar.BackColor = System.Drawing.Color.FromArgb(CType(CType(149, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.cmdCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdCerrar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmdCerrar.ForeColor = System.Drawing.Color.White
        Me.cmdCerrar.Location = New System.Drawing.Point(544, 9)
        Me.cmdCerrar.Name = "cmdCerrar"
        Me.cmdCerrar.Size = New System.Drawing.Size(88, 32)
        Me.cmdCerrar.TabIndex = 1
        Me.cmdCerrar.Text = "Cerrar"
        Me.cmdCerrar.UseVisualStyleBackColor = False
        '
        'cmdEliminar
        '
        Me.cmdEliminar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdEliminar.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cmdEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdEliminar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdEliminar.ForeColor = System.Drawing.Color.White
        Me.cmdEliminar.Location = New System.Drawing.Point(420, 9)
        Me.cmdEliminar.Name = "cmdEliminar"
        Me.cmdEliminar.Size = New System.Drawing.Size(115, 32)
        Me.cmdEliminar.TabIndex = 0
        Me.cmdEliminar.Text = "Desactivar"
        Me.cmdEliminar.UseVisualStyleBackColor = False
        '
        'frmDisponibilidad
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(650, 462)
        Me.Controls.Add(Me.dgvDisponibilidad)
        Me.Controls.Add(Me.pnlAcciones)
        Me.Controls.Add(Me.grpNuevoSlot)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmDisponibilidad"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Horarios de Cancha"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.grpNuevoSlot.ResumeLayout(False)
        Me.grpNuevoSlot.PerformLayout()
        CType(Me.dgvDisponibilidad, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAcciones.ResumeLayout(False)
        Me.pnlAcciones.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
End Class
