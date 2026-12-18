<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRecuperarClave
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
    Friend WithEvents grpPaso1 As System.Windows.Forms.GroupBox
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox
    Friend WithEvents cmdBuscarEmail As System.Windows.Forms.Button
    Friend WithEvents grpPaso2 As System.Windows.Forms.GroupBox
    Friend WithEvents lblNombreUsuario As System.Windows.Forms.Label
    Friend WithEvents lblPregunta As System.Windows.Forms.Label
    Friend WithEvents txtPregunta As System.Windows.Forms.TextBox
    Friend WithEvents lblRespuesta As System.Windows.Forms.Label
    Friend WithEvents txtRespuesta As System.Windows.Forms.TextBox
    Friend WithEvents lblNuevaClave As System.Windows.Forms.Label
    Friend WithEvents txtNuevaClave As System.Windows.Forms.TextBox
    Friend WithEvents lblConfirmarClave As System.Windows.Forms.Label
    Friend WithEvents txtConfirmarClave As System.Windows.Forms.TextBox
    Friend WithEvents cmdRestablecer As System.Windows.Forms.Button
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblSubtitulo = New System.Windows.Forms.Label()
        Me.lblTituloHeader = New System.Windows.Forms.Label()
        Me.grpPaso1 = New System.Windows.Forms.GroupBox()
        Me.cmdBuscarEmail = New System.Windows.Forms.Button()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.grpPaso2 = New System.Windows.Forms.GroupBox()
        Me.cmdRestablecer = New System.Windows.Forms.Button()
        Me.cmdCancelar = New System.Windows.Forms.Button()
        Me.txtConfirmarClave = New System.Windows.Forms.TextBox()
        Me.lblConfirmarClave = New System.Windows.Forms.Label()
        Me.txtNuevaClave = New System.Windows.Forms.TextBox()
        Me.lblNuevaClave = New System.Windows.Forms.Label()
        Me.txtRespuesta = New System.Windows.Forms.TextBox()
        Me.lblRespuesta = New System.Windows.Forms.Label()
        Me.txtPregunta = New System.Windows.Forms.TextBox()
        Me.lblPregunta = New System.Windows.Forms.Label()
        Me.lblNombreUsuario = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.grpPaso1.SuspendLayout()
        Me.grpPaso2.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblSubtitulo)
        Me.pnlHeader.Controls.Add(Me.lblTituloHeader)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(460, 65)
        Me.pnlHeader.TabIndex = 0
        '
        'lblSubtitulo
        '
        Me.lblSubtitulo.AutoSize = True
        Me.lblSubtitulo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.lblSubtitulo.Location = New System.Drawing.Point(15, 38)
        Me.lblSubtitulo.Name = "lblSubtitulo"
        Me.lblSubtitulo.Size = New System.Drawing.Size(332, 15)
        Me.lblSubtitulo.TabIndex = 1
        Me.lblSubtitulo.Text = "Recuperación mediante pregunta secreta de seguridad"
        '
        'lblTituloHeader
        '
        Me.lblTituloHeader.AutoSize = True
        Me.lblTituloHeader.Font = New System.Drawing.Font("Segoe UI Semibold", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloHeader.ForeColor = System.Drawing.Color.White
        Me.lblTituloHeader.Location = New System.Drawing.Point(14, 11)
        Me.lblTituloHeader.Name = "lblTituloHeader"
        Me.lblTituloHeader.Size = New System.Drawing.Size(201, 25)
        Me.lblTituloHeader.TabIndex = 0
        Me.lblTituloHeader.Text = "Recuperar Contraseña"
        '
        'grpPaso1
        '
        Me.grpPaso1.Controls.Add(Me.cmdBuscarEmail)
        Me.grpPaso1.Controls.Add(Me.txtEmail)
        Me.grpPaso1.Controls.Add(Me.lblEmail)
        Me.grpPaso1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpPaso1.Location = New System.Drawing.Point(18, 77)
        Me.grpPaso1.Name = "grpPaso1"
        Me.grpPaso1.Size = New System.Drawing.Size(425, 78)
        Me.grpPaso1.TabIndex = 1
        Me.grpPaso1.TabStop = False
        Me.grpPaso1.Text = "Paso 1: Ingrese su correo electrónico"
        '
        'cmdBuscarEmail
        '
        Me.cmdBuscarEmail.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.cmdBuscarEmail.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdBuscarEmail.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdBuscarEmail.ForeColor = System.Drawing.Color.White
        Me.cmdBuscarEmail.Location = New System.Drawing.Point(323, 31)
        Me.cmdBuscarEmail.Name = "cmdBuscarEmail"
        Me.cmdBuscarEmail.Size = New System.Drawing.Size(87, 28)
        Me.cmdBuscarEmail.TabIndex = 2
        Me.cmdBuscarEmail.Text = "Buscar"
        Me.cmdBuscarEmail.UseVisualStyleBackColor = False
        '
        'txtEmail
        '
        Me.txtEmail.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmail.Location = New System.Drawing.Point(16, 34)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(301, 23)
        Me.txtEmail.TabIndex = 1
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmail.Location = New System.Drawing.Point(14, 18)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(105, 13)
        Me.lblEmail.TabIndex = 0
        Me.lblEmail.Text = "Correo Electrónico:"
        '
        'grpPaso2
        '
        Me.grpPaso2.Controls.Add(Me.cmdRestablecer)
        Me.grpPaso2.Controls.Add(Me.cmdCancelar)
        Me.grpPaso2.Controls.Add(Me.txtConfirmarClave)
        Me.grpPaso2.Controls.Add(Me.lblConfirmarClave)
        Me.grpPaso2.Controls.Add(Me.txtNuevaClave)
        Me.grpPaso2.Controls.Add(Me.lblNuevaClave)
        Me.grpPaso2.Controls.Add(Me.txtRespuesta)
        Me.grpPaso2.Controls.Add(Me.lblRespuesta)
        Me.grpPaso2.Controls.Add(Me.txtPregunta)
        Me.grpPaso2.Controls.Add(Me.lblPregunta)
        Me.grpPaso2.Controls.Add(Me.lblNombreUsuario)
        Me.grpPaso2.Enabled = False
        Me.grpPaso2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpPaso2.Location = New System.Drawing.Point(18, 163)
        Me.grpPaso2.Name = "grpPaso2"
        Me.grpPaso2.Size = New System.Drawing.Size(425, 275)
        Me.grpPaso2.TabIndex = 2
        Me.grpPaso2.TabStop = False
        Me.grpPaso2.Text = "Paso 2: Responder pregunta y nueva contraseña"
        '
        'cmdRestablecer
        '
        Me.cmdRestablecer.BackColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.cmdRestablecer.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdRestablecer.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdRestablecer.ForeColor = System.Drawing.Color.White
        Me.cmdRestablecer.Location = New System.Drawing.Point(176, 227)
        Me.cmdRestablecer.Name = "cmdRestablecer"
        Me.cmdRestablecer.Size = New System.Drawing.Size(141, 34)
        Me.cmdRestablecer.TabIndex = 9
        Me.cmdRestablecer.Text = "Restablecer Clave"
        Me.cmdRestablecer.UseVisualStyleBackColor = False
        '
        'cmdCancelar
        '
        Me.cmdCancelar.BackColor = System.Drawing.Color.FromArgb(CType(CType(149, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.cmdCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdCancelar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdCancelar.ForeColor = System.Drawing.Color.White
        Me.cmdCancelar.Location = New System.Drawing.Point(323, 227)
        Me.cmdCancelar.Name = "cmdCancelar"
        Me.cmdCancelar.Size = New System.Drawing.Size(87, 34)
        Me.cmdCancelar.TabIndex = 10
        Me.cmdCancelar.Text = "Cerrar"
        Me.cmdCancelar.UseVisualStyleBackColor = False
        '
        'txtConfirmarClave
        '
        Me.txtConfirmarClave.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfirmarClave.Location = New System.Drawing.Point(219, 187)
        Me.txtConfirmarClave.Name = "txtConfirmarClave"
        Me.txtConfirmarClave.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.txtConfirmarClave.Size = New System.Drawing.Size(191, 23)
        Me.txtConfirmarClave.TabIndex = 8
        '
        'lblConfirmarClave
        '
        Me.lblConfirmarClave.AutoSize = True
        Me.lblConfirmarClave.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblConfirmarClave.Location = New System.Drawing.Point(216, 171)
        Me.lblConfirmarClave.Name = "lblConfirmarClave"
        Me.lblConfirmarClave.Size = New System.Drawing.Size(121, 13)
        Me.lblConfirmarClave.TabIndex = 7
        Me.lblConfirmarClave.Text = "Confirmar Contraseña:"
        '
        'txtNuevaClave
        '
        Me.txtNuevaClave.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNuevaClave.Location = New System.Drawing.Point(17, 187)
        Me.txtNuevaClave.Name = "txtNuevaClave"
        Me.txtNuevaClave.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.txtNuevaClave.Size = New System.Drawing.Size(188, 23)
        Me.txtNuevaClave.TabIndex = 6
        '
        'lblNuevaClave
        '
        Me.lblNuevaClave.AutoSize = True
        Me.lblNuevaClave.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNuevaClave.Location = New System.Drawing.Point(14, 171)
        Me.lblNuevaClave.Name = "lblNuevaClave"
        Me.lblNuevaClave.Size = New System.Drawing.Size(104, 13)
        Me.lblNuevaClave.TabIndex = 5
        Me.lblNuevaClave.Text = "Nueva Contraseña:"
        '
        'txtRespuesta
        '
        Me.txtRespuesta.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRespuesta.Location = New System.Drawing.Point(17, 137)
        Me.txtRespuesta.Name = "txtRespuesta"
        Me.txtRespuesta.Size = New System.Drawing.Size(393, 23)
        Me.txtRespuesta.TabIndex = 4
        '
        'lblRespuesta
        '
        Me.lblRespuesta.AutoSize = True
        Me.lblRespuesta.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRespuesta.Location = New System.Drawing.Point(14, 121)
        Me.lblRespuesta.Name = "lblRespuesta"
        Me.lblRespuesta.Size = New System.Drawing.Size(126, 13)
        Me.lblRespuesta.TabIndex = 3
        Me.lblRespuesta.Text = "Tu Respuesta Secreta:"
        '
        'txtPregunta
        '
        Me.txtPregunta.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.txtPregunta.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPregunta.Location = New System.Drawing.Point(17, 89)
        Me.txtPregunta.Name = "txtPregunta"
        Me.txtPregunta.ReadOnly = True
        Me.txtPregunta.Size = New System.Drawing.Size(393, 23)
        Me.txtPregunta.TabIndex = 2
        '
        'lblPregunta
        '
        Me.lblPregunta.AutoSize = True
        Me.lblPregunta.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPregunta.Location = New System.Drawing.Point(14, 73)
        Me.lblPregunta.Name = "lblPregunta"
        Me.lblPregunta.Size = New System.Drawing.Size(127, 13)
        Me.lblPregunta.TabIndex = 1
        Me.lblPregunta.Text = "Pregunta de Seguridad:"
        '
        'lblNombreUsuario
        '
        Me.lblNombreUsuario.AutoSize = True
        Me.lblNombreUsuario.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNombreUsuario.ForeColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblNombreUsuario.Location = New System.Drawing.Point(14, 34)
        Me.lblNombreUsuario.Name = "lblNombreUsuario"
        Me.lblNombreUsuario.Size = New System.Drawing.Size(65, 17)
        Me.lblNombreUsuario.TabIndex = 0
        Me.lblNombreUsuario.Text = "Usuario: -"
        '
        'frmRecuperarClave
        '
        Me.AcceptButton = Me.cmdBuscarEmail
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(460, 452)
        Me.Controls.Add(Me.grpPaso2)
        Me.Controls.Add(Me.grpPaso1)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmRecuperarClave"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Recuperar Contraseña"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.grpPaso1.ResumeLayout(False)
        Me.grpPaso1.PerformLayout()
        Me.grpPaso2.ResumeLayout(False)
        Me.grpPaso2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
End Class
