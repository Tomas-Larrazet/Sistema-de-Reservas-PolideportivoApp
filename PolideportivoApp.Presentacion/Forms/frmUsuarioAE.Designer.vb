<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUsuarioAE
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
    Friend WithEvents grpDatosPersonales As System.Windows.Forms.GroupBox
    Friend WithEvents lblDni As System.Windows.Forms.Label
    Friend WithEvents txtDni As System.Windows.Forms.TextBox
    Friend WithEvents lblNombre As System.Windows.Forms.Label
    Friend WithEvents txtNombre As System.Windows.Forms.TextBox
    Friend WithEvents lblApellido As System.Windows.Forms.Label
    Friend WithEvents txtApellido As System.Windows.Forms.TextBox
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox
    Friend WithEvents lblTelefono As System.Windows.Forms.Label
    Friend WithEvents txtTelefono As System.Windows.Forms.TextBox
    Friend WithEvents grpSeguridad As System.Windows.Forms.GroupBox
    Friend WithEvents lblRol As System.Windows.Forms.Label
    Friend WithEvents cboRol As System.Windows.Forms.ComboBox
    Friend WithEvents chkCambiarContrasena As System.Windows.Forms.CheckBox
    Friend WithEvents lblContrasena As System.Windows.Forms.Label
    Friend WithEvents txtContrasena As System.Windows.Forms.TextBox
    Friend WithEvents lblConfirmarContrasena As System.Windows.Forms.Label
    Friend WithEvents txtConfirmarContrasena As System.Windows.Forms.TextBox
    Friend WithEvents chkMostrarClave As System.Windows.Forms.CheckBox
    Friend WithEvents lblPregunta As System.Windows.Forms.Label
    Friend WithEvents cboPreguntaSeguridad As System.Windows.Forms.ComboBox
    Friend WithEvents lblRespuesta As System.Windows.Forms.Label
    Friend WithEvents txtRespuestaSeguridad As System.Windows.Forms.TextBox
    Friend WithEvents chkActivo As System.Windows.Forms.CheckBox
    Friend WithEvents pnlAcciones As System.Windows.Forms.Panel
    Friend WithEvents cmdGuardar As System.Windows.Forms.Button
    Friend WithEvents cmdCancelar As System.Windows.Forms.Button
    Friend WithEvents erpValidaciones As System.Windows.Forms.ErrorProvider

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblDescripcionHeader = New System.Windows.Forms.Label()
        Me.lblTituloHeader = New System.Windows.Forms.Label()
        Me.grpDatosPersonales = New System.Windows.Forms.GroupBox()
        Me.txtDni = New System.Windows.Forms.TextBox()
        Me.lblDni = New System.Windows.Forms.Label()
        Me.txtTelefono = New System.Windows.Forms.TextBox()
        Me.lblTelefono = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtApellido = New System.Windows.Forms.TextBox()
        Me.lblApellido = New System.Windows.Forms.Label()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.lblNombre = New System.Windows.Forms.Label()
        Me.grpSeguridad = New System.Windows.Forms.GroupBox()
        Me.chkActivo = New System.Windows.Forms.CheckBox()
        Me.txtRespuestaSeguridad = New System.Windows.Forms.TextBox()
        Me.lblRespuesta = New System.Windows.Forms.Label()
        Me.cboPreguntaSeguridad = New System.Windows.Forms.ComboBox()
        Me.lblPregunta = New System.Windows.Forms.Label()
        Me.chkMostrarClave = New System.Windows.Forms.CheckBox()
        Me.txtConfirmarContrasena = New System.Windows.Forms.TextBox()
        Me.lblConfirmarContrasena = New System.Windows.Forms.Label()
        Me.txtContrasena = New System.Windows.Forms.TextBox()
        Me.lblContrasena = New System.Windows.Forms.Label()
        Me.chkCambiarContrasena = New System.Windows.Forms.CheckBox()
        Me.cboRol = New System.Windows.Forms.ComboBox()
        Me.lblRol = New System.Windows.Forms.Label()
        Me.pnlAcciones = New System.Windows.Forms.Panel()
        Me.cmdCancelar = New System.Windows.Forms.Button()
        Me.cmdGuardar = New System.Windows.Forms.Button()
        Me.erpValidaciones = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pnlHeader.SuspendLayout()
        Me.grpDatosPersonales.SuspendLayout()
        Me.grpSeguridad.SuspendLayout()
        Me.pnlAcciones.SuspendLayout()
        CType(Me.erpValidaciones, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.pnlHeader.Size = New System.Drawing.Size(634, 65)
        Me.pnlHeader.TabIndex = 0
        '
        'lblDescripcionHeader
        '
        Me.lblDescripcionHeader.AutoSize = True
        Me.lblDescripcionHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.lblDescripcionHeader.Location = New System.Drawing.Point(22, 38)
        Me.lblDescripcionHeader.Name = "lblDescripcionHeader"
        Me.lblDescripcionHeader.Size = New System.Drawing.Size(370, 15)
        Me.lblDescripcionHeader.TabIndex = 1
        Me.lblDescripcionHeader.Text = "Complete todos los campos requeridos marcados con asterisco (*)."
        '
        'lblTituloHeader
        '
        Me.lblTituloHeader.AutoSize = True
        Me.lblTituloHeader.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTituloHeader.ForeColor = System.Drawing.Color.White
        Me.lblTituloHeader.Location = New System.Drawing.Point(20, 10)
        Me.lblTituloHeader.Name = "lblTituloHeader"
        Me.lblTituloHeader.Size = New System.Drawing.Size(225, 25)
        Me.lblTituloHeader.TabIndex = 0
        Me.lblTituloHeader.Text = "DATOS DEL USUARIO"
        '
        'grpDatosPersonales
        '
        Me.grpDatosPersonales.Controls.Add(Me.txtDni)
        Me.grpDatosPersonales.Controls.Add(Me.lblDni)
        Me.grpDatosPersonales.Controls.Add(Me.txtTelefono)
        Me.grpDatosPersonales.Controls.Add(Me.lblTelefono)
        Me.grpDatosPersonales.Controls.Add(Me.txtEmail)
        Me.grpDatosPersonales.Controls.Add(Me.lblEmail)
        Me.grpDatosPersonales.Controls.Add(Me.txtApellido)
        Me.grpDatosPersonales.Controls.Add(Me.lblApellido)
        Me.grpDatosPersonales.Controls.Add(Me.txtNombre)
        Me.grpDatosPersonales.Controls.Add(Me.lblNombre)
        Me.grpDatosPersonales.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpDatosPersonales.Location = New System.Drawing.Point(20, 75)
        Me.grpDatosPersonales.Name = "grpDatosPersonales"
        Me.grpDatosPersonales.Size = New System.Drawing.Size(590, 200)
        Me.grpDatosPersonales.TabIndex = 1
        Me.grpDatosPersonales.TabStop = False
        Me.grpDatosPersonales.Text = " Información Personal "
        '
        'txtDni
        '
        Me.txtDni.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtDni.Location = New System.Drawing.Point(20, 45)
        Me.txtDni.MaxLength = 20
        Me.txtDni.Name = "txtDni"
        Me.txtDni.Size = New System.Drawing.Size(255, 24)
        Me.txtDni.TabIndex = 1
        '
        'lblDni
        '
        Me.lblDni.AutoSize = True
        Me.lblDni.Location = New System.Drawing.Point(17, 25)
        Me.lblDni.Name = "lblDni"
        Me.lblDni.Size = New System.Drawing.Size(43, 17)
        Me.lblDni.TabIndex = 0
        Me.lblDni.Text = "DNI: *"
        '
        'txtNombre
        '
        Me.txtNombre.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtNombre.Location = New System.Drawing.Point(305, 45)
        Me.txtNombre.MaxLength = 100
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.Size = New System.Drawing.Size(255, 24)
        Me.txtNombre.TabIndex = 3
        '
        'lblNombre
        '
        Me.lblNombre.AutoSize = True
        Me.lblNombre.Location = New System.Drawing.Point(302, 25)
        Me.lblNombre.Name = "lblNombre"
        Me.lblNombre.Size = New System.Drawing.Size(73, 17)
        Me.lblNombre.TabIndex = 2
        Me.lblNombre.Text = "Nombre: *"
        '
        'txtApellido
        '
        Me.txtApellido.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtApellido.Location = New System.Drawing.Point(20, 100)
        Me.txtApellido.MaxLength = 100
        Me.txtApellido.Name = "txtApellido"
        Me.txtApellido.Size = New System.Drawing.Size(255, 24)
        Me.txtApellido.TabIndex = 5
        '
        'lblApellido
        '
        Me.lblApellido.AutoSize = True
        Me.lblApellido.Location = New System.Drawing.Point(17, 80)
        Me.lblApellido.Name = "lblApellido"
        Me.lblApellido.Size = New System.Drawing.Size(72, 17)
        Me.lblApellido.TabIndex = 4
        Me.lblApellido.Text = "Apellido: *"
        '
        'txtEmail
        '
        Me.txtEmail.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtEmail.Location = New System.Drawing.Point(305, 100)
        Me.txtEmail.MaxLength = 150
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(255, 24)
        Me.txtEmail.TabIndex = 7
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Location = New System.Drawing.Point(302, 80)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(133, 17)
        Me.lblEmail.TabIndex = 6
        Me.lblEmail.Text = "Correo Electrónico: *"
        '
        'txtTelefono
        '
        Me.txtTelefono.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtTelefono.Location = New System.Drawing.Point(20, 155)
        Me.txtTelefono.MaxLength = 50
        Me.txtTelefono.Name = "txtTelefono"
        Me.txtTelefono.Size = New System.Drawing.Size(255, 24)
        Me.txtTelefono.TabIndex = 9
        '
        'lblTelefono
        '
        Me.lblTelefono.AutoSize = True
        Me.lblTelefono.Location = New System.Drawing.Point(17, 135)
        Me.lblTelefono.Name = "lblTelefono"
        Me.lblTelefono.Size = New System.Drawing.Size(61, 17)
        Me.lblTelefono.TabIndex = 8
        Me.lblTelefono.Text = "Teléfono:"
        '
        'grpSeguridad
        '
        Me.grpSeguridad.Controls.Add(Me.chkActivo)
        Me.grpSeguridad.Controls.Add(Me.txtRespuestaSeguridad)
        Me.grpSeguridad.Controls.Add(Me.lblRespuesta)
        Me.grpSeguridad.Controls.Add(Me.cboPreguntaSeguridad)
        Me.grpSeguridad.Controls.Add(Me.lblPregunta)
        Me.grpSeguridad.Controls.Add(Me.chkMostrarClave)
        Me.grpSeguridad.Controls.Add(Me.txtConfirmarContrasena)
        Me.grpSeguridad.Controls.Add(Me.lblConfirmarContrasena)
        Me.grpSeguridad.Controls.Add(Me.txtContrasena)
        Me.grpSeguridad.Controls.Add(Me.lblContrasena)
        Me.grpSeguridad.Controls.Add(Me.chkCambiarContrasena)
        Me.grpSeguridad.Controls.Add(Me.cboRol)
        Me.grpSeguridad.Controls.Add(Me.lblRol)
        Me.grpSeguridad.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpSeguridad.Location = New System.Drawing.Point(20, 285)
        Me.grpSeguridad.Name = "grpSeguridad"
        Me.grpSeguridad.Size = New System.Drawing.Size(590, 275)
        Me.grpSeguridad.TabIndex = 2
        Me.grpSeguridad.TabStop = False
        Me.grpSeguridad.Text = " Seguridad y Accesos "
        '
        'chkActivo
        '
        Me.chkActivo.AutoSize = True
        Me.chkActivo.Checked = True
        Me.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkActivo.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.chkActivo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.chkActivo.Location = New System.Drawing.Point(305, 48)
        Me.chkActivo.Name = "chkActivo"
        Me.chkActivo.Size = New System.Drawing.Size(126, 21)
        Me.chkActivo.TabIndex = 12
        Me.chkActivo.Text = "Usuario Activo"
        Me.chkActivo.UseVisualStyleBackColor = True
        '
        'txtRespuestaSeguridad
        '
        Me.txtRespuestaSeguridad.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtRespuestaSeguridad.Location = New System.Drawing.Point(305, 228)
        Me.txtRespuestaSeguridad.MaxLength = 255
        Me.txtRespuestaSeguridad.Name = "txtRespuestaSeguridad"
        Me.txtRespuestaSeguridad.Size = New System.Drawing.Size(255, 24)
        Me.txtRespuestaSeguridad.TabIndex = 11
        '
        'lblRespuesta
        '
        Me.lblRespuesta.AutoSize = True
        Me.lblRespuesta.Location = New System.Drawing.Point(302, 208)
        Me.lblRespuesta.Name = "lblRespuesta"
        Me.lblRespuesta.Size = New System.Drawing.Size(155, 17)
        Me.lblRespuesta.TabIndex = 10
        Me.lblRespuesta.Text = "Respuesta de Seguridad: *"
        '
        'cboPreguntaSeguridad
        '
        Me.cboPreguntaSeguridad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPreguntaSeguridad.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cboPreguntaSeguridad.FormattingEnabled = True
        Me.cboPreguntaSeguridad.Items.AddRange(New Object() {"¿Cuál es el nombre de tu primera mascota?", "¿En qué ciudad naciste?", "¿Cuál es tu comida favorita?", "¿Nombre de tu escuela primaria?", "¿Marca de tu primer auto?"})
        Me.cboPreguntaSeguridad.Location = New System.Drawing.Point(20, 228)
        Me.cboPreguntaSeguridad.Name = "cboPreguntaSeguridad"
        Me.cboPreguntaSeguridad.Size = New System.Drawing.Size(255, 24)
        Me.cboPreguntaSeguridad.TabIndex = 9
        '
        'lblPregunta
        '
        Me.lblPregunta.AutoSize = True
        Me.lblPregunta.Location = New System.Drawing.Point(17, 208)
        Me.lblPregunta.Name = "lblPregunta"
        Me.lblPregunta.Size = New System.Drawing.Size(147, 17)
        Me.lblPregunta.TabIndex = 8
        Me.lblPregunta.Text = "Pregunta de Seguridad: *"
        '
        'chkMostrarClave
        '
        Me.chkMostrarClave.AutoSize = True
        Me.chkMostrarClave.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.chkMostrarClave.Location = New System.Drawing.Point(20, 172)
        Me.chkMostrarClave.Name = "chkMostrarClave"
        Me.chkMostrarClave.Size = New System.Drawing.Size(134, 19)
        Me.chkMostrarClave.TabIndex = 7
        Me.chkMostrarClave.Text = "Mostrar contraseñas"
        Me.chkMostrarClave.UseVisualStyleBackColor = True
        '
        'txtConfirmarContrasena
        '
        Me.txtConfirmarContrasena.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtConfirmarContrasena.Location = New System.Drawing.Point(305, 142)
        Me.txtConfirmarContrasena.MaxLength = 50
        Me.txtConfirmarContrasena.Name = "txtConfirmarContrasena"
        Me.txtConfirmarContrasena.Size = New System.Drawing.Size(255, 24)
        Me.txtConfirmarContrasena.TabIndex = 6
        Me.txtConfirmarContrasena.UseSystemPasswordChar = True
        '
        'lblConfirmarContrasena
        '
        Me.lblConfirmarContrasena.AutoSize = True
        Me.lblConfirmarContrasena.Location = New System.Drawing.Point(302, 122)
        Me.lblConfirmarContrasena.Name = "lblConfirmarContrasena"
        Me.lblConfirmarContrasena.Size = New System.Drawing.Size(150, 17)
        Me.lblConfirmarContrasena.TabIndex = 5
        Me.lblConfirmarContrasena.Text = "Confirmar Contraseña: *"
        '
        'txtContrasena
        '
        Me.txtContrasena.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.txtContrasena.Location = New System.Drawing.Point(20, 142)
        Me.txtContrasena.MaxLength = 50
        Me.txtContrasena.Name = "txtContrasena"
        Me.txtContrasena.Size = New System.Drawing.Size(255, 24)
        Me.txtContrasena.TabIndex = 4
        Me.txtContrasena.UseSystemPasswordChar = True
        '
        'lblContrasena
        '
        Me.lblContrasena.AutoSize = True
        Me.lblContrasena.Location = New System.Drawing.Point(17, 122)
        Me.lblContrasena.Name = "lblContrasena"
        Me.lblContrasena.Size = New System.Drawing.Size(90, 17)
        Me.lblContrasena.TabIndex = 3
        Me.lblContrasena.Text = "Contraseña: *"
        '
        'chkCambiarContrasena
        '
        Me.chkCambiarContrasena.AutoSize = True
        Me.chkCambiarContrasena.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkCambiarContrasena.Location = New System.Drawing.Point(20, 95)
        Me.chkCambiarContrasena.Name = "chkCambiarContrasena"
        Me.chkCambiarContrasena.Size = New System.Drawing.Size(176, 19)
        Me.chkCambiarContrasena.TabIndex = 2
        Me.chkCambiarContrasena.Text = "Cambiar/Asignar contraseña"
        Me.chkCambiarContrasena.UseVisualStyleBackColor = True
        Me.chkCambiarContrasena.Visible = False
        '
        'cboRol
        '
        Me.cboRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboRol.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cboRol.FormattingEnabled = True
        Me.cboRol.Location = New System.Drawing.Point(20, 48)
        Me.cboRol.Name = "cboRol"
        Me.cboRol.Size = New System.Drawing.Size(255, 24)
        Me.cboRol.TabIndex = 1
        '
        'lblRol
        '
        Me.lblRol.AutoSize = True
        Me.lblRol.Location = New System.Drawing.Point(17, 28)
        Me.lblRol.Name = "lblRol"
        Me.lblRol.Size = New System.Drawing.Size(107, 17)
        Me.lblRol.TabIndex = 0
        Me.lblRol.Text = "Rol del Sistema: *"
        '
        'pnlAcciones
        '
        Me.pnlAcciones.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlAcciones.Controls.Add(Me.cmdCancelar)
        Me.pnlAcciones.Controls.Add(Me.cmdGuardar)
        Me.pnlAcciones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlAcciones.Location = New System.Drawing.Point(0, 580)
        Me.pnlAcciones.Name = "pnlAcciones"
        Me.pnlAcciones.Size = New System.Drawing.Size(634, 60)
        Me.pnlAcciones.TabIndex = 3
        '
        'cmdCancelar
        '
        Me.cmdCancelar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.cmdCancelar.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmdCancelar.Location = New System.Drawing.Point(340, 14)
        Me.cmdCancelar.Name = "cmdCancelar"
        Me.cmdCancelar.Size = New System.Drawing.Size(120, 32)
        Me.cmdCancelar.TabIndex = 1
        Me.cmdCancelar.Text = "&Cancelar"
        Me.cmdCancelar.UseVisualStyleBackColor = True
        '
        'cmdGuardar
        '
        Me.cmdGuardar.BackColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.cmdGuardar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cmdGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdGuardar.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.cmdGuardar.ForeColor = System.Drawing.Color.White
        Me.cmdGuardar.Location = New System.Drawing.Point(475, 14)
        Me.cmdGuardar.Name = "cmdGuardar"
        Me.cmdGuardar.Size = New System.Drawing.Size(135, 32)
        Me.cmdGuardar.TabIndex = 0
        Me.cmdGuardar.Text = "💾 &Guardar"
        Me.cmdGuardar.UseVisualStyleBackColor = False
        '
        'erpValidaciones
        '
        Me.erpValidaciones.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink
        Me.erpValidaciones.ContainerControl = Me
        '
        'frmUsuarioAE
        '
        Me.AcceptButton = Me.cmdGuardar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.CancelButton = Me.cmdCancelar
        Me.ClientSize = New System.Drawing.Size(634, 640)
        Me.Controls.Add(Me.pnlAcciones)
        Me.Controls.Add(Me.grpSeguridad)
        Me.Controls.Add(Me.grpDatosPersonales)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmUsuarioAE"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Mantenimiento de Usuario"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.grpDatosPersonales.ResumeLayout(False)
        Me.grpDatosPersonales.PerformLayout()
        Me.grpSeguridad.ResumeLayout(False)
        Me.grpSeguridad.PerformLayout()
        Me.pnlAcciones.ResumeLayout(False)
        CType(Me.erpValidaciones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
End Class
