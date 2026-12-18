<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmActividadesLista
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
    Friend WithEvents lblEstado As System.Windows.Forms.Label
    Friend WithEvents cboFiltroEstado As System.Windows.Forms.ComboBox
    Friend WithEvents lblDeporte As System.Windows.Forms.Label
    Friend WithEvents cboFiltroDeporte As System.Windows.Forms.ComboBox
    Friend WithEvents lblCancha As System.Windows.Forms.Label
    Friend WithEvents cboFiltroCancha As System.Windows.Forms.ComboBox
    Friend WithEvents cmdBuscar As System.Windows.Forms.Button
    Friend WithEvents cmdLimpiar As System.Windows.Forms.Button
    Friend WithEvents dgvActividades As System.Windows.Forms.DataGridView
    Friend WithEvents colId As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colNombre As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colCancha As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colProfesor As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colDia As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colHorario As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colFechaInicio As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colFechaFin As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colEstado As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents pnlAcciones As System.Windows.Forms.Panel
    Friend WithEvents cmdNueva As System.Windows.Forms.Button
    Friend WithEvents cmdModificar As System.Windows.Forms.Button
    Friend WithEvents cmdCancelarActividad As System.Windows.Forms.Button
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
        Me.cboFiltroCancha = New System.Windows.Forms.ComboBox()
        Me.lblCancha = New System.Windows.Forms.Label()
        Me.dgvActividades = New System.Windows.Forms.DataGridView()
        Me.colId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNombre = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCancha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colProfesor = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDia = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colHorario = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFechaInicio = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFechaFin = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colEstado = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pnlAcciones = New System.Windows.Forms.Panel()
        Me.cmdCancelarActividad = New System.Windows.Forms.Button()
        Me.cmdModificar = New System.Windows.Forms.Button()
        Me.cmdNueva = New System.Windows.Forms.Button()
        Me.lblTotalRegistros = New System.Windows.Forms.Label()
        Me.cmdCerrar = New System.Windows.Forms.Button()
        Me.cmdActualizar = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.pnlFiltros.SuspendLayout()
        CType(Me.dgvActividades, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.pnlHeader.Size = New System.Drawing.Size(980, 60)
        Me.pnlHeader.TabIndex = 0
        '
        'lblDescripcionHeader
        '
        Me.lblDescripcionHeader.AutoSize = True
        Me.lblDescripcionHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDescripcionHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblDescripcionHeader.Location = New System.Drawing.Point(18, 35)
        Me.lblDescripcionHeader.Name = "lblDescripcionHeader"
        Me.lblDescripcionHeader.Size = New System.Drawing.Size(390, 15)
        Me.lblDescripcionHeader.TabIndex = 1
        Me.lblDescripcionHeader.Text = "Agenda de clases, escuelas deportivas y entrenamientos a cargo de profesores"
        '
        'lblTituloHeader
        '
        Me.lblTituloHeader.AutoSize = True
        Me.lblTituloHeader.Font = New System.Drawing.Font("Segoe UI Semibold", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloHeader.ForeColor = System.Drawing.Color.White
        Me.lblTituloHeader.Location = New System.Drawing.Point(16, 9)
        Me.lblTituloHeader.Name = "lblTituloHeader"
        Me.lblTituloHeader.Size = New System.Drawing.Size(262, 25)
        Me.lblTituloHeader.TabIndex = 0
        Me.lblTituloHeader.Text = "Actividades y Entrenamientos"
        '
        'pnlFiltros
        '
        Me.pnlFiltros.BackColor = System.Drawing.Color.FromArgb(CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pnlFiltros.Controls.Add(Me.cmdLimpiar)
        Me.pnlFiltros.Controls.Add(Me.cmdBuscar)
        Me.pnlFiltros.Controls.Add(Me.cboFiltroEstado)
        Me.pnlFiltros.Controls.Add(Me.lblEstado)
        Me.pnlFiltros.Controls.Add(Me.cboFiltroCancha)
        Me.pnlFiltros.Controls.Add(Me.lblCancha)
        Me.pnlFiltros.Controls.Add(Me.cboFiltroDeporte)
        Me.pnlFiltros.Controls.Add(Me.lblDeporte)
        Me.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlFiltros.Location = New System.Drawing.Point(0, 60)
        Me.pnlFiltros.Name = "pnlFiltros"
        Me.pnlFiltros.Size = New System.Drawing.Size(980, 52)
        Me.pnlFiltros.TabIndex = 1
        '
        'cmdLimpiar
        '
        Me.cmdLimpiar.BackColor = System.Drawing.Color.FromArgb(CType(CType(149, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.cmdLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdLimpiar.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.cmdLimpiar.ForeColor = System.Drawing.Color.White
        Me.cmdLimpiar.Location = New System.Drawing.Point(850, 13)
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
        Me.cmdBuscar.Location = New System.Drawing.Point(760, 13)
        Me.cmdBuscar.Name = "cmdBuscar"
        Me.cmdBuscar.Size = New System.Drawing.Size(80, 27)
        Me.cmdBuscar.TabIndex = 6
        Me.cmdBuscar.Text = "Filtrar"
        Me.cmdBuscar.UseVisualStyleBackColor = False
        '
        'cboFiltroEstado
        '
        Me.cboFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFiltroEstado.FormattingEnabled = True
        Me.cboFiltroEstado.Items.AddRange(New Object() {"Todas", "Activa", "Cancelada", "Finalizada"})
        Me.cboFiltroEstado.Location = New System.Drawing.Point(595, 15)
        Me.cboFiltroEstado.Name = "cboFiltroEstado"
        Me.cboFiltroEstado.Size = New System.Drawing.Size(140, 23)
        Me.cboFiltroEstado.TabIndex = 5
        '
        'lblEstado
        '
        Me.lblEstado.AutoSize = True
        Me.lblEstado.Location = New System.Drawing.Point(544, 19)
        Me.lblEstado.Name = "lblEstado"
        Me.lblEstado.Size = New System.Drawing.Size(45, 15)
        Me.lblEstado.TabIndex = 4
        Me.lblEstado.Text = "Estado:"
        '
        'cboFiltroCancha
        '
        Me.cboFiltroCancha.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFiltroCancha.FormattingEnabled = True
        Me.cboFiltroCancha.Location = New System.Drawing.Point(325, 15)
        Me.cboFiltroCancha.Name = "cboFiltroCancha"
        Me.cboFiltroCancha.Size = New System.Drawing.Size(200, 23)
        Me.cboFiltroCancha.TabIndex = 3
        '
        'lblCancha
        '
        Me.lblCancha.AutoSize = True
        Me.lblCancha.Location = New System.Drawing.Point(268, 19)
        Me.lblCancha.Name = "lblCancha"
        Me.lblCancha.Size = New System.Drawing.Size(50, 15)
        Me.lblCancha.TabIndex = 2
        Me.lblCancha.Text = "Cancha:"
        '
        'cboFiltroDeporte
        '
        Me.cboFiltroDeporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFiltroDeporte.FormattingEnabled = True
        Me.cboFiltroDeporte.Location = New System.Drawing.Point(75, 15)
        Me.cboFiltroDeporte.Name = "cboFiltroDeporte"
        Me.cboFiltroDeporte.Size = New System.Drawing.Size(175, 23)
        Me.cboFiltroDeporte.TabIndex = 1
        '
        'lblDeporte
        '
        Me.lblDeporte.AutoSize = True
        Me.lblDeporte.Location = New System.Drawing.Point(18, 19)
        Me.lblDeporte.Name = "lblDeporte"
        Me.lblDeporte.Size = New System.Drawing.Size(52, 15)
        Me.lblDeporte.TabIndex = 0
        Me.lblDeporte.Text = "Deporte:"
        '
        'dgvActividades
        '
        Me.dgvActividades.AllowUserToAddRows = False
        Me.dgvActividades.AllowUserToDeleteRows = False
        Me.dgvActividades.AllowUserToResizeRows = False
        Me.dgvActividades.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvActividades.BackgroundColor = System.Drawing.Color.White
        Me.dgvActividades.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvActividades.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvActividades.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        dataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvActividades.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1
        Me.dgvActividades.ColumnHeadersHeight = 32
        Me.dgvActividades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvActividades.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colId, Me.colNombre, Me.colCancha, Me.colProfesor, Me.colDia, Me.colHorario, Me.colFechaInicio, Me.colFechaFin, Me.colEstado})
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        dataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(248, Byte), Integer))
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvActividades.DefaultCellStyle = dataGridViewCellStyle2
        Me.dgvActividades.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvActividades.EnableHeadersVisualStyles = False
        Me.dgvActividades.Location = New System.Drawing.Point(0, 112)
        Me.dgvActividades.MultiSelect = False
        Me.dgvActividades.Name = "dgvActividades"
        Me.dgvActividades.ReadOnly = True
        Me.dgvActividades.RowHeadersVisible = False
        Me.dgvActividades.RowTemplate.Height = 28
        Me.dgvActividades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvActividades.Size = New System.Drawing.Size(980, 403)
        Me.dgvActividades.TabIndex = 2
        '
        'colId
        '
        Me.colId.DataPropertyName = "Id_actividad"
        Me.colId.FillWeight = 30.0!
        Me.colId.HeaderText = "ID"
        Me.colId.Name = "colId"
        Me.colId.ReadOnly = True
        '
        'colNombre
        '
        Me.colNombre.DataPropertyName = "Nombre"
        Me.colNombre.FillWeight = 110.0!
        Me.colNombre.HeaderText = "Actividad"
        Me.colNombre.Name = "colNombre"
        Me.colNombre.ReadOnly = True
        '
        'colCancha
        '
        Me.colCancha.DataPropertyName = "NombreCancha"
        Me.colCancha.FillWeight = 90.0!
        Me.colCancha.HeaderText = "Cancha"
        Me.colCancha.Name = "colCancha"
        Me.colCancha.ReadOnly = True
        '
        'colProfesor
        '
        Me.colProfesor.DataPropertyName = "NombreProfesor"
        Me.colProfesor.FillWeight = 90.0!
        Me.colProfesor.HeaderText = "Profesor"
        Me.colProfesor.Name = "colProfesor"
        Me.colProfesor.ReadOnly = True
        '
        'colDia
        '
        Me.colDia.DataPropertyName = "Dia_Semana"
        Me.colDia.FillWeight = 60.0!
        Me.colDia.HeaderText = "Día"
        Me.colDia.Name = "colDia"
        Me.colDia.ReadOnly = True
        '
        'colHorario
        '
        Me.colHorario.DataPropertyName = "HorarioFormateado"
        Me.colHorario.FillWeight = 70.0!
        Me.colHorario.HeaderText = "Horario"
        Me.colHorario.Name = "colHorario"
        Me.colHorario.ReadOnly = True
        '
        'colFechaInicio
        '
        Me.colFechaInicio.DataPropertyName = "Fecha_Inicio"
        Me.colFechaInicio.FillWeight = 60.0!
        Me.colFechaInicio.HeaderText = "Desde"
        Me.colFechaInicio.Name = "colFechaInicio"
        Me.colFechaInicio.ReadOnly = True
        '
        'colFechaFin
        '
        Me.colFechaFin.DataPropertyName = "Fecha_Fin"
        Me.colFechaFin.FillWeight = 60.0!
        Me.colFechaFin.HeaderText = "Hasta"
        Me.colFechaFin.Name = "colFechaFin"
        Me.colFechaFin.ReadOnly = True
        '
        'colEstado
        '
        Me.colEstado.DataPropertyName = "Estado"
        Me.colEstado.FillWeight = 50.0!
        Me.colEstado.HeaderText = "Estado"
        Me.colEstado.Name = "colEstado"
        Me.colEstado.ReadOnly = True
        '
        'pnlAcciones
        '
        Me.pnlAcciones.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlAcciones.Controls.Add(Me.cmdCancelarActividad)
        Me.pnlAcciones.Controls.Add(Me.cmdModificar)
        Me.pnlAcciones.Controls.Add(Me.cmdNueva)
        Me.pnlAcciones.Controls.Add(Me.lblTotalRegistros)
        Me.pnlAcciones.Controls.Add(Me.cmdCerrar)
        Me.pnlAcciones.Controls.Add(Me.cmdActualizar)
        Me.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlAcciones.Location = New System.Drawing.Point(0, 515)
        Me.pnlAcciones.Name = "pnlAcciones"
        Me.pnlAcciones.Size = New System.Drawing.Size(980, 55)
        Me.pnlAcciones.TabIndex = 3
        '
        'cmdCancelarActividad
        '
        Me.cmdCancelarActividad.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.cmdCancelarActividad.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdCancelarActividad.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdCancelarActividad.ForeColor = System.Drawing.Color.White
        Me.cmdCancelarActividad.Location = New System.Drawing.Point(348, 10)
        Me.cmdCancelarActividad.Name = "cmdCancelarActividad"
        Me.cmdCancelarActividad.Size = New System.Drawing.Size(120, 34)
        Me.cmdCancelarActividad.TabIndex = 2
        Me.cmdCancelarActividad.Text = "Cancelar Actividad"
        Me.cmdCancelarActividad.UseVisualStyleBackColor = False
        '
        'cmdModificar
        '
        Me.cmdModificar.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.cmdModificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdModificar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdModificar.ForeColor = System.Drawing.Color.White
        Me.cmdModificar.Location = New System.Drawing.Point(242, 10)
        Me.cmdModificar.Name = "cmdModificar"
        Me.cmdModificar.Size = New System.Drawing.Size(100, 34)
        Me.cmdModificar.TabIndex = 1
        Me.cmdModificar.Text = "Modificar"
        Me.cmdModificar.UseVisualStyleBackColor = False
        '
        'cmdNueva
        '
        Me.cmdNueva.BackColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.cmdNueva.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdNueva.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdNueva.ForeColor = System.Drawing.Color.White
        Me.cmdNueva.Location = New System.Drawing.Point(115, 10)
        Me.cmdNueva.Name = "cmdNueva"
        Me.cmdNueva.Size = New System.Drawing.Size(121, 34)
        Me.cmdNueva.TabIndex = 0
        Me.cmdNueva.Text = "+ Nueva Actividad"
        Me.cmdNueva.UseVisualStyleBackColor = False
        '
        'lblTotalRegistros
        '
        Me.lblTotalRegistros.AutoSize = True
        Me.lblTotalRegistros.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Italic)
        Me.lblTotalRegistros.ForeColor = System.Drawing.Color.Gray
        Me.lblTotalRegistros.Location = New System.Drawing.Point(16, 20)
        Me.lblTotalRegistros.Name = "lblTotalRegistros"
        Me.lblTotalRegistros.Size = New System.Drawing.Size(117, 15)
        Me.lblTotalRegistros.TabIndex = 5
        Me.lblTotalRegistros.Text = "Total de actividades: 0"
        '
        'cmdCerrar
        '
        Me.cmdCerrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdCerrar.BackColor = System.Drawing.Color.FromArgb(CType(CType(149, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.cmdCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdCerrar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmdCerrar.ForeColor = System.Drawing.Color.White
        Me.cmdCerrar.Location = New System.Drawing.Point(877, 10)
        Me.cmdCerrar.Name = "cmdCerrar"
        Me.cmdCerrar.Size = New System.Drawing.Size(88, 34)
        Me.cmdCerrar.TabIndex = 4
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
        Me.cmdActualizar.Location = New System.Drawing.Point(783, 10)
        Me.cmdActualizar.Name = "cmdActualizar"
        Me.cmdActualizar.Size = New System.Drawing.Size(88, 34)
        Me.cmdActualizar.TabIndex = 3
        Me.cmdActualizar.Text = "Actualizar"
        Me.cmdActualizar.UseVisualStyleBackColor = False
        '
        'frmActividadesLista
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(980, 570)
        Me.Controls.Add(Me.dgvActividades)
        Me.Controls.Add(Me.pnlAcciones)
        Me.Controls.Add(Me.pnlFiltros)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "frmActividadesLista"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Agenda de Actividades"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlFiltros.ResumeLayout(False)
        Me.pnlFiltros.PerformLayout()
        CType(Me.dgvActividades, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAcciones.ResumeLayout(False)
        Me.pnlAcciones.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
End Class
