<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmNuevaReserva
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
    Friend WithEvents grpDatosTurno As System.Windows.Forms.GroupBox
    Friend WithEvents lblCancha As System.Windows.Forms.Label
    Friend WithEvents cboCancha As System.Windows.Forms.ComboBox
    Friend WithEvents lblFecha As System.Windows.Forms.Label
    Friend WithEvents dtpFecha As System.Windows.Forms.DateTimePicker
    Friend WithEvents cmdBuscarTurnos As System.Windows.Forms.Button
    Friend WithEvents lblTurno As System.Windows.Forms.Label
    Friend WithEvents cboTurnos As System.Windows.Forms.ComboBox
    Friend WithEvents lblPrecioInfo As System.Windows.Forms.Label
    Friend WithEvents grpDatosCliente As System.Windows.Forms.GroupBox
    Friend WithEvents lblCliente As System.Windows.Forms.Label
    Friend WithEvents txtCliente As System.Windows.Forms.TextBox
    Friend WithEvents lblTelefono As System.Windows.Forms.Label
    Friend WithEvents txtTelefono As System.Windows.Forms.TextBox
    Friend WithEvents cmdGuardar As System.Windows.Forms.Button
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents erpReserva As System.Windows.Forms.ErrorProvider

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblDescripcionHeader = New System.Windows.Forms.Label()
        Me.lblTituloHeader = New System.Windows.Forms.Label()
        Me.grpDatosTurno = New System.Windows.Forms.GroupBox()
        Me.lblPrecioInfo = New System.Windows.Forms.Label()
        Me.cboTurnos = New System.Windows.Forms.ComboBox()
        Me.lblTurno = New System.Windows.Forms.Label()
        Me.cmdBuscarTurnos = New System.Windows.Forms.Button()
        Me.dtpFecha = New System.Windows.Forms.DateTimePicker()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.cboCancha = New System.Windows.Forms.ComboBox()
        Me.lblCancha = New System.Windows.Forms.Label()
        Me.grpDatosCliente = New System.Windows.Forms.GroupBox()
        Me.txtTelefono = New System.Windows.Forms.TextBox()
        Me.lblTelefono = New System.Windows.Forms.Label()
        Me.txtCliente = New System.Windows.Forms.TextBox()
        Me.lblCliente = New System.Windows.Forms.Label()
        Me.cmdGuardar = New System.Windows.Forms.Button()
        Me.cmdCancelar = New System.Windows.Forms.Button()
        Me.erpReserva = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlHeader.SuspendLayout()
        Me.grpDatosTurno.SuspendLayout()
        Me.grpDatosCliente.SuspendLayout()
        CType(Me.erpReserva, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.pnlHeader.Size = New System.Drawing.Size(460, 60)
        Me.pnlHeader.TabIndex = 0
        '
        'lblDescripcionHeader
        '
        Me.lblDescripcionHeader.AutoSize = True
        Me.lblDescripcionHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDescripcionHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblDescripcionHeader.Location = New System.Drawing.Point(18, 35)
        Me.lblDescripcionHeader.Name = "lblDescripcionHeader"
        Me.lblDescripcionHeader.Size = New System.Drawing.Size(268, 15)
        Me.lblDescripcionHeader.TabIndex = 1
        Me.lblDescripcionHeader.Text = "Seleccione la cancha, horario y datos del cliente"
        '
        'lblTituloHeader
        '
        Me.lblTituloHeader.AutoSize = True
        Me.lblTituloHeader.Font = New System.Drawing.Font("Segoe UI Semibold", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloHeader.ForeColor = System.Drawing.Color.White
        Me.lblTituloHeader.Location = New System.Drawing.Point(16, 9)
        Me.lblTituloHeader.Name = "lblTituloHeader"
        Me.lblTituloHeader.Size = New System.Drawing.Size(133, 25)
        Me.lblTituloHeader.TabIndex = 0
        Me.lblTituloHeader.Text = "Nueva Reserva"
        '
        'grpDatosTurno
        '
        Me.grpDatosTurno.Controls.Add(Me.lblPrecioInfo)
        Me.grpDatosTurno.Controls.Add(Me.cboTurnos)
        Me.grpDatosTurno.Controls.Add(Me.lblTurno)
        Me.grpDatosTurno.Controls.Add(Me.cmdBuscarTurnos)
        Me.grpDatosTurno.Controls.Add(Me.dtpFecha)
        Me.grpDatosTurno.Controls.Add(Me.lblFecha)
        Me.grpDatosTurno.Controls.Add(Me.cboCancha)
        Me.grpDatosTurno.Controls.Add(Me.lblCancha)
        Me.grpDatosTurno.Location = New System.Drawing.Point(18, 70)
        Me.grpDatosTurno.Name = "grpDatosTurno"
        Me.grpDatosTurno.Size = New System.Drawing.Size(422, 195)
        Me.grpDatosTurno.TabIndex = 1
        Me.grpDatosTurno.TabStop = False
        Me.grpDatosTurno.Text = "1. Selección de Turno y Cancha"
        '
        'lblPrecioInfo
        '
        Me.lblPrecioInfo.AutoSize = True
        Me.lblPrecioInfo.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPrecioInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.lblPrecioInfo.Location = New System.Drawing.Point(16, 168)
        Me.lblPrecioInfo.Name = "lblPrecioInfo"
        Me.lblPrecioInfo.Size = New System.Drawing.Size(107, 15)
        Me.lblPrecioInfo.TabIndex = 7
        Me.lblPrecioInfo.Text = "Precio: $0.00 / hora"
        '
        'cboTurnos
        '
        Me.cboTurnos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTurnos.FormattingEnabled = True
        Me.cboTurnos.Location = New System.Drawing.Point(19, 137)
        Me.cboTurnos.Name = "cboTurnos"
        Me.cboTurnos.Size = New System.Drawing.Size(383, 23)
        Me.cboTurnos.TabIndex = 6
        '
        'lblTurno
        '
        Me.lblTurno.AutoSize = True
        Me.lblTurno.Location = New System.Drawing.Point(16, 119)
        Me.lblTurno.Name = "lblTurno"
        Me.lblTurno.Size = New System.Drawing.Size(109, 15)
        Me.lblTurno.TabIndex = 5
        Me.lblTurno.Text = "Horarios Disponibles:"
        '
        'cmdBuscarTurnos
        '
        Me.cmdBuscarTurnos.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.cmdBuscarTurnos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdBuscarTurnos.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold)
        Me.cmdBuscarTurnos.ForeColor = System.Drawing.Color.White
        Me.cmdBuscarTurnos.Location = New System.Drawing.Point(232, 85)
        Me.cmdBuscarTurnos.Name = "cmdBuscarTurnos"
        Me.cmdBuscarTurnos.Size = New System.Drawing.Size(170, 26)
        Me.cmdBuscarTurnos.TabIndex = 4
        Me.cmdBuscarTurnos.Text = "Consultar Disponibilidad"
        Me.cmdBuscarTurnos.UseVisualStyleBackColor = False
        '
        'dtpFecha
        '
        Me.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFecha.Location = New System.Drawing.Point(19, 87)
        Me.dtpFecha.Name = "dtpFecha"
        Me.dtpFecha.Size = New System.Drawing.Size(195, 23)
        Me.dtpFecha.TabIndex = 3
        '
        'lblFecha
        '
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Location = New System.Drawing.Point(16, 69)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(100, 15)
        Me.lblFecha.TabIndex = 2
        Me.lblFecha.Text = "Fecha de Reserva:"
        '
        'cboCancha
        '
        Me.cboCancha.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCancha.FormattingEnabled = True
        Me.cboCancha.Location = New System.Drawing.Point(19, 39)
        Me.cboCancha.Name = "cboCancha"
        Me.cboCancha.Size = New System.Drawing.Size(383, 23)
        Me.cboCancha.TabIndex = 1
        '
        'lblCancha
        '
        Me.lblCancha.AutoSize = True
        Me.lblCancha.Location = New System.Drawing.Point(16, 21)
        Me.lblCancha.Name = "lblCancha"
        Me.lblCancha.Size = New System.Drawing.Size(50, 15)
        Me.lblCancha.TabIndex = 0
        Me.lblCancha.Text = "Cancha:"
        '
        'grpDatosCliente
        '
        Me.grpDatosCliente.Controls.Add(Me.txtTelefono)
        Me.grpDatosCliente.Controls.Add(Me.lblTelefono)
        Me.grpDatosCliente.Controls.Add(Me.txtCliente)
        Me.grpDatosCliente.Controls.Add(Me.lblCliente)
        Me.grpDatosCliente.Location = New System.Drawing.Point(18, 275)
        Me.grpDatosCliente.Name = "grpDatosCliente"
        Me.grpDatosCliente.Size = New System.Drawing.Size(422, 125)
        Me.grpDatosCliente.TabIndex = 2
        Me.grpDatosCliente.TabStop = False
        Me.grpDatosCliente.Text = "2. Datos del Cliente"
        '
        'txtTelefono
        '
        Me.txtTelefono.Location = New System.Drawing.Point(19, 88)
        Me.txtTelefono.MaxLength = 50
        Me.txtTelefono.Name = "txtTelefono"
        Me.txtTelefono.Size = New System.Drawing.Size(383, 23)
        Me.txtTelefono.TabIndex = 3
        '
        'lblTelefono
        '
        Me.lblTelefono.AutoSize = True
        Me.lblTelefono.Location = New System.Drawing.Point(16, 70)
        Me.lblTelefono.Name = "lblTelefono"
        Me.lblTelefono.Size = New System.Drawing.Size(117, 15)
        Me.lblTelefono.TabIndex = 2
        Me.lblTelefono.Text = "Teléfono de Contacto:"
        '
        'txtCliente
        '
        Me.txtCliente.Location = New System.Drawing.Point(19, 40)
        Me.txtCliente.MaxLength = 150
        Me.txtCliente.Name = "txtCliente"
        Me.txtCliente.Size = New System.Drawing.Size(383, 23)
        Me.txtCliente.TabIndex = 1
        '
        'lblCliente
        '
        Me.lblCliente.AutoSize = True
        Me.lblCliente.Location = New System.Drawing.Point(16, 22)
        Me.lblCliente.Name = "lblCliente"
        Me.lblCliente.Size = New System.Drawing.Size(155, 15)
        Me.lblCliente.TabIndex = 0
        Me.lblCliente.Text = "Nombre y Apellido Cliente:"
        '
        'cmdGuardar
        '
        Me.cmdGuardar.BackColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.cmdGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdGuardar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cmdGuardar.ForeColor = System.Drawing.Color.White
        Me.cmdGuardar.Location = New System.Drawing.Point(219, 415)
        Me.cmdGuardar.Name = "cmdGuardar"
        Me.cmdGuardar.Size = New System.Drawing.Size(115, 34)
        Me.cmdGuardar.TabIndex = 3
        Me.cmdGuardar.Text = "Crear Reserva"
        Me.cmdGuardar.UseVisualStyleBackColor = False
        '
        'cmdCancelar
        '
        Me.cmdCancelar.BackColor = System.Drawing.Color.FromArgb(CType(CType(149, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.cmdCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.cmdCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdCancelar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmdCancelar.ForeColor = System.Drawing.Color.White
        Me.cmdCancelar.Location = New System.Drawing.Point(340, 415)
        Me.cmdCancelar.Name = "cmdCancelar"
        Me.cmdCancelar.Size = New System.Drawing.Size(100, 34)
        Me.cmdCancelar.TabIndex = 4
        Me.cmdCancelar.Text = "Cancelar"
        Me.cmdCancelar.UseVisualStyleBackColor = False
        '
        'erpReserva
        '
        Me.erpReserva.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.erpReserva.ContainerControl = Me
        '
        'frmNuevaReserva
        '
        Me.AcceptButton = Me.cmdGuardar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.CancelButton = Me.cmdCancelar
        Me.ClientSize = New System.Drawing.Size(460, 465)
        Me.Controls.Add(Me.cmdCancelar)
        Me.Controls.Add(Me.cmdGuardar)
        Me.Controls.Add(Me.grpDatosCliente)
        Me.Controls.Add(Me.grpDatosTurno)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmNuevaReserva"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Registrar Nueva Reserva"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.grpDatosTurno.ResumeLayout(False)
        Me.grpDatosTurno.PerformLayout()
        Me.grpDatosCliente.ResumeLayout(False)
        Me.grpDatosCliente.PerformLayout()
        CType(Me.erpReserva, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
End Class
