<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBackup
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
    Friend WithEvents grpConfig As System.Windows.Forms.GroupBox
    Friend WithEvents lblCarpeta As System.Windows.Forms.Label
    Friend WithEvents txtRutaCarpeta As System.Windows.Forms.TextBox
    Friend WithEvents cmdSeleccionarCarpeta As System.Windows.Forms.Button
    Friend WithEvents lblNombreArchivo As System.Windows.Forms.Label
    Friend WithEvents txtNombreArchivo As System.Windows.Forms.TextBox
    Friend WithEvents lblDescripcion As System.Windows.Forms.Label
    Friend WithEvents txtDescripcion As System.Windows.Forms.TextBox
    Friend WithEvents grpSeguridad As System.Windows.Forms.GroupBox
    Friend WithEvents lblClaveAdmin As System.Windows.Forms.Label
    Friend WithEvents txtClaveAdmin As System.Windows.Forms.TextBox
    Friend WithEvents chkMostrarClave As System.Windows.Forms.CheckBox
    Friend WithEvents lblClaveGerente As System.Windows.Forms.Label
    Friend WithEvents txtClaveGerente As System.Windows.Forms.TextBox
    Friend WithEvents chkMostrarClaveGerente As System.Windows.Forms.CheckBox
    Friend WithEvents tabControl As System.Windows.Forms.TabControl
    Friend WithEvents tabNuevoBackup As System.Windows.Forms.TabPage
    Friend WithEvents tabHistorial As System.Windows.Forms.TabPage
    Friend WithEvents dgvHistorial As System.Windows.Forms.DataGridView
    Friend WithEvents colId As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colFecha As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colArchivo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTamano As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colDescripcion As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colUsuario As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents pnlAcciones As System.Windows.Forms.Panel
    Friend WithEvents cmdRestaurarBackup As System.Windows.Forms.Button
    Friend WithEvents cmdIniciarBackup As System.Windows.Forms.Button
    Friend WithEvents cmdCerrar As System.Windows.Forms.Button
    Friend WithEvents prgProgreso As System.Windows.Forms.ProgressBar
    Friend WithEvents lblEstado As System.Windows.Forms.Label
    Friend WithEvents grpInfo As System.Windows.Forms.GroupBox
    Friend WithEvents txtLog As System.Windows.Forms.TextBox

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim dataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim dataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblDescripcionHeader = New System.Windows.Forms.Label()
        Me.lblTituloHeader = New System.Windows.Forms.Label()
        Me.tabControl = New System.Windows.Forms.TabControl()
        Me.tabNuevoBackup = New System.Windows.Forms.TabPage()
        Me.grpInfo = New System.Windows.Forms.GroupBox()
        Me.txtLog = New System.Windows.Forms.TextBox()
        Me.grpSeguridad = New System.Windows.Forms.GroupBox()
        Me.chkMostrarClave = New System.Windows.Forms.CheckBox()
        Me.txtClaveAdmin = New System.Windows.Forms.TextBox()
        Me.lblClaveAdmin = New System.Windows.Forms.Label()
        Me.chkMostrarClaveGerente = New System.Windows.Forms.CheckBox()
        Me.txtClaveGerente = New System.Windows.Forms.TextBox()
        Me.lblClaveGerente = New System.Windows.Forms.Label()
        Me.grpConfig = New System.Windows.Forms.GroupBox()
        Me.txtDescripcion = New System.Windows.Forms.TextBox()
        Me.lblDescripcion = New System.Windows.Forms.Label()
        Me.txtNombreArchivo = New System.Windows.Forms.TextBox()
        Me.lblNombreArchivo = New System.Windows.Forms.Label()
        Me.cmdSeleccionarCarpeta = New System.Windows.Forms.Button()
        Me.txtRutaCarpeta = New System.Windows.Forms.TextBox()
        Me.lblCarpeta = New System.Windows.Forms.Label()
        Me.tabHistorial = New System.Windows.Forms.TabPage()
        Me.dgvHistorial = New System.Windows.Forms.DataGridView()
        Me.colId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFecha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colArchivo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTamano = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDescripcion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colUsuario = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pnlAcciones = New System.Windows.Forms.Panel()
        Me.lblEstado = New System.Windows.Forms.Label()
        Me.prgProgreso = New System.Windows.Forms.ProgressBar()
        Me.cmdCerrar = New System.Windows.Forms.Button()
        Me.cmdRestaurarBackup = New System.Windows.Forms.Button()
        Me.cmdIniciarBackup = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.tabControl.SuspendLayout()
        Me.tabNuevoBackup.SuspendLayout()
        Me.grpInfo.SuspendLayout()
        Me.grpSeguridad.SuspendLayout()
        Me.grpConfig.SuspendLayout()
        Me.tabHistorial.SuspendLayout()
        CType(Me.dgvHistorial, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.pnlHeader.Size = New System.Drawing.Size(784, 65)
        Me.pnlHeader.TabIndex = 0
        '
        'lblDescripcionHeader
        '
        Me.lblDescripcionHeader.AutoSize = True
        Me.lblDescripcionHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblDescripcionHeader.Location = New System.Drawing.Point(22, 38)
        Me.lblDescripcionHeader.Name = "lblDescripcionHeader"
        Me.lblDescripcionHeader.Size = New System.Drawing.Size(560, 15)
        Me.lblDescripcionHeader.TabIndex = 1
        Me.lblDescripcionHeader.Text = "Genere copias de respaldo (.bak) autorizadas con clave de administrador y consulte el historial."
        '
        'lblTituloHeader
        '
        Me.lblTituloHeader.AutoSize = True
        Me.lblTituloHeader.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTituloHeader.ForeColor = System.Drawing.Color.White
        Me.lblTituloHeader.Location = New System.Drawing.Point(20, 10)
        Me.lblTituloHeader.Name = "lblTituloHeader"
        Me.lblTituloHeader.Size = New System.Drawing.Size(325, 25)
        Me.lblTituloHeader.TabIndex = 0
        Me.lblTituloHeader.Text = "COPIA DE SEGURIDAD (BACKUP)"
        '
        'tabControl
        '
        Me.tabControl.Controls.Add(Me.tabNuevoBackup)
        Me.tabControl.Controls.Add(Me.tabHistorial)
        Me.tabControl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabControl.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.tabControl.Location = New System.Drawing.Point(0, 65)
        Me.tabControl.Name = "tabControl"
        Me.tabControl.SelectedIndex = 0
        Me.tabControl.Size = New System.Drawing.Size(784, 520)
        Me.tabControl.TabIndex = 1
        '
        'tabNuevoBackup
        '
        Me.tabNuevoBackup.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.tabNuevoBackup.Controls.Add(Me.grpInfo)
        Me.tabNuevoBackup.Controls.Add(Me.grpSeguridad)
        Me.tabNuevoBackup.Controls.Add(Me.grpConfig)
        Me.tabNuevoBackup.Location = New System.Drawing.Point(4, 25)
        Me.tabNuevoBackup.Name = "tabNuevoBackup"
        Me.tabNuevoBackup.Padding = New System.Windows.Forms.Padding(12)
        Me.tabNuevoBackup.Size = New System.Drawing.Size(776, 491)
        Me.tabNuevoBackup.TabIndex = 0
        Me.tabNuevoBackup.Text = "Generar Respaldo"
        '
        'grpInfo
        '
        Me.grpInfo.Controls.Add(Me.txtLog)
        Me.grpInfo.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.grpInfo.Location = New System.Drawing.Point(15, 335)
        Me.grpInfo.Name = "grpInfo"
        Me.grpInfo.Size = New System.Drawing.Size(746, 135)
        Me.grpInfo.TabIndex = 2
        Me.grpInfo.TabStop = False
        Me.grpInfo.Text = " Registro de Actividad "
        '
        'txtLog
        '
        Me.txtLog.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.txtLog.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtLog.Font = New System.Drawing.Font("Consolas", 8.5!)
        Me.txtLog.Location = New System.Drawing.Point(3, 19)
        Me.txtLog.Multiline = True
        Me.txtLog.Name = "txtLog"
        Me.txtLog.ReadOnly = True
        Me.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtLog.Size = New System.Drawing.Size(740, 113)
        Me.txtLog.TabIndex = 0
        '
        'grpSeguridad
        '
        Me.grpSeguridad.Controls.Add(Me.chkMostrarClaveGerente)
        Me.grpSeguridad.Controls.Add(Me.txtClaveGerente)
        Me.grpSeguridad.Controls.Add(Me.lblClaveGerente)
        Me.grpSeguridad.Controls.Add(Me.chkMostrarClave)
        Me.grpSeguridad.Controls.Add(Me.txtClaveAdmin)
        Me.grpSeguridad.Controls.Add(Me.lblClaveAdmin)
        Me.grpSeguridad.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.grpSeguridad.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.grpSeguridad.Location = New System.Drawing.Point(15, 235)
        Me.grpSeguridad.Name = "grpSeguridad"
        Me.grpSeguridad.Size = New System.Drawing.Size(746, 95)
        Me.grpSeguridad.TabIndex = 1
        Me.grpSeguridad.TabStop = False
        Me.grpSeguridad.Text = " Autorización de Seguridad (Requerido) "
        '
        'chkMostrarClave
        '
        Me.chkMostrarClave.AutoSize = True
        Me.chkMostrarClave.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chkMostrarClave.ForeColor = System.Drawing.Color.DimGray
        Me.chkMostrarClave.Location = New System.Drawing.Point(232, 70)
        Me.chkMostrarClave.Name = "chkMostrarClave"
        Me.chkMostrarClave.Size = New System.Drawing.Size(123, 19)
        Me.chkMostrarClave.TabIndex = 2
        Me.chkMostrarClave.Text = "Mostrar caracteres"
        Me.chkMostrarClave.UseVisualStyleBackColor = True
        '
        'txtClaveAdmin
        '
        Me.txtClaveAdmin.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtClaveAdmin.ForeColor = System.Drawing.Color.Black
        Me.txtClaveAdmin.Location = New System.Drawing.Point(20, 44)
        Me.txtClaveAdmin.MaxLength = 100
        Me.txtClaveAdmin.Name = "txtClaveAdmin"
        Me.txtClaveAdmin.Size = New System.Drawing.Size(335, 24)
        Me.txtClaveAdmin.TabIndex = 1
        Me.txtClaveAdmin.UseSystemPasswordChar = True
        '
        'lblClaveAdmin
        '
        Me.lblClaveAdmin.AutoSize = True
        Me.lblClaveAdmin.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClaveAdmin.ForeColor = System.Drawing.Color.Black
        Me.lblClaveAdmin.Location = New System.Drawing.Point(17, 24)
        Me.lblClaveAdmin.Name = "lblClaveAdmin"
        Me.lblClaveAdmin.Size = New System.Drawing.Size(273, 15)
        Me.lblClaveAdmin.TabIndex = 0
        Me.lblClaveAdmin.Text = "Contraseña de Administrador: *"
        '
        'chkMostrarClaveGerente
        '
        Me.chkMostrarClaveGerente.AutoSize = True
        Me.chkMostrarClaveGerente.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chkMostrarClaveGerente.ForeColor = System.Drawing.Color.DimGray
        Me.chkMostrarClaveGerente.Location = New System.Drawing.Point(597, 70)
        Me.chkMostrarClaveGerente.Name = "chkMostrarClaveGerente"
        Me.chkMostrarClaveGerente.Size = New System.Drawing.Size(123, 19)
        Me.chkMostrarClaveGerente.TabIndex = 5
        Me.chkMostrarClaveGerente.Text = "Mostrar caracteres"
        Me.chkMostrarClaveGerente.UseVisualStyleBackColor = True
        '
        'txtClaveGerente
        '
        Me.txtClaveGerente.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtClaveGerente.ForeColor = System.Drawing.Color.Black
        Me.txtClaveGerente.Location = New System.Drawing.Point(385, 44)
        Me.txtClaveGerente.MaxLength = 100
        Me.txtClaveGerente.Name = "txtClaveGerente"
        Me.txtClaveGerente.Size = New System.Drawing.Size(335, 24)
        Me.txtClaveGerente.TabIndex = 4
        Me.txtClaveGerente.UseSystemPasswordChar = True
        '
        'lblClaveGerente
        '
        Me.lblClaveGerente.AutoSize = True
        Me.lblClaveGerente.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClaveGerente.ForeColor = System.Drawing.Color.Black
        Me.lblClaveGerente.Location = New System.Drawing.Point(382, 24)
        Me.lblClaveGerente.Name = "lblClaveGerente"
        Me.lblClaveGerente.Size = New System.Drawing.Size(273, 15)
        Me.lblClaveGerente.TabIndex = 3
        Me.lblClaveGerente.Text = "Contraseña de Gerente (Co-autorización): *"
        Me.lblClaveAdmin.Text = "Ingrese su contraseña de Administrador actual: *"
        '
        'grpConfig
        '
        Me.grpConfig.Controls.Add(Me.txtDescripcion)
        Me.grpConfig.Controls.Add(Me.lblDescripcion)
        Me.grpConfig.Controls.Add(Me.txtNombreArchivo)
        Me.grpConfig.Controls.Add(Me.lblNombreArchivo)
        Me.grpConfig.Controls.Add(Me.cmdSeleccionarCarpeta)
        Me.grpConfig.Controls.Add(Me.txtRutaCarpeta)
        Me.grpConfig.Controls.Add(Me.lblCarpeta)
        Me.grpConfig.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpConfig.Location = New System.Drawing.Point(15, 12)
        Me.grpConfig.Name = "grpConfig"
        Me.grpConfig.Size = New System.Drawing.Size(746, 215)
        Me.grpConfig.TabIndex = 0
        Me.grpConfig.TabStop = False
        Me.grpConfig.Text = " Parámetros del Respaldo "
        '
        'txtDescripcion
        '
        Me.txtDescripcion.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtDescripcion.Location = New System.Drawing.Point(20, 160)
        Me.txtDescripcion.MaxLength = 500
        Me.txtDescripcion.Name = "txtDescripcion"
        Me.txtDescripcion.Size = New System.Drawing.Size(580, 24)
        Me.txtDescripcion.TabIndex = 6
        '
        'lblDescripcion
        '
        Me.lblDescripcion.AutoSize = True
        Me.lblDescripcion.Location = New System.Drawing.Point(17, 140)
        Me.lblDescripcion.Name = "lblDescripcion"
        Me.lblDescripcion.Size = New System.Drawing.Size(306, 17)
        Me.lblDescripcion.TabIndex = 5
        Me.lblDescripcion.Text = "Descripción / Motivo por el cual se realiza el backup: *"
        '
        'txtNombreArchivo
        '
        Me.txtNombreArchivo.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtNombreArchivo.Location = New System.Drawing.Point(20, 102)
        Me.txtNombreArchivo.Name = "txtNombreArchivo"
        Me.txtNombreArchivo.Size = New System.Drawing.Size(580, 24)
        Me.txtNombreArchivo.TabIndex = 4
        '
        'lblNombreArchivo
        '
        Me.lblNombreArchivo.AutoSize = True
        Me.lblNombreArchivo.Location = New System.Drawing.Point(17, 82)
        Me.lblNombreArchivo.Name = "lblNombreArchivo"
        Me.lblNombreArchivo.Size = New System.Drawing.Size(126, 17)
        Me.lblNombreArchivo.TabIndex = 3
        Me.lblNombreArchivo.Text = "Nombre del archivo:"
        '
        'cmdSeleccionarCarpeta
        '
        Me.cmdSeleccionarCarpeta.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdSeleccionarCarpeta.Location = New System.Drawing.Point(615, 45)
        Me.cmdSeleccionarCarpeta.Name = "cmdSeleccionarCarpeta"
        Me.cmdSeleccionarCarpeta.Size = New System.Drawing.Size(115, 26)
        Me.cmdSeleccionarCarpeta.TabIndex = 2
        Me.cmdSeleccionarCarpeta.Text = "Examinar..."
        Me.cmdSeleccionarCarpeta.UseVisualStyleBackColor = True
        '
        'txtRutaCarpeta
        '
        Me.txtRutaCarpeta.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtRutaCarpeta.Location = New System.Drawing.Point(20, 46)
        Me.txtRutaCarpeta.Name = "txtRutaCarpeta"
        Me.txtRutaCarpeta.Size = New System.Drawing.Size(580, 24)
        Me.txtRutaCarpeta.TabIndex = 1
        '
        'lblCarpeta
        '
        Me.lblCarpeta.AutoSize = True
        Me.lblCarpeta.Location = New System.Drawing.Point(17, 26)
        Me.lblCarpeta.Name = "lblCarpeta"
        Me.lblCarpeta.Size = New System.Drawing.Size(113, 17)
        Me.lblCarpeta.TabIndex = 0
        Me.lblCarpeta.Text = "Carpeta de salida:"
        '
        'tabHistorial
        '
        Me.tabHistorial.Controls.Add(Me.dgvHistorial)
        Me.tabHistorial.Location = New System.Drawing.Point(4, 25)
        Me.tabHistorial.Name = "tabHistorial"
        Me.tabHistorial.Padding = New System.Windows.Forms.Padding(10)
        Me.tabHistorial.Size = New System.Drawing.Size(776, 491)
        Me.tabHistorial.TabIndex = 1
        Me.tabHistorial.Text = "Historial de Copias Realizadas"
        Me.tabHistorial.UseVisualStyleBackColor = True
        '
        'dgvHistorial
        '
        Me.dgvHistorial.AllowUserToAddRows = False
        Me.dgvHistorial.AllowUserToDeleteRows = False
        Me.dgvHistorial.AllowUserToResizeRows = False
        Me.dgvHistorial.BackgroundColor = System.Drawing.Color.WhiteSmoke
        Me.dgvHistorial.BorderStyle = System.Windows.Forms.BorderStyle.None
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(245, Byte), Integer))
        dataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(37, Byte), Integer), CType(CType(41, Byte), Integer))
        dataGridViewCellStyle1.Padding = New System.Windows.Forms.Padding(3)
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvHistorial.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1
        Me.dgvHistorial.ColumnHeadersHeight = 32
        Me.dgvHistorial.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colId, Me.colFecha, Me.colArchivo, Me.colTamano, Me.colDescripcion, Me.colUsuario})
        Me.dgvHistorial.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvHistorial.EnableHeadersVisualStyles = False
        Me.dgvHistorial.GridColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.dgvHistorial.Location = New System.Drawing.Point(10, 10)
        Me.dgvHistorial.MultiSelect = False
        Me.dgvHistorial.Name = "dgvHistorial"
        Me.dgvHistorial.ReadOnly = True
        Me.dgvHistorial.RowHeadersVisible = False
        dataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        dataGridViewCellStyle2.Padding = New System.Windows.Forms.Padding(2)
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White
        Me.dgvHistorial.RowsDefaultCellStyle = dataGridViewCellStyle2
        Me.dgvHistorial.RowTemplate.Height = 28
        Me.dgvHistorial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvHistorial.Size = New System.Drawing.Size(756, 471)
        Me.dgvHistorial.TabIndex = 0
        '
        'colId
        '
        Me.colId.DataPropertyName = "Id_backup"
        Me.colId.HeaderText = "ID"
        Me.colId.Name = "colId"
        Me.colId.ReadOnly = True
        Me.colId.Width = 50
        '
        'colFecha
        '
        Me.colFecha.DataPropertyName = "Fecha_Hora"
        Me.colFecha.HeaderText = "Fecha y Hora"
        Me.colFecha.Name = "colFecha"
        Me.colFecha.ReadOnly = True
        Me.colFecha.Width = 130
        '
        'colArchivo
        '
        Me.colArchivo.DataPropertyName = "Nombre_Archivo"
        Me.colArchivo.HeaderText = "Archivo"
        Me.colArchivo.Name = "colArchivo"
        Me.colArchivo.ReadOnly = True
        Me.colArchivo.Width = 180
        '
        'colTamano
        '
        Me.colTamano.DataPropertyName = "Tamano_MB"
        Me.colTamano.HeaderText = "Tamaño (MB)"
        Me.colTamano.Name = "colTamano"
        Me.colTamano.ReadOnly = True
        Me.colTamano.Width = 90
        '
        'colDescripcion
        '
        Me.colDescripcion.DataPropertyName = "Descripcion"
        Me.colDescripcion.HeaderText = "Motivo / Descripción"
        Me.colDescripcion.Name = "colDescripcion"
        Me.colDescripcion.ReadOnly = True
        Me.colDescripcion.Width = 170
        '
        'colUsuario
        '
        Me.colUsuario.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colUsuario.DataPropertyName = "UsuarioResponsable"
        Me.colUsuario.HeaderText = "Responsable"
        Me.colUsuario.Name = "colUsuario"
        Me.colUsuario.ReadOnly = True
        '
        'pnlAcciones
        '
        Me.pnlAcciones.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlAcciones.Controls.Add(Me.lblEstado)
        Me.pnlAcciones.Controls.Add(Me.prgProgreso)
        Me.pnlAcciones.Controls.Add(Me.cmdCerrar)
        Me.pnlAcciones.Controls.Add(Me.cmdIniciarBackup)
        Me.pnlAcciones.Controls.Add(Me.cmdRestaurarBackup)
        Me.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlAcciones.Location = New System.Drawing.Point(0, 585)
        Me.pnlAcciones.Name = "pnlAcciones"
        Me.pnlAcciones.Size = New System.Drawing.Size(784, 65)
        Me.pnlAcciones.TabIndex = 2
        '
        'lblEstado
        '
        Me.lblEstado.AutoSize = True
        Me.lblEstado.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblEstado.ForeColor = System.Drawing.Color.DimGray
        Me.lblEstado.Location = New System.Drawing.Point(18, 38)
        Me.lblEstado.Name = "lblEstado"
        Me.lblEstado.Size = New System.Drawing.Size(161, 15)
        Me.lblEstado.TabIndex = 3
        Me.lblEstado.Text = "Listo para iniciar el respaldo."
        '
        'prgProgreso
        '
        Me.prgProgreso.Location = New System.Drawing.Point(20, 14)
        Me.prgProgreso.Name = "prgProgreso"
        Me.prgProgreso.Size = New System.Drawing.Size(260, 18)
        Me.prgProgreso.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.prgProgreso.TabIndex = 2
        '
        'cmdCerrar
        '
        Me.cmdCerrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdCerrar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdCerrar.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmdCerrar.Location = New System.Drawing.Point(660, 16)
        Me.cmdCerrar.Name = "cmdCerrar"
        Me.cmdCerrar.Size = New System.Drawing.Size(110, 32)
        Me.cmdCerrar.TabIndex = 2
        Me.cmdCerrar.Text = "&Cerrar"
        Me.cmdCerrar.UseVisualStyleBackColor = True
        '
        'cmdRestaurarBackup
        '
        Me.cmdRestaurarBackup.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdRestaurarBackup.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(126, Byte), Integer), CType(CType(34, Byte), Integer))
        Me.cmdRestaurarBackup.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdRestaurarBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdRestaurarBackup.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cmdRestaurarBackup.ForeColor = System.Drawing.Color.White
        Me.cmdRestaurarBackup.Location = New System.Drawing.Point(295, 16)
        Me.cmdRestaurarBackup.Name = "cmdRestaurarBackup"
        Me.cmdRestaurarBackup.Size = New System.Drawing.Size(165, 32)
        Me.cmdRestaurarBackup.TabIndex = 1
        Me.cmdRestaurarBackup.Text = "♻ &Restaurar .bak"
        Me.cmdRestaurarBackup.UseVisualStyleBackColor = False
        '
        'cmdIniciarBackup
        '
        Me.cmdIniciarBackup.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmdIniciarBackup.BackColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.cmdIniciarBackup.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdIniciarBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdIniciarBackup.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cmdIniciarBackup.ForeColor = System.Drawing.Color.White
        Me.cmdIniciarBackup.Location = New System.Drawing.Point(470, 16)
        Me.cmdIniciarBackup.Name = "cmdIniciarBackup"
        Me.cmdIniciarBackup.Size = New System.Drawing.Size(180, 32)
        Me.cmdIniciarBackup.TabIndex = 0
        Me.cmdIniciarBackup.Text = "🔒 &Autorizar y Respaldar"
        Me.cmdIniciarBackup.UseVisualStyleBackColor = False
        '
        'frmBackup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(784, 650)
        Me.Controls.Add(Me.tabControl)
        Me.Controls.Add(Me.pnlAcciones)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmBackup"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Copia de Seguridad de Base de Datos"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.tabControl.ResumeLayout(False)
        Me.tabNuevoBackup.ResumeLayout(False)
        Me.grpInfo.ResumeLayout(False)
        Me.grpInfo.PerformLayout()
        Me.grpSeguridad.ResumeLayout(False)
        Me.grpSeguridad.PerformLayout()
        Me.grpConfig.ResumeLayout(False)
        Me.grpConfig.PerformLayout()
        Me.tabHistorial.ResumeLayout(False)
        CType(Me.dgvHistorial, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAcciones.ResumeLayout(False)
        Me.pnlAcciones.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
End Class
