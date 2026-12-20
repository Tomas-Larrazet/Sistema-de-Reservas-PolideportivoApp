Imports System
Imports System.Collections.Generic
Imports System.Windows.Forms
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Negocio.Excepciones
Imports PolideportivoApp.Presentacion.Helpers

Public Class frmUsuarioAE
    Private ReadOnly _idUsuario As Integer
    Private ReadOnly _usuarioService As UsuarioService
    Private ReadOnly _rolService As RolService
    Private ReadOnly _actividadService As ActividadService
    Private _usuarioActual As Usuario
    Private ReadOnly _esModoEdicion As Boolean

    Public Sub New(Optional idUsuario As Integer = 0)
        _idUsuario = idUsuario
        _esModoEdicion = (_idUsuario > 0)
        _usuarioService = New UsuarioService()
        _rolService = New RolService()
        _actividadService = New ActividadService()
        InitializeComponent()
    End Sub

    Private Sub frmUsuarioAE_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ValidacionEntradaHelper.ConfigurarSoloNumeros(txtDni, 10)
        ValidacionEntradaHelper.ConfigurarSoloLetras(txtNombre, 100)
        ValidacionEntradaHelper.ConfigurarSoloLetras(txtApellido, 100)
        ValidacionEntradaHelper.ConfigurarSinEspacios(txtEmail)
        ValidacionEntradaHelper.ConfigurarSoloNumeros(txtTelefono, 15)

        CargarRoles()

        If cboPreguntaSeguridad.Items.Count > 0 Then
            cboPreguntaSeguridad.SelectedIndex = 0
        End If

        If _esModoEdicion Then
            ConfigurarModoEdicion()
            CargarDatosUsuario()
        Else
            ConfigurarModoAlta()
        End If
    End Sub

    Private Sub CargarRoles()
        If _rolService Is Nothing Then Return
        Try
            Dim roles As List(Of Rol) = _rolService.ListarTodos()
            cboRol.DataSource = roles
            cboRol.DisplayMember = "Nombre_Rol"
            cboRol.ValueMember = "Id_rol"
        Catch ex As Exception
            MessageBox.Show("Error al cargar la lista de roles:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ConfigurarModoAlta()
        lblTituloHeader.Text = "NUEVO USUARIO"
        lblDescripcionHeader.Text = "Ingrese los datos del nuevo integrante del personal del polideportivo."
        Me.Text = "Registrar Nuevo Usuario"

        txtDni.Enabled = True
        chkCambiarContrasena.Visible = False
        txtContrasena.Enabled = True
        txtConfirmarContrasena.Enabled = True
        lblContrasena.Text = "Contraseña: *"
        lblConfirmarContrasena.Text = "Confirmar Contraseña: *"
        chkActivo.Visible = False

        txtDni.Focus()
    End Sub

    Private Sub ConfigurarModoEdicion()
        lblTituloHeader.Text = "MODIFICAR USUARIO"
        lblDescripcionHeader.Text = "Actualice la información personal, rol o credenciales del usuario."
        Me.Text = "Editar Usuario #" & _idUsuario.ToString()

        txtDni.Enabled = False
        chkCambiarContrasena.Visible = True
        chkCambiarContrasena.Checked = False
        txtContrasena.Enabled = False
        txtConfirmarContrasena.Enabled = False
        lblContrasena.Text = "Nueva Contraseña:"
        lblConfirmarContrasena.Text = "Confirmar Nueva Clave:"
        chkActivo.Visible = True
    End Sub

    Private Sub CargarDatosUsuario()
        If _usuarioService Is Nothing Then Return
        Try
            _usuarioActual = _usuarioService.ObtenerPorId(_idUsuario)
            If _usuarioActual Is Nothing Then
                MessageBox.Show("No se encontró el usuario solicitado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            txtDni.Text = If(_usuarioActual.Dni, "")
            txtNombre.Text = _usuarioActual.Nombre
            txtApellido.Text = _usuarioActual.Apellido
            txtEmail.Text = _usuarioActual.Email
            txtTelefono.Text = If(_usuarioActual.Telefono, "")
            cboRol.SelectedValue = _usuarioActual.Id_rol
            chkActivo.Checked = _usuarioActual.Activo

            Dim indicePregunta As Integer = cboPreguntaSeguridad.FindStringExact(_usuarioActual.Pregunta_Seguridad)
            If indicePregunta >= 0 Then
                cboPreguntaSeguridad.SelectedIndex = indicePregunta
            Else
                cboPreguntaSeguridad.Items.Add(_usuarioActual.Pregunta_Seguridad)
                cboPreguntaSeguridad.SelectedItem = _usuarioActual.Pregunta_Seguridad
            End If

            txtRespuestaSeguridad.Text = _usuarioActual.Respuesta_Seguridad
        Catch ex As Exception
            MessageBox.Show("Error al cargar los datos del usuario:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub chkCambiarContrasena_CheckedChanged(sender As Object, e As EventArgs) Handles chkCambiarContrasena.CheckedChanged
        txtContrasena.Enabled = chkCambiarContrasena.Checked
        txtConfirmarContrasena.Enabled = chkCambiarContrasena.Checked

        If Not chkCambiarContrasena.Checked Then
            txtContrasena.Clear()
            txtConfirmarContrasena.Clear()
            erpValidaciones.SetError(txtContrasena, "")
            erpValidaciones.SetError(txtConfirmarContrasena, "")
        Else
            txtContrasena.Focus()
        End If
    End Sub

    Private Sub chkMostrarClave_CheckedChanged(sender As Object, e As EventArgs) Handles chkMostrarClave.CheckedChanged
        txtContrasena.UseSystemPasswordChar = Not chkMostrarClave.Checked
        txtConfirmarContrasena.UseSystemPasswordChar = Not chkMostrarClave.Checked
    End Sub

    Private Sub cmdGuardar_Click(sender As Object, e As EventArgs) Handles cmdGuardar.Click
        erpValidaciones.Clear()

        Dim u As Usuario
        Dim estabaActivo As Boolean = True
        If _esModoEdicion Then
            u = _usuarioActual
            estabaActivo = u.Activo
        Else
            u = New Usuario()
        End If

        u.Dni = txtDni.Text.Trim()
        u.Nombre = txtNombre.Text.Trim()
        u.Apellido = txtApellido.Text.Trim()
        u.Email = txtEmail.Text.Trim()
        u.Telefono = txtTelefono.Text.Trim()
        u.Pregunta_Seguridad = If(cboPreguntaSeguridad.SelectedItem IsNot Nothing, cboPreguntaSeguridad.SelectedItem.ToString(), "")
        u.Respuesta_Seguridad = txtRespuestaSeguridad.Text.Trim()

        If cboRol.SelectedValue IsNot Nothing Then
            u.Id_rol = Convert.ToInt32(cboRol.SelectedValue)
        Else
            u.Id_rol = 0
        End If

        If _esModoEdicion Then
            u.Activo = chkActivo.Checked
        End If

        If _esModoEdicion AndAlso estabaActivo AndAlso Not u.Activo Then
            Dim cantActividades As Integer = 0
            Try
                cantActividades = _actividadService.Listar("", u.Id_usuario).Count
            Catch
            End Try

            If cantActividades > 0 Then
                Dim rta = MessageBox.Show("El usuario '" & u.NombreCompleto & "' (DNI: " & If(u.Dni, "-") & " | Email: " & u.Email & ") posee " & cantActividades.ToString() & " actividad(es) agendada(s)." & Environment.NewLine &
                                          "Al desactivarlo se borrarán todas sus actividades agendadas. ¿Desea continuar?",
                                          "Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                If rta <> DialogResult.Yes Then
                    u.Activo = estabaActivo
                    Return
                End If
            End If
        End If

        Dim clave = txtContrasena.Text
        Dim confirmacion = txtConfirmarContrasena.Text

        If Not _esModoEdicion OrElse chkCambiarContrasena.Checked Then
            u.Contrasena = clave
        Else
            u.Contrasena = ""
        End If

        Try
            _usuarioService.Guardar(u, confirmacion)

            Dim accion = If(_esModoEdicion, "modificado", "registrado")
            MessageBox.Show("El usuario '" & u.NombreCompleto & "' fue " & accion & " con éxito.",
                            "Operación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As ValidacionException
            ResaltarCampoConError(ex.Message)
            MessageBox.Show(ex.Message, "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error inesperado al guardar el usuario:" & Environment.NewLine & ex.Message,
                            "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ResaltarCampoConError(mensaje As String)
        Dim msgLower = mensaje.ToLower()

        If msgLower.Contains("dni") Then
            erpValidaciones.SetError(txtDni, mensaje)
            txtDni.Focus()
        ElseIf msgLower.Contains("nombre") AndAlso Not msgLower.Contains("apellido") AndAlso Not msgLower.Contains("mascota") Then
            erpValidaciones.SetError(txtNombre, mensaje)
            txtNombre.Focus()
        ElseIf msgLower.Contains("apellido") Then
            erpValidaciones.SetError(txtApellido, mensaje)
            txtApellido.Focus()
        ElseIf msgLower.Contains("correo") OrElse msgLower.Contains("email") Then
            erpValidaciones.SetError(txtEmail, mensaje)
            txtEmail.Focus()
        ElseIf msgLower.Contains("contraseña") OrElse msgLower.Contains("clave") Then
            erpValidaciones.SetError(txtContrasena, mensaje)
            txtContrasena.Focus()
        ElseIf msgLower.Contains("rol") Then
            erpValidaciones.SetError(cboRol, mensaje)
            cboRol.Focus()
        ElseIf msgLower.Contains("teléfono") OrElse msgLower.Contains("telefono") Then
            erpValidaciones.SetError(txtTelefono, mensaje)
            txtTelefono.Focus()
        ElseIf msgLower.Contains("pregunta") Then
            erpValidaciones.SetError(cboPreguntaSeguridad, mensaje)
            cboPreguntaSeguridad.Focus()
        ElseIf msgLower.Contains("respuesta") Then
            erpValidaciones.SetError(txtRespuestaSeguridad, mensaje)
            txtRespuestaSeguridad.Focus()
        End If
    End Sub

    Private Sub cmdCancelar_Click(sender As Object, e As EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
