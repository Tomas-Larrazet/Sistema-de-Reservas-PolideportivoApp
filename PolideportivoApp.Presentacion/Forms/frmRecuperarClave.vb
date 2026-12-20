Imports System
Imports System.Windows.Forms
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Negocio.Excepciones
Imports PolideportivoApp.Presentacion.Helpers

Public Class frmRecuperarClave
    Private ReadOnly _usuarioService As UsuarioService
    Private _idUsuario As Integer = 0

    Public Sub New()
        _usuarioService = New UsuarioService()
        InitializeComponent()
        ValidacionEntradaHelper.ConfigurarSinEspacios(txtEmail)
    End Sub

    Public Sub New(emailInicial As String)
        _usuarioService = New UsuarioService()
        InitializeComponent()
        ValidacionEntradaHelper.ConfigurarSinEspacios(txtEmail)
        If Not String.IsNullOrEmpty(emailInicial) Then
            txtEmail.Text = emailInicial.Trim()
        End If
    End Sub

    Private Sub frmRecuperarClave_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If Not String.IsNullOrEmpty(txtEmail.Text.Trim()) Then
            cmdBuscarEmail.PerformClick()
        End If
    End Sub

    Private Sub cmdBuscarEmail_Click(sender As Object, e As EventArgs) Handles cmdBuscarEmail.Click
        Try
            Dim email As String = txtEmail.Text.Trim()
            Dim pregunta As String = ""
            Dim nombre As String = ""

            _usuarioService.ObtenerPreguntaSeguridad(email, _idUsuario, pregunta, nombre)

            lblNombreUsuario.Text = "Usuario: " & nombre
            txtPregunta.Text = pregunta
            grpPaso2.Enabled = True
            txtRespuesta.Clear()
            txtNuevaClave.Clear()
            txtConfirmarClave.Clear()
            txtRespuesta.Focus()
            Me.AcceptButton = cmdRestablecer
        Catch ex As ValidacionException
            MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            grpPaso2.Enabled = False
            _idUsuario = 0
            txtEmail.Focus()
        Catch ex As Exception
            MessageBox.Show("Error al buscar el usuario:" & Environment.NewLine & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            grpPaso2.Enabled = False
            _idUsuario = 0
        End Try
    End Sub

    Private Sub cmdRestablecer_Click(sender As Object, e As EventArgs) Handles cmdRestablecer.Click
        Try
            Dim respuesta As String = txtRespuesta.Text.Trim()
            Dim nuevaClave As String = txtNuevaClave.Text
            Dim confirmarClave As String = txtConfirmarClave.Text

            _usuarioService.RestablecerContrasena(_idUsuario, respuesta, nuevaClave, confirmarClave)

            MessageBox.Show("¡Contraseña restablecida exitosamente!" & Environment.NewLine &
                            "Ya puedes iniciar sesión con tu nueva contraseña.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As ValidacionException
            MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Error al restablecer la contraseña:" & Environment.NewLine & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmdCancelar_Click(sender As Object, e As EventArgs) Handles cmdCancelar.Click
        Me.Close()
    End Sub
End Class
