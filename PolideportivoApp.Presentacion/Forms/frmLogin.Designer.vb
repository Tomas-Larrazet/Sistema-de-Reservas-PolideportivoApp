<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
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
    Friend WithEvents grpCredenciales As System.Windows.Forms.GroupBox
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox
    Friend WithEvents lblContrasena As System.Windows.Forms.Label
    Friend WithEvents txtContrasena As System.Windows.Forms.TextBox
    Friend WithEvents chkVerContrasena As System.Windows.Forms.CheckBox
    Friend WithEvents lnkRecuperarClave As System.Windows.Forms.LinkLabel
    Friend WithEvents cmdIngresar As System.Windows.Forms.Button
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents erpLogin As System.Windows.Forms.ErrorProvider

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblSubtituloHeader = New System.Windows.Forms.Label()
        Me.lblTituloHeader = New System.Windows.Forms.Label()
        Me.grpCredenciales = New System.Windows.Forms.GroupBox()
        Me.chkVerContrasena = New System.Windows.Forms.CheckBox()
        Me.lnkRecuperarClave = New System.Windows.Forms.LinkLabel()
        Me.txtContrasena = New System.Windows.Forms.TextBox()
        Me.lblContrasena = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.cmdIngresar = New System.Windows.Forms.Button()
        Me.cmdCancelar = New System.Windows.Forms.Button()
        Me.erpLogin = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlHeader.SuspendLayout()
        Me.grpCredenciales.SuspendLayout()
        CType(Me.erpLogin, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblSubtituloHeader)
        Me.pnlHeader.Controls.Add(Me.lblTituloHeader)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(420, 85)
        Me.pnlHeader.TabIndex = 0
        '
        'lblSubtituloHeader
        '
        Me.lblSubtituloHeader.AutoSize = True
        Me.lblSubtituloHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubtituloHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblSubtituloHeader.Location = New System.Drawing.Point(25, 48)
        Me.lblSubtituloHeader.Name = "lblSubtituloHeader"
        Me.lblSubtituloHeader.Size = New System.Drawing.Size(225, 15)
        Me.lblSubtituloHeader.TabIndex = 1
        Me.lblSubtituloHeader.Text = "Sistema de Gestión y Control de Reservas"
        '
        'lblTituloHeader
        '
        Me.lblTituloHeader.AutoSize = True
        Me.lblTituloHeader.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloHeader.ForeColor = System.Drawing.Color.White
        Me.lblTituloHeader.Location = New System.Drawing.Point(23, 15)
        Me.lblTituloHeader.Name = "lblTituloHeader"
        Me.lblTituloHeader.Size = New System.Drawing.Size(188, 30)
        Me.lblTituloHeader.TabIndex = 0
        Me.lblTituloHeader.Text = "POLIDEPORTIVO"
        '
        'grpCredenciales
        '
        Me.grpCredenciales.Controls.Add(Me.lnkRecuperarClave)
        Me.grpCredenciales.Controls.Add(Me.chkVerContrasena)
        Me.grpCredenciales.Controls.Add(Me.txtContrasena)
        Me.grpCredenciales.Controls.Add(Me.lblContrasena)
        Me.grpCredenciales.Controls.Add(Me.txtEmail)
        Me.grpCredenciales.Controls.Add(Me.lblEmail)
        Me.grpCredenciales.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpCredenciales.Location = New System.Drawing.Point(25, 100)
        Me.grpCredenciales.Name = "grpCredenciales"
        Me.grpCredenciales.Size = New System.Drawing.Size(370, 180)
        Me.grpCredenciales.TabIndex = 1
        Me.grpCredenciales.TabStop = False
        Me.grpCredenciales.Text = " Iniciar Sesión "
        '
        'lnkRecuperarClave
        '
        Me.lnkRecuperarClave.AutoSize = True
        Me.lnkRecuperarClave.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lnkRecuperarClave.Location = New System.Drawing.Point(215, 146)
        Me.lnkRecuperarClave.Name = "lnkRecuperarClave"
        Me.lnkRecuperarClave.Size = New System.Drawing.Size(125, 13)
        Me.lnkRecuperarClave.TabIndex = 5
        Me.lnkRecuperarClave.TabStop = True
        Me.lnkRecuperarClave.Text = "¿Olvidó su contraseña?"
        '
        'chkVerContrasena
        '
        Me.chkVerContrasena.AutoSize = True
        Me.chkVerContrasena.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chkVerContrasena.Location = New System.Drawing.Point(25, 145)
        Me.chkVerContrasena.Name = "chkVerContrasena"
        Me.chkVerContrasena.Size = New System.Drawing.Size(126, 19)
        Me.chkVerContrasena.TabIndex = 4
        Me.chkVerContrasena.Text = "Mostrar contraseña"
        Me.chkVerContrasena.UseVisualStyleBackColor = True
        '
        'txtContrasena
        '
        Me.txtContrasena.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtContrasena.Location = New System.Drawing.Point(25, 114)
        Me.txtContrasena.Name = "txtContrasena"
        Me.txtContrasena.Size = New System.Drawing.Size(315, 25)
        Me.txtContrasena.TabIndex = 3
        Me.txtContrasena.UseSystemPasswordChar = True
        '
        'lblContrasena
        '
        Me.lblContrasena.AutoSize = True
        Me.lblContrasena.Location = New System.Drawing.Point(22, 94)
        Me.lblContrasena.Name = "lblContrasena"
        Me.lblContrasena.Size = New System.Drawing.Size(77, 17)
        Me.lblContrasena.TabIndex = 2
        Me.lblContrasena.Text = "Contraseña:"
        '
        'txtEmail
        '
        Me.txtEmail.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtEmail.Location = New System.Drawing.Point(25, 54)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(315, 25)
        Me.txtEmail.TabIndex = 1
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(22, 34)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(120, 17)
        Me.lblEmail.TabIndex = 0
        Me.lblEmail.Text = "Correo Electrónico:"
        '
        'cmdIngresar
        '
        Me.cmdIngresar.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.cmdIngresar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdIngresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdIngresar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.cmdIngresar.ForeColor = System.Drawing.Color.White
        Me.cmdIngresar.Location = New System.Drawing.Point(205, 295)
        Me.cmdIngresar.Name = "cmdIngresar"
        Me.cmdIngresar.Size = New System.Drawing.Size(190, 38)
        Me.cmdIngresar.TabIndex = 2
        Me.cmdIngresar.Text = "&Ingresar al Sistema"
        Me.cmdIngresar.UseVisualStyleBackColor = False
        '
        'cmdCancelar
        '
        Me.cmdCancelar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.cmdCancelar.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmdCancelar.Location = New System.Drawing.Point(25, 295)
        Me.cmdCancelar.Name = "cmdCancelar"
        Me.cmdCancelar.Size = New System.Drawing.Size(130, 38)
        Me.cmdCancelar.TabIndex = 3
        Me.cmdCancelar.Text = "&Salir"
        Me.cmdCancelar.UseVisualStyleBackColor = True
        '
        'erpLogin
        '
        Me.erpLogin.ContainerControl = Me
        '
        'frmLogin
        '
        Me.AcceptButton = Me.cmdIngresar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.CancelButton = Me.cmdCancelar
        Me.ClientSize = New System.Drawing.Size(420, 355)
        Me.Controls.Add(Me.cmdCancelar)
        Me.Controls.Add(Me.cmdIngresar)
        Me.Controls.Add(Me.grpCredenciales)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Acceso al Sistema - Polideportivo"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.grpCredenciales.ResumeLayout(False)
        Me.grpCredenciales.PerformLayout()
        CType(Me.erpLogin, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
End Class
