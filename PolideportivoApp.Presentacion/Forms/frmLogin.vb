Imports System
Imports System.Windows.Forms
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Negocio.Excepciones
Imports PolideportivoApp.Presentacion.Helpers

Public Class frmLogin
    Private ReadOnly _usuarioService As UsuarioService

    Public Sub New()
        _usuarioService = New UsuarioService()
        InitializeComponent()
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ValidacionEntradaHelper.ConfigurarSinEspacios(txtEmail)
        txtEmail.Text = "usuario@polideportivo.com"
        txtContrasena.Text = "usuario123"
        txtEmail.Select()
    End Sub

    Private Sub cmdIngresar_Click(sender As Object, e As EventArgs) Handles cmdIngresar.Click
        erpLogin.Clear()

        Dim email = txtEmail.Text.Trim()
        Dim pass = txtContrasena.Text

        If String.IsNullOrEmpty(email) Then
            erpLogin.SetError(txtEmail, "Ingrese su correo electrónico.")
            txtEmail.Focus()
            Return
        End If

        If String.IsNullOrEmpty(pass) Then
            erpLogin.SetError(txtContrasena, "Ingrese su contraseña.")
            txtContrasena.Focus()
            Return
        End If

        Try
            Dim usuarioLogueado = _usuarioService.IniciarSesion(email, pass)
            SesionActual.UsuarioLogueado = usuarioLogueado

            MessageBox.Show("¡Bienvenido al sistema, " & usuarioLogueado.Nombre & " " & usuarioLogueado.Apellido & "!" & Environment.NewLine &
                            "Rol: [" & usuarioLogueado.Nombre_Rol & "]",
                            "Acceso Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As ValidacionException
            MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtContrasena.SelectAll()
            txtContrasena.Focus()
        Catch ex As Exception
            MessageBox.Show("Ocurrió un error al intentar conectarse al sistema:" & Environment.NewLine & ex.Message &
                            Environment.NewLine & Environment.NewLine &
                            "Consejo: Verifique que el servicio 'SQL Server (SQLEXPRESS)' esté iniciado en Windows Services.",
                            "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmdCancelar_Click(sender As Object, e As EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub chkVerContrasena_CheckedChanged(sender As Object, e As EventArgs) Handles chkVerContrasena.CheckedChanged
        txtContrasena.UseSystemPasswordChar = Not chkVerContrasena.Checked
    End Sub

    Private Sub lnkRecuperarClave_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkRecuperarClave.LinkClicked
        Using frm As New frmRecuperarClave(txtEmail.Text.Trim())
            If frm.ShowDialog(Me) = DialogResult.OK Then
                txtContrasena.Clear()
                txtContrasena.Focus()
            End If
        End Using
    End Sub
End Class
