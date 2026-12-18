Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Negocio.Excepciones

Public Class frmUsuariosLista
    Private ReadOnly _usuarioService As UsuarioService
    Private ReadOnly _actividadService As ActividadService
    Private _listaUsuarios As List(Of Usuario)

    Public Sub New()
        _usuarioService = New UsuarioService()
        _actividadService = New ActividadService()
        InitializeComponent()
    End Sub

    Private Sub frmUsuariosLista_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarUsuarios()
    End Sub

    Public Sub CargarUsuarios()
        If _usuarioService Is Nothing Then Return
        Try
            Dim criterio = txtBuscar.Text.Trim()
            Dim soloActivos = chkSoloActivos.Checked

            _listaUsuarios = _usuarioService.Buscar(criterio, soloActivos)
            dgvUsuarios.DataSource = Nothing
            dgvUsuarios.AutoGenerateColumns = False
            dgvUsuarios.DataSource = _listaUsuarios

            lblTotalRegistros.Text = "Total de registros encontrados: " & _listaUsuarios.Count.ToString()
            ActualizarEstadoBotones()
        Catch ex As Exception
            MessageBox.Show("Error al cargar la lista de usuarios:" & Environment.NewLine & ex.Message,
                            "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ActualizarEstadoBotones()
        Dim haySeleccion As Boolean = dgvUsuarios.SelectedRows.Count > 0
        cmdModificar.Enabled = haySeleccion
        cmdBaja.Enabled = haySeleccion

        If haySeleccion Then
            Dim usuarioSeleccionado = CType(dgvUsuarios.SelectedRows(0).DataBoundItem, Usuario)
            If usuarioSeleccionado IsNot Nothing Then
                If Not usuarioSeleccionado.Activo Then
                    cmdBaja.Text = "Activar"
                    cmdBaja.BackColor = Color.FromArgb(41, 128, 185)
                Else
                    cmdBaja.Text = "Dar de Baja"
                    cmdBaja.BackColor = Color.FromArgb(231, 76, 60)
                End If
            End If
        End If
    End Sub

    Private Sub cmdBuscar_Click(sender As Object, e As EventArgs) Handles cmdBuscar.Click
        CargarUsuarios()
    End Sub

    Private Sub txtBuscar_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscar.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            CargarUsuarios()
        End If
    End Sub

    Private Sub chkSoloActivos_CheckedChanged(sender As Object, e As EventArgs) Handles chkSoloActivos.CheckedChanged
        CargarUsuarios()
    End Sub

    Private Sub cmdLimpiar_Click(sender As Object, e As EventArgs) Handles cmdLimpiar.Click
        txtBuscar.Clear()
        chkSoloActivos.Checked = True
        txtBuscar.Focus()
        CargarUsuarios()
    End Sub

    Private Sub cmdActualizar_Click(sender As Object, e As EventArgs) Handles cmdActualizar.Click
        CargarUsuarios()
    End Sub

    Private Sub cmdNuevo_Click(sender As Object, e As EventArgs) Handles cmdNuevo.Click
        Using frm As New frmUsuarioAE(0)
            If frm.ShowDialog(Me) = DialogResult.OK Then
                CargarUsuarios()
            End If
        End Using
    End Sub

    Private Sub cmdModificar_Click(sender As Object, e As EventArgs) Handles cmdModificar.Click
        If dgvUsuarios.SelectedRows.Count = 0 Then
            MessageBox.Show("Por favor seleccione un usuario de la lista.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim usuarioSeleccionado = CType(dgvUsuarios.SelectedRows(0).DataBoundItem, Usuario)
        If usuarioSeleccionado IsNot Nothing Then
            Using frm As New frmUsuarioAE(usuarioSeleccionado.Id_usuario)
                If frm.ShowDialog(Me) = DialogResult.OK Then
                    CargarUsuarios()
                    RefrescarActividadesAbiertas()
                End If
            End Using
        End If
    End Sub

    Private Sub dgvUsuarios_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsuarios.CellDoubleClick
        If e.RowIndex >= 0 Then
            cmdModificar.PerformClick()
        End If
    End Sub

    Private Sub cmdBaja_Click(sender As Object, e As EventArgs) Handles cmdBaja.Click
        If dgvUsuarios.SelectedRows.Count = 0 Then Return

        Dim usuarioSeleccionado = CType(dgvUsuarios.SelectedRows(0).DataBoundItem, Usuario)
        If usuarioSeleccionado Is Nothing Then Return

        If Not usuarioSeleccionado.Activo Then
            ' Reactivar
            Dim r = MessageBox.Show("¿Desea reactivar al usuario '" & usuarioSeleccionado.NombreCompleto & "'?" & Environment.NewLine &
                                    "DNI: " & If(usuarioSeleccionado.Dni, "-") & " | Rol: " & usuarioSeleccionado.Nombre_Rol,
                                    "Confirmar Reactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            If r = DialogResult.Yes Then
                Try
                    usuarioSeleccionado.Activo = True
                    _usuarioService.Guardar(usuarioSeleccionado)
                    MessageBox.Show("Usuario reactivado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    CargarUsuarios()
                Catch ex As Exception
                    MessageBox.Show("Error al reactivar usuario:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        Else
            ' Dar de baja
            Dim cantActividades As Integer = 0
            Try
                cantActividades = _actividadService.Listar("", usuarioSeleccionado.Id_usuario).Count
            Catch
            End Try

            Dim detalleUsuario As String = "ID: #" & usuarioSeleccionado.Id_usuario.ToString() & Environment.NewLine &
                                           "DNI: " & If(String.IsNullOrEmpty(usuarioSeleccionado.Dni), "-", usuarioSeleccionado.Dni) & Environment.NewLine &
                                           "Nombre completo: " & usuarioSeleccionado.NombreCompleto & Environment.NewLine &
                                           "Email: " & usuarioSeleccionado.Email & Environment.NewLine &
                                           "Teléfono: " & If(String.IsNullOrEmpty(usuarioSeleccionado.Telefono), "-", usuarioSeleccionado.Telefono) & Environment.NewLine &
                                           "Rol: " & usuarioSeleccionado.Nombre_Rol & Environment.NewLine &
                                           "Fecha de registro: " & usuarioSeleccionado.Fecha_Registro.ToString("dd/MM/yyyy")

            Dim msgConfirmacion As String = "¿Está seguro de que desea dar de baja al siguiente usuario?" & Environment.NewLine & Environment.NewLine &
                                            detalleUsuario & Environment.NewLine & Environment.NewLine &
                                            "Esta acción deshabilitará su acceso al sistema."
            If cantActividades > 0 Then
                msgConfirmacion = "¿Está seguro de que desea dar de baja al siguiente profesor?" & Environment.NewLine & Environment.NewLine &
                                  detalleUsuario & Environment.NewLine & Environment.NewLine &
                                  "Esta acción deshabilitará su acceso al sistema y borrará sus " & cantActividades.ToString() & " actividad(es) agendada(s)."
            ElseIf usuarioSeleccionado.Nombre_Rol.ToUpper() = "PROFESOR" Then
                msgConfirmacion = "¿Está seguro de que desea dar de baja al siguiente profesor?" & Environment.NewLine & Environment.NewLine &
                                  detalleUsuario & Environment.NewLine & Environment.NewLine &
                                  "Esta acción deshabilitará su acceso al sistema."
            End If

            Dim r = MessageBox.Show(msgConfirmacion,
                                    "Confirmar Baja Lógica", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
            If r = DialogResult.Yes Then
                Try
                    _usuarioService.DarDeBaja(usuarioSeleccionado.Id_usuario)
                    Dim msgExito As String = "Usuario dado de baja correctamente."
                    If cantActividades > 0 Then
                        msgExito &= Environment.NewLine & "Se eliminaron " & cantActividades.ToString() & " actividad(es) agendada(s)."
                    End If
                    MessageBox.Show(msgExito, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    CargarUsuarios()
                    RefrescarActividadesAbiertas()
                Catch ex As ValidacionException
                    MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Catch ex As Exception
                    MessageBox.Show("Error al dar de baja:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End If
    End Sub

    Private Sub RefrescarActividadesAbiertas()
        For Each frm As Form In Application.OpenForms
            If TypeOf frm Is frmActividadesLista Then
                CType(frm, frmActividadesLista).CargarActividades()
            End If
        Next
    End Sub

    Private Sub dgvUsuarios_SelectionChanged(sender As Object, e As EventArgs) Handles dgvUsuarios.SelectionChanged
        ActualizarEstadoBotones()
    End Sub

    Private Sub dgvUsuarios_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvUsuarios.CellFormatting
        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvUsuarios.Rows.Count Then
            Dim u = CType(dgvUsuarios.Rows(e.RowIndex).DataBoundItem, Usuario)
            If u IsNot Nothing AndAlso Not u.Activo Then
                dgvUsuarios.Rows(e.RowIndex).DefaultCellStyle.ForeColor = Color.DarkGray
                dgvUsuarios.Rows(e.RowIndex).DefaultCellStyle.Font = New Font(dgvUsuarios.Font, FontStyle.Italic)
            End If
        End If
    End Sub

    Private Sub cmdCerrar_Click(sender As Object, e As EventArgs) Handles cmdCerrar.Click
        Me.Close()
    End Sub
End Class
