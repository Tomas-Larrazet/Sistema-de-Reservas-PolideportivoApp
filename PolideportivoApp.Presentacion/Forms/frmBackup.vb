Imports System
Imports System.IO
Imports System.Windows.Forms
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Negocio.Excepciones
Imports PolideportivoApp.Presentacion.Helpers

Public Class frmBackup
    Private ReadOnly _backupService As BackupService

    Public Sub New()
        _backupService = New BackupService()
        InitializeComponent()
    End Sub

    Private Sub frmBackup_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ValidacionEntradaHelper.ConfigurarNombreArchivo(txtNombreArchivo)
        Dim carpetaPredeterminada = Path.Combine("C:\Users\Public", "Backups_Polideportivo")
        txtRutaCarpeta.Text = carpetaPredeterminada
        txtNombreArchivo.Text = "PolideportivoDB_Backup_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".bak"
        txtDescripcion.Clear()
        txtClaveAdmin.Clear()
        txtClaveGerente.Clear()

        AgregarLog("Módulo de copias de seguridad iniciado.")
        If SesionActual.EstaAutenticado Then
            AgregarLog("Usuario autenticado: " & SesionActual.UsuarioLogueado.NombreCompleto & " (" & SesionActual.UsuarioLogueado.Nombre_Rol & ")")
        End If

        CargarHistorial()
    End Sub

    Private Sub CargarHistorial()
        Try
            Dim lista = _backupService.ListarHistorial()
            dgvHistorial.DataSource = Nothing
            dgvHistorial.AutoGenerateColumns = False
            dgvHistorial.DataSource = lista
        Catch ex As Exception
            AgregarLog("Error al cargar historial: " & ex.Message)
        End Try
    End Sub

    Private Sub AgregarLog(mensaje As String)
        Dim horaStr As String = DateTime.Now.ToString("HH:mm:ss")
        Dim linea As String = "[" & horaStr & "] " & mensaje
        txtLog.AppendText(linea & Environment.NewLine)
    End Sub

    Private Sub chkMostrarClave_CheckedChanged(sender As Object, e As EventArgs) Handles chkMostrarClave.CheckedChanged
        txtClaveAdmin.UseSystemPasswordChar = Not chkMostrarClave.Checked
    End Sub

    Private Sub chkMostrarClaveGerente_CheckedChanged(sender As Object, e As EventArgs) Handles chkMostrarClaveGerente.CheckedChanged
        txtClaveGerente.UseSystemPasswordChar = Not chkMostrarClaveGerente.Checked
    End Sub

    Private Sub cmdSeleccionarCarpeta_Click(sender As Object, e As EventArgs) Handles cmdSeleccionarCarpeta.Click
        Using fbd As New FolderBrowserDialog()
            fbd.Description = "Seleccione la carpeta de destino para el archivo .bak"
            fbd.ShowNewFolderButton = True
            If Directory.Exists(txtRutaCarpeta.Text) Then
                fbd.SelectedPath = txtRutaCarpeta.Text
            End If
            If fbd.ShowDialog(Me) = DialogResult.OK Then
                txtRutaCarpeta.Text = fbd.SelectedPath
            End If
        End Using
    End Sub

    Private Sub cmdIniciarBackup_Click(sender As Object, e As EventArgs) Handles cmdIniciarBackup.Click
        Dim carpeta = txtRutaCarpeta.Text.Trim()
        Dim nombre = txtNombreArchivo.Text.Trim()
        Dim descripcion = txtDescripcion.Text.Trim()
        Dim claveAdmin = txtClaveAdmin.Text
        Dim claveGerente = txtClaveGerente.Text

        If String.IsNullOrEmpty(carpeta) Then
            MessageBox.Show("Debe especificar la carpeta de destino.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtRutaCarpeta.Focus()
            Return
        End If

        If String.IsNullOrEmpty(nombre) Then
            MessageBox.Show("Debe ingresar el nombre del archivo de backup.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNombreArchivo.Focus()
            Return
        End If

        If String.IsNullOrEmpty(descripcion) Then
            MessageBox.Show("Debe ingresar una descripción del motivo por el cual se realiza este respaldo.", "Campo Obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDescripcion.Focus()
            Return
        End If

        If descripcion.Length < 5 Then
            MessageBox.Show("La descripción del motivo debe contener al menos 5 caracteres explicativos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDescripcion.Focus()
            Return
        End If

        If String.IsNullOrEmpty(claveAdmin) Then
            MessageBox.Show("Debe ingresar la contraseña de Administrador para confirmar y autorizar el respaldo.", "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtClaveAdmin.Focus()
            Return
        End If

        If String.IsNullOrEmpty(claveGerente) Then
            MessageBox.Show("Debe ingresar la contraseña de Gerente para la co-autorización requerida.", "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtClaveGerente.Focus()
            Return
        End If

        If Not nombre.EndsWith(".bak", StringComparison.OrdinalIgnoreCase) Then
            nombre &= ".bak"
            txtNombreArchivo.Text = nombre
        End If

        Dim rutaCompleta = Path.Combine(carpeta, nombre)
        Dim idUsuario = If(SesionActual.EstaAutenticado, SesionActual.UsuarioLogueado.Id_usuario, 0)
        Dim rolActual = If(SesionActual.EstaAutenticado, SesionActual.UsuarioLogueado.Nombre_Rol, "")

        cmdIniciarBackup.Enabled = False
        cmdRestaurarBackup.Enabled = False
        cmdSeleccionarCarpeta.Enabled = False
        txtRutaCarpeta.Enabled = False
        txtNombreArchivo.Enabled = False
        txtDescripcion.Enabled = False
        txtClaveAdmin.Enabled = False
        txtClaveGerente.Enabled = False
        prgProgreso.Style = ProgressBarStyle.Marquee
        lblEstado.Text = "Verificando credenciales (Admin + Gerente) y generando copia de seguridad..."
        lblEstado.ForeColor = System.Drawing.Color.DarkBlue
        Application.DoEvents()

        Try
            AgregarLog("Validando doble autorización de seguridad (Administrador + Gerente)...")
            _backupService.RealizarBackup(rutaCompleta, idUsuario, claveAdmin, claveGerente, descripcion, rolActual)

            prgProgreso.Style = ProgressBarStyle.Continuous
            prgProgreso.Value = 100
            lblEstado.Text = "¡Copia de seguridad co-autorizada y completada con éxito!"
            lblEstado.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96)

            Dim fi As New FileInfo(rutaCompleta)
            Dim tamMb As Double = If(fi.Exists, fi.Length / (1024.0 * 1024.0), 0)

            AgregarLog("Copia generada exitosamente. Tamaño: " & tamMb.ToString("F2") & " MB.")
            AgregarLog("Motivo registrado: " & descripcion)
            MessageBox.Show("La copia de seguridad fue co-autorizada y realizada exitosamente." & Environment.NewLine & Environment.NewLine &
                            "Ubicación: " & rutaCompleta & Environment.NewLine &
                            "Tamaño: " & tamMb.ToString("F2") & " MB" & Environment.NewLine &
                            "Motivo: " & descripcion,
                            "Copia de Seguridad Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Limpiar claves y descripción, actualizar nombre y recargar historial
            txtClaveAdmin.Clear()
            txtClaveGerente.Clear()
            txtDescripcion.Clear()
            txtNombreArchivo.Text = "PolideportivoDB_Backup_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".bak"
            CargarHistorial()

        Catch ex As ValidacionException
            prgProgreso.Style = ProgressBarStyle.Continuous
            prgProgreso.Value = 0
            lblEstado.Text = "Validación fallida: " & ex.Message
            lblEstado.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60)
            AgregarLog("RECHAZADO: " & ex.Message)
            MessageBox.Show(ex.Message, "Seguridad / Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            If ex.Message.ToLower().Contains("gerente") Then
                txtClaveGerente.SelectAll()
                txtClaveGerente.Focus()
            Else
                txtClaveAdmin.SelectAll()
                txtClaveAdmin.Focus()
            End If
        Catch ex As Exception
            prgProgreso.Style = ProgressBarStyle.Continuous
            prgProgreso.Value = 0
            lblEstado.Text = "Error al realizar la copia de seguridad."
            lblEstado.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60)
            AgregarLog("ERROR: " & ex.Message)
            MessageBox.Show("Ocurrió un error inesperado al realizar la copia de seguridad:" & Environment.NewLine & ex.Message,
                            "Error de Backup", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            cmdIniciarBackup.Enabled = True
            cmdRestaurarBackup.Enabled = True
            cmdSeleccionarCarpeta.Enabled = True
            txtRutaCarpeta.Enabled = True
            txtNombreArchivo.Enabled = True
            txtDescripcion.Enabled = True
            txtClaveAdmin.Enabled = True
            txtClaveGerente.Enabled = True
        End Try
    End Sub

    Private Sub cmdRestaurarBackup_Click(sender As Object, e As EventArgs) Handles cmdRestaurarBackup.Click
        Dim rolActual = If(SesionActual.EstaAutenticado, SesionActual.UsuarioLogueado.Nombre_Rol, "")
        If rolActual.ToUpper() <> "ADMINISTRADOR" AndAlso rolActual.ToUpper() <> "GERENTE" Then
            MessageBox.Show("Solo el Administrador o el Gerente pueden restaurar copias de seguridad.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim claveAdmin = txtClaveAdmin.Text
        Dim claveGerente = txtClaveGerente.Text

        If String.IsNullOrEmpty(claveAdmin) Then
            MessageBox.Show("Debe ingresar la contraseña de Administrador para autorizar la restauración.", "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtClaveAdmin.Focus()
            Return
        End If

        If String.IsNullOrEmpty(claveGerente) Then
            MessageBox.Show("Debe ingresar la contraseña de Gerente para co-autorizar la restauración.", "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtClaveGerente.Focus()
            Return
        End If

        Dim rutaSeleccionada As String = ""
        Using ofd As New OpenFileDialog()
            ofd.Title = "Seleccionar archivo de respaldo (.bak) para restaurar"
            ofd.Filter = "Archivos de Backup SQL Server (*.bak)|*.bak"
            ofd.CheckFileExists = True
            If Directory.Exists(txtRutaCarpeta.Text.Trim()) Then
                ofd.InitialDirectory = txtRutaCarpeta.Text.Trim()
            End If
            If ofd.ShowDialog(Me) <> DialogResult.OK Then Return
            rutaSeleccionada = ofd.FileName
        End Using

        Dim fiSel As New FileInfo(rutaSeleccionada)
        Dim tamMb As Double = If(fiSel.Exists, fiSel.Length / (1024.0 * 1024.0), 0)
        Dim rta = MessageBox.Show("ATENCIÓN: Esta operación reemplazará TODA la base de datos actual 'PolideportivoDB' con el contenido del respaldo seleccionado." & Environment.NewLine & Environment.NewLine &
                                  "Archivo: " & fiSel.Name & Environment.NewLine &
                                  "Ubicación: " & rutaSeleccionada & Environment.NewLine &
                                  "Tamaño: " & tamMb.ToString("F2") & " MB" & Environment.NewLine & Environment.NewLine &
                                  "¿Está seguro de que desea restaurar la base de datos?",
                                  "Confirmar Restauración", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
        If rta <> DialogResult.Yes Then Return

        Dim idUsuario = If(SesionActual.EstaAutenticado, SesionActual.UsuarioLogueado.Id_usuario, 0)

        cmdIniciarBackup.Enabled = False
        cmdRestaurarBackup.Enabled = False
        cmdSeleccionarCarpeta.Enabled = False
        txtRutaCarpeta.Enabled = False
        txtNombreArchivo.Enabled = False
        txtDescripcion.Enabled = False
        txtClaveAdmin.Enabled = False
        txtClaveGerente.Enabled = False
        prgProgreso.Style = ProgressBarStyle.Marquee
        lblEstado.Text = "Verificando credenciales (Admin + Gerente) y restaurando base de datos..."
        lblEstado.ForeColor = System.Drawing.Color.DarkBlue
        Application.DoEvents()

        Try
            AgregarLog("Validando doble autorización para restauración (Admin + Gerente)...")
            _backupService.RestaurarBackup(rutaSeleccionada, idUsuario, claveAdmin, claveGerente, rolActual)

            prgProgreso.Style = ProgressBarStyle.Continuous
            prgProgreso.Value = 100
            lblEstado.Text = "¡Base de datos restaurada con éxito!"
            lblEstado.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96)

            AgregarLog("RESTAURACIÓN EXITOSA desde: " & rutaSeleccionada)
            MessageBox.Show("La base de datos fue restaurada exitosamente desde:" & Environment.NewLine & rutaSeleccionada,
                            "Restauración Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)

            txtClaveAdmin.Clear()
            txtClaveGerente.Clear()
            CargarHistorial()
        Catch ex As ValidacionException
            prgProgreso.Style = ProgressBarStyle.Continuous
            prgProgreso.Value = 0
            lblEstado.Text = "Validación fallida: " & ex.Message
            lblEstado.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60)
            AgregarLog("RESTAURACIÓN RECHAZADA: " & ex.Message)
            MessageBox.Show(ex.Message, "Seguridad / Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            prgProgreso.Style = ProgressBarStyle.Continuous
            prgProgreso.Value = 0
            lblEstado.Text = "Error al restaurar la base de datos."
            lblEstado.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60)
            AgregarLog("ERROR RESTAURACIÓN: " & ex.Message)
            MessageBox.Show("Ocurrió un error al restaurar la base de datos:" & Environment.NewLine & ex.Message,
                            "Error de Restauración", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            cmdIniciarBackup.Enabled = True
            cmdRestaurarBackup.Enabled = True
            cmdSeleccionarCarpeta.Enabled = True
            txtRutaCarpeta.Enabled = True
            txtNombreArchivo.Enabled = True
            txtDescripcion.Enabled = True
            txtClaveAdmin.Enabled = True
            txtClaveGerente.Enabled = True
        End Try
    End Sub

    Private Sub cmdCerrar_Click(sender As Object, e As EventArgs) Handles cmdCerrar.Click
        Me.Close()
    End Sub
End Class