<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrincipal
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

    Friend WithEvents mnuPrincipal As System.Windows.Forms.MenuStrip
    Friend WithEvents mnuInicio As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuAdministracion As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuUsuarios As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCanchas As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents toolStripSeparatorAdmin As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuBackup As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuReservas As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuGestionReservas As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuNuevaReserva As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuReportes As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuActividades As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuAgendaActividades As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents txtBuscarMenu As System.Windows.Forms.ToolStripTextBox
    Friend WithEvents lblIconoBuscar As System.Windows.Forms.ToolStripLabel
    Friend WithEvents mnuSistema As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents mnuCerrarSesion As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents toolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents mnuSalir As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ssBarraEstado As System.Windows.Forms.StatusStrip
    Friend WithEvents sslUsuario As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents sslSeparador As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents sslFecha As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tmrReloj As System.Windows.Forms.Timer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.mnuPrincipal = New System.Windows.Forms.MenuStrip()
        Me.mnuInicio = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAdministracion = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuUsuarios = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCanchas = New System.Windows.Forms.ToolStripMenuItem()
        Me.toolStripSeparatorAdmin = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuBackup = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuReservas = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuGestionReservas = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuNuevaReserva = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuReportes = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuActividades = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAgendaActividades = New System.Windows.Forms.ToolStripMenuItem()
        Me.txtBuscarMenu = New System.Windows.Forms.ToolStripTextBox()
        Me.lblIconoBuscar = New System.Windows.Forms.ToolStripLabel()
        Me.mnuSistema = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCerrarSesion = New System.Windows.Forms.ToolStripMenuItem()
        Me.toolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuSalir = New System.Windows.Forms.ToolStripMenuItem()
        Me.ssBarraEstado = New System.Windows.Forms.StatusStrip()
        Me.sslUsuario = New System.Windows.Forms.ToolStripStatusLabel()
        Me.sslSeparador = New System.Windows.Forms.ToolStripStatusLabel()
        Me.sslFecha = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tmrReloj = New System.Windows.Forms.Timer(Me.components)
        Me.mnuPrincipal.SuspendLayout()
        Me.ssBarraEstado.SuspendLayout()
        Me.SuspendLayout()
        '
        'mnuPrincipal
        '
        Me.mnuPrincipal.BackColor = System.Drawing.Color.White
        Me.mnuPrincipal.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.mnuPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuInicio, Me.mnuAdministracion, Me.mnuReservas, Me.mnuReportes, Me.mnuActividades, Me.mnuSistema, Me.txtBuscarMenu, Me.lblIconoBuscar})
        Me.mnuPrincipal.Location = New System.Drawing.Point(0, 0)
        Me.mnuPrincipal.Name = "mnuPrincipal"
        Me.mnuPrincipal.Padding = New System.Windows.Forms.Padding(6, 4, 0, 4)
        Me.mnuPrincipal.Size = New System.Drawing.Size(1008, 29)
        Me.mnuPrincipal.TabIndex = 1
        Me.mnuPrincipal.Text = "MenuStrip1"
        '
        'mnuInicio
        '
        Me.mnuInicio.Name = "mnuInicio"
        Me.mnuInicio.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.I), System.Windows.Forms.Keys)
        Me.mnuInicio.Size = New System.Drawing.Size(52, 21)
        Me.mnuInicio.Text = "&Inicio"
        '
        'mnuAdministracion
        '
        Me.mnuAdministracion.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuUsuarios, Me.mnuCanchas, Me.toolStripSeparatorAdmin, Me.mnuBackup})
        Me.mnuAdministracion.Name = "mnuAdministracion"
        Me.mnuAdministracion.Size = New System.Drawing.Size(105, 21)
        Me.mnuAdministracion.Text = "&Administración"
        '
        'mnuUsuarios
        '
        Me.mnuUsuarios.Name = "mnuUsuarios"
        Me.mnuUsuarios.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.U), System.Windows.Forms.Keys)
        Me.mnuUsuarios.Size = New System.Drawing.Size(242, 22)
        Me.mnuUsuarios.Text = "Gestión de &Usuarios"
        '
        'mnuCanchas
        '
        Me.mnuCanchas.Name = "mnuCanchas"
        Me.mnuCanchas.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.C), System.Windows.Forms.Keys)
        Me.mnuCanchas.Size = New System.Drawing.Size(242, 22)
        Me.mnuCanchas.Text = "Gestión de &Canchas"
        '
        'toolStripSeparatorAdmin
        '
        Me.toolStripSeparatorAdmin.Name = "toolStripSeparatorAdmin"
        Me.toolStripSeparatorAdmin.Size = New System.Drawing.Size(239, 6)
        '
        'mnuBackup
        '
        Me.mnuBackup.Name = "mnuBackup"
        Me.mnuBackup.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.B), System.Windows.Forms.Keys)
        Me.mnuBackup.Size = New System.Drawing.Size(242, 22)
        Me.mnuBackup.Text = "Copia de &Seguridad..."
        '
        'mnuReservas
        '
        Me.mnuReservas.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuGestionReservas, Me.mnuNuevaReserva})
        Me.mnuReservas.Name = "mnuReservas"
        Me.mnuReservas.Size = New System.Drawing.Size(71, 21)
        Me.mnuReservas.Text = "&Reservas"
        '
        'mnuGestionReservas
        '
        Me.mnuGestionReservas.Name = "mnuGestionReservas"
        Me.mnuGestionReservas.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.R), System.Windows.Forms.Keys)
        Me.mnuGestionReservas.Size = New System.Drawing.Size(252, 22)
        Me.mnuGestionReservas.Text = "&Control de Reservas"
        '
        'mnuNuevaReserva
        '
        Me.mnuNuevaReserva.Name = "mnuNuevaReserva"
        Me.mnuNuevaReserva.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.N), System.Windows.Forms.Keys)
        Me.mnuNuevaReserva.Size = New System.Drawing.Size(252, 22)
        Me.mnuNuevaReserva.Text = "&Nueva Reserva"
        '
        'mnuReportes
        '
        Me.mnuReportes.Name = "mnuReportes"
        Me.mnuReportes.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.L), System.Windows.Forms.Keys)
        Me.mnuReportes.Size = New System.Drawing.Size(147, 21)
        Me.mnuReportes.Text = "&Reportes y Estadísticas"
        '
        'txtBuscarMenu
        '
        Me.txtBuscarMenu.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.txtBuscarMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBuscarMenu.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtBuscarMenu.ForeColor = System.Drawing.Color.Gray
        Me.txtBuscarMenu.Name = "txtBuscarMenu"
        Me.txtBuscarMenu.Size = New System.Drawing.Size(175, 21)
        Me.txtBuscarMenu.Text = "Buscar en menú..."
        '
        'lblIconoBuscar
        '
        Me.lblIconoBuscar.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.lblIconoBuscar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblIconoBuscar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.lblIconoBuscar.Name = "lblIconoBuscar"
        Me.lblIconoBuscar.Size = New System.Drawing.Size(53, 18)
        Me.lblIconoBuscar.Text = "Buscar:"
        '
        'mnuActividades
        '
        Me.mnuActividades.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuAgendaActividades})
        Me.mnuActividades.Name = "mnuActividades"
        Me.mnuActividades.Size = New System.Drawing.Size(86, 21)
        Me.mnuActividades.Text = "A&ctividades"
        '
        'mnuAgendaActividades
        '
        Me.mnuAgendaActividades.Name = "mnuAgendaActividades"
        Me.mnuAgendaActividades.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.A), System.Windows.Forms.Keys)
        Me.mnuAgendaActividades.Size = New System.Drawing.Size(245, 22)
        Me.mnuAgendaActividades.Text = "Agenda de &Actividades"
        '
        'mnuSistema
        '
        Me.mnuSistema.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuCerrarSesion, Me.toolStripSeparator1, Me.mnuSalir})
        Me.mnuSistema.Name = "mnuSistema"
        Me.mnuSistema.Size = New System.Drawing.Size(65, 21)
        Me.mnuSistema.Text = "&Sistema"
        '
        'mnuCerrarSesion
        '
        Me.mnuCerrarSesion.Name = "mnuCerrarSesion"
        Me.mnuCerrarSesion.Size = New System.Drawing.Size(153, 22)
        Me.mnuCerrarSesion.Text = "&Cerrar Sesión"
        '
        'toolStripSeparator1
        '
        Me.toolStripSeparator1.Name = "toolStripSeparator1"
        Me.toolStripSeparator1.Size = New System.Drawing.Size(150, 6)
        '
        'mnuSalir
        '
        Me.mnuSalir.Name = "mnuSalir"
        Me.mnuSalir.ShortcutKeys = CType((System.Windows.Forms.Keys.Alt Or System.Windows.Forms.Keys.F4), System.Windows.Forms.Keys)
        Me.mnuSalir.Size = New System.Drawing.Size(153, 22)
        Me.mnuSalir.Text = "&Salir"
        '
        'ssBarraEstado
        '
        Me.ssBarraEstado.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.ssBarraEstado.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ssBarraEstado.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.sslUsuario, Me.sslSeparador, Me.sslFecha})
        Me.ssBarraEstado.Location = New System.Drawing.Point(0, 707)
        Me.ssBarraEstado.Name = "ssBarraEstado"
        Me.ssBarraEstado.Size = New System.Drawing.Size(1008, 22)
        Me.ssBarraEstado.TabIndex = 2
        Me.ssBarraEstado.Text = "StatusStrip1"
        '
        'sslUsuario
        '
        Me.sslUsuario.Name = "sslUsuario"
        Me.sslUsuario.Size = New System.Drawing.Size(117, 17)
        Me.sslUsuario.Text = "Usuario: No iniciado"
        '
        'sslSeparador
        '
        Me.sslSeparador.Name = "sslSeparador"
        Me.sslSeparador.Size = New System.Drawing.Size(776, 17)
        Me.sslSeparador.Spring = True
        '
        'sslFecha
        '
        Me.sslFecha.Name = "sslFecha"
        Me.sslFecha.Size = New System.Drawing.Size(100, 17)
        Me.sslFecha.Text = "Fecha: --/--/----"
        '
        'tmrReloj
        '
        Me.tmrReloj.Enabled = True
        Me.tmrReloj.Interval = 1000
        '
        'frmPrincipal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 729)
        Me.Controls.Add(Me.ssBarraEstado)
        Me.Controls.Add(Me.mnuPrincipal)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.mnuPrincipal
        Me.Name = "frmPrincipal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema de Gestión de Polideportivo - [Menú Principal]"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.mnuPrincipal.ResumeLayout(False)
        Me.mnuPrincipal.PerformLayout()
        Me.ssBarraEstado.ResumeLayout(False)
        Me.ssBarraEstado.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
End Class
