Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports PolideportivoApp.Presentacion.Helpers

Public Class frmPrincipal
    Private _contextMenuBusqueda As New ContextMenuStrip()

    Private Sub frmPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ActualizarBarraEstado()
        ActualizarPermisosSegunRol()
        ConfigurarBuscadorMenu()
    End Sub

    Private Sub frmPrincipal_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        AbrirFormularioHijo(New frmDashboard())
    End Sub

    Private Sub ActualizarBarraEstado()
        If SesionActual.EstaAutenticado Then
            sslUsuario.Text = "Usuario: " & SesionActual.UsuarioLogueado.NombreCompleto & " | Rol: [" & SesionActual.UsuarioLogueado.Nombre_Rol & "]"
        Else
            sslUsuario.Text = "Usuario: No iniciado"
        End If
        sslFecha.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
    End Sub

    Private Sub ActualizarPermisosSegunRol()
        If SesionActual.EstaAutenticado Then
            Dim rol = SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper()
            Select Case rol
                Case "ADMINISTRADOR"
                    mnuAdministracion.Visible = True
                    mnuUsuarios.Visible = True
                    mnuCanchas.Visible = True
                    mnuBackup.Visible = True
                    mnuReservas.Visible = True
                    mnuGestionReservas.Visible = True
                    mnuGestionReservas.Enabled = True
                    mnuNuevaReserva.Visible = False
                    mnuNuevaReserva.Enabled = False
                    mnuReportes.Visible = True
                    mnuReportes.Enabled = True
                    mnuActividades.Visible = True
                Case "CANCHERO"
                    mnuAdministracion.Visible = False
                    mnuUsuarios.Visible = False
                    mnuCanchas.Visible = False
                    mnuBackup.Visible = False
                    mnuReservas.Visible = True
                    mnuGestionReservas.Visible = True
                    mnuGestionReservas.Enabled = True
                    mnuNuevaReserva.Visible = True
                    mnuNuevaReserva.Enabled = True
                    mnuReportes.Visible = False
                    mnuReportes.Enabled = False
                    mnuActividades.Visible = False
                Case "GERENTE"
                    mnuAdministracion.Visible = True
                    mnuUsuarios.Visible = True

                    mnuCanchas.Visible = True
                    mnuBackup.Visible = True
                    mnuReservas.Visible = False
                    mnuGestionReservas.Visible = False
                    mnuGestionReservas.Enabled = False
                    mnuNuevaReserva.Visible = False
                    mnuNuevaReserva.Enabled = False
                    mnuReportes.Visible = True
                    mnuReportes.Enabled = True
                    mnuActividades.Visible = True
                Case "PROFESOR"
                    mnuAdministracion.Visible = False
                    mnuUsuarios.Visible = False
                    mnuCanchas.Visible = False
                    mnuReservas.Visible = False
                    mnuGestionReservas.Visible = False
                    mnuGestionReservas.Enabled = False
                    mnuNuevaReserva.Visible = False
                    mnuNuevaReserva.Enabled = False
                    mnuReportes.Visible = False
                    mnuReportes.Enabled = False
                    mnuActividades.Visible = True
                Case Else
                    mnuAdministracion.Visible = False
                    mnuUsuarios.Visible = False
                    mnuCanchas.Visible = False
                    mnuReservas.Visible = False
                    mnuGestionReservas.Visible = False
                    mnuGestionReservas.Enabled = False
                    mnuNuevaReserva.Visible = False
                    mnuNuevaReserva.Enabled = False
                    mnuReportes.Visible = False
                    mnuReportes.Enabled = False
                    mnuActividades.Visible = True
            End Select
        End If
    End Sub

    Private Sub ConfigurarBuscadorMenu()
        _contextMenuBusqueda = New ContextMenuStrip()
        _contextMenuBusqueda.Font = New Font("Segoe UI", 9.0!)
    End Sub

    Private Sub txtBuscarMenu_Enter(sender As Object, e As EventArgs) Handles txtBuscarMenu.Enter
        If txtBuscarMenu.Text = "Buscar en menú..." Then
            txtBuscarMenu.Text = ""
            txtBuscarMenu.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtBuscarMenu_Leave(sender As Object, e As EventArgs) Handles txtBuscarMenu.Leave
        If String.IsNullOrWhiteSpace(txtBuscarMenu.Text) Then
            txtBuscarMenu.Text = "Buscar en menú..."
            txtBuscarMenu.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txtBuscarMenu_TextChanged(sender As Object, e As EventArgs) Handles txtBuscarMenu.TextChanged
        If _contextMenuBusqueda Is Nothing Then Return
        Dim criterio = txtBuscarMenu.Text.Trim()
        If criterio = "Buscar en menú..." OrElse String.IsNullOrWhiteSpace(criterio) Then
            _contextMenuBusqueda.Hide()
            Return
        End If

        _contextMenuBusqueda.Items.Clear()

        ' Obtener todas las opciones disponibles según el rol actual
        Dim opcionesDisponibles = ObtenerOpcionesMenuDisponibles()

        For Each op In opcionesDisponibles
            If op.Titulo.IndexOf(criterio, StringComparison.OrdinalIgnoreCase) >= 0 Then
                Dim item As New ToolStripMenuItem(op.Titulo)
                Dim accion = op.Accion
                AddHandler item.Click, Sub(s, ev)
                                           accion.Invoke()
                                           txtBuscarMenu.Text = "Buscar en menú..."
                                           txtBuscarMenu.ForeColor = Color.Gray
                                       End Sub
                _contextMenuBusqueda.Items.Add(item)
            End If
        Next

        If _contextMenuBusqueda.Items.Count > 0 Then
            Dim rect = txtBuscarMenu.Bounds
            _contextMenuBusqueda.Show(mnuPrincipal, New Point(rect.Left, rect.Bottom + 2))
        Else
            _contextMenuBusqueda.Hide()
        End If
    End Sub

    Private Sub txtBuscarMenu_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscarMenu.KeyDown
        If e.KeyCode = Keys.Enter AndAlso _contextMenuBusqueda.Items.Count > 0 Then
            _contextMenuBusqueda.Items(0).PerformClick()
            e.Handled = True
            e.SuppressKeyPress = True
        ElseIf e.KeyCode = Keys.Escape Then
            txtBuscarMenu.Text = "Buscar en menú..."
            txtBuscarMenu.ForeColor = Color.Gray
            _contextMenuBusqueda.Hide()
            e.Handled = True
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Class OpcionMenuInfo
        Public Property Titulo As String
        Public Property Accion As Action
        Public Sub New(tit As String, act As Action)
            Titulo = tit
            Accion = act
        End Sub
    End Class

    Private Function ObtenerOpcionesMenuDisponibles() As List(Of OpcionMenuInfo)
        Dim lista As New List(Of OpcionMenuInfo)()

        ' Inicio (disponible para todos)
        lista.Add(New OpcionMenuInfo("Inicio - Panel de Estadísticas", AddressOf mnuInicio_Click_Accion))

        ' Reportes y Estadísticas
        If mnuReportes.Visible Then
            lista.Add(New OpcionMenuInfo("Reportes y Estadísticas (Reservas, Clientes, Ingresos)", AddressOf mnuReportes_Click_Accion))
        End If

        ' Control / Nueva Reserva
        If mnuReservas.Visible Then
            If mnuGestionReservas.Visible Then
                lista.Add(New OpcionMenuInfo("Control de Reservas (Gestión de turnos)", AddressOf mnuGestionReservas_Click_Accion))
            End If
            If mnuNuevaReserva.Visible Then
                lista.Add(New OpcionMenuInfo("Nueva Reserva (Crear turno)", AddressOf mnuNuevaReserva_Click_Accion))
            End If
        End If

        ' Agenda de Actividades
        If mnuActividades.Visible Then
            lista.Add(New OpcionMenuInfo("Agenda de Actividades Deportivas", AddressOf mnuAgendaActividades_Click_Accion))
        End If

        ' Administración
        If mnuAdministracion.Visible Then
            If mnuUsuarios.Visible Then
                lista.Add(New OpcionMenuInfo("Administración - Gestión de Usuarios", AddressOf mnuUsuarios_Click_Accion))
            End If
            If mnuCanchas.Visible Then
                lista.Add(New OpcionMenuInfo("Administración - Gestión de Canchas", AddressOf mnuCanchas_Click_Accion))
            End If
            If mnuBackup.Visible Then
                lista.Add(New OpcionMenuInfo("Administración - Copia de Seguridad (Backup)", AddressOf mnuBackup_Click_Accion))
            End If
        End If

        ' Sistema
        lista.Add(New OpcionMenuInfo("Sistema - Cerrar Sesión", AddressOf mnuCerrarSesion_Click_Accion))
        lista.Add(New OpcionMenuInfo("Sistema - Salir de la aplicación", AddressOf mnuSalir_Click_Accion))

        Return lista
    End Function

    Private Sub tmrReloj_Tick(sender As Object, e As EventArgs) Handles tmrReloj.Tick
        sslFecha.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
    End Sub

    ' Manejadores de menú principales
    Private Sub mnuInicio_Click(sender As Object, e As EventArgs) Handles mnuInicio.Click
        mnuInicio_Click_Accion()
    End Sub
    Private Sub mnuInicio_Click_Accion()
        AbrirFormularioHijo(New frmDashboard())
    End Sub

    Private Sub mnuReportes_Click(sender As Object, e As EventArgs) Handles mnuReportes.Click
        mnuReportes_Click_Accion()
    End Sub
    Private Sub mnuReportes_Click_Accion()
        If SesionActual.EstaAutenticado AndAlso SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper() = "CANCHERO" Then
            MessageBox.Show("El perfil Canchero no tiene acceso al historial y reportes de reservas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        AbrirFormularioHijo(New frmReportesReservas())
    End Sub

    Private Sub mnuUsuarios_Click(sender As Object, e As EventArgs) Handles mnuUsuarios.Click
        mnuUsuarios_Click_Accion()
    End Sub
    Private Sub mnuUsuarios_Click_Accion()
        AbrirFormularioHijo(New frmUsuariosLista())
    End Sub

    Private Sub mnuCanchas_Click(sender As Object, e As EventArgs) Handles mnuCanchas.Click
        mnuCanchas_Click_Accion()
    End Sub
    Private Sub mnuCanchas_Click_Accion()
        AbrirFormularioHijo(New frmCanchasLista())
    End Sub

    Private Sub mnuBackup_Click(sender As Object, e As EventArgs) Handles mnuBackup.Click
        mnuBackup_Click_Accion()
    End Sub
    Private Sub mnuBackup_Click_Accion()
        AbrirFormularioHijo(New frmBackup())
    End Sub

    Private Sub mnuGestionReservas_Click(sender As Object, e As EventArgs) Handles mnuGestionReservas.Click
        mnuGestionReservas_Click_Accion()
    End Sub
    Private Sub mnuGestionReservas_Click_Accion()
        If SesionActual.EstaAutenticado AndAlso SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper() = "GERENTE" Then
            MessageBox.Show("El perfil Gerente no tiene acceso al historial de reservas; utilice la sección Reportes y Estadísticas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        AbrirFormularioHijo(New frmReservasLista())
    End Sub

    Private Sub mnuNuevaReserva_Click(sender As Object, e As EventArgs) Handles mnuNuevaReserva.Click
        mnuNuevaReserva_Click_Accion()
    End Sub
    Private Sub mnuNuevaReserva_Click_Accion()
        If Not SesionActual.EstaAutenticado OrElse SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper() <> "CANCHERO" Then
            MessageBox.Show("Solo los usuarios con rol Canchero están autorizados para crear nuevas reservas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using frm As New frmNuevaReserva()
            If frm.ShowDialog(Me) = DialogResult.OK Then
                For Each child In Me.MdiChildren
                    If TypeOf child Is frmReservasLista Then
                        DirectCast(child, frmReservasLista).CargarReservas()
                    ElseIf TypeOf child Is frmDashboard Then
                        DirectCast(child, frmDashboard).CargarDatosDashboard()
                    End If
                Next
            End If
        End Using
    End Sub

    Private Sub mnuAgendaActividades_Click(sender As Object, e As EventArgs) Handles mnuAgendaActividades.Click
        mnuAgendaActividades_Click_Accion()
    End Sub
    Private Sub mnuAgendaActividades_Click_Accion()
        AbrirFormularioHijo(New frmActividadesLista())
    End Sub

    Private Sub mnuCerrarSesion_Click(sender As Object, e As EventArgs) Handles mnuCerrarSesion.Click
        mnuCerrarSesion_Click_Accion()
    End Sub
    Private Sub mnuCerrarSesion_Click_Accion()
        Dim respuesta = MessageBox.Show("¿Está seguro de que desea cerrar la sesión actual?",
                                        "Confirmar Cierre de Sesión",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Question)
        If respuesta = DialogResult.Yes Then
            For Each child In Me.MdiChildren
                child.Close()
            Next

            SesionActual.CerrarSesion()
            Me.Hide()

            Using login As New frmLogin()
                If login.ShowDialog() = DialogResult.OK Then
                    ActualizarBarraEstado()
                    ActualizarPermisosSegunRol()
                    AbrirFormularioHijo(New frmDashboard())
                    Me.Show()
                Else
                    Application.Exit()
                End If
            End Using
        End If
    End Sub

    Private Sub mnuSalir_Click(sender As Object, e As EventArgs) Handles mnuSalir.Click
        mnuSalir_Click_Accion()
    End Sub
    Private Sub mnuSalir_Click_Accion()
        Me.Close()
    End Sub

    Private Sub frmPrincipal_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If e.CloseReason = CloseReason.UserClosing Then
            Dim r = MessageBox.Show("¿Está seguro de que desea salir del sistema?",
                                    "Confirmar Salida",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question)
            If r = DialogResult.No Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub AbrirFormularioHijo(frmHijo As Form)
        For Each frm As Form In Me.MdiChildren
            If frm.GetType() Is frmHijo.GetType() Then
                frm.WindowState = FormWindowState.Maximized
                frm.BringToFront()
                frm.Activate()
                Return
            End If
        Next

        frmHijo.MdiParent = Me
        frmHijo.WindowState = FormWindowState.Maximized
        frmHijo.Show()
        frmHijo.WindowState = FormWindowState.Maximized
        frmHijo.BringToFront()
    End Sub
End Class