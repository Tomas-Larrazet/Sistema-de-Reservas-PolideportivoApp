Imports System
Imports System.Globalization
Imports System.Windows.Forms
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Negocio.Excepciones
Imports PolideportivoApp.Presentacion.Helpers

Public Class frmCanchaAE
    Private ReadOnly _canchaService As CanchaService
    Private ReadOnly _tipoDeporteService As TipoDeporteService
    Private _idCancha As Integer = 0
    Private _canchaActual As Cancha

    Public Sub New()
        _canchaService = New CanchaService()
        _tipoDeporteService = New TipoDeporteService()
        InitializeComponent()
    End Sub

    Public Sub New(idCancha As Integer)
        Me.New()
        _idCancha = idCancha
    End Sub

    Private Sub frmCanchaAE_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ValidacionEntradaHelper.ConfigurarTituloAlfanumerico(txtNombre, 100)
        ValidacionEntradaHelper.ConfigurarDecimalPositivo(txtPrecioHora, 2, 12)

        CargarTiposDeporte()
        cboEstado.SelectedIndex = 0

        If _idCancha > 0 Then
            lblTituloHeader.Text = "Modificar Cancha"
            Me.Text = "Modificar Cancha #" & _idCancha.ToString()
            CargarDatosCancha()
        Else
            lblTituloHeader.Text = "Nueva Cancha"
            Me.Text = "Nueva Cancha"
        End If
    End Sub

    Private Sub CargarTiposDeporte()
        If _tipoDeporteService Is Nothing Then Return
        Try
            Dim deportes = _tipoDeporteService.ListarTodos()
            cboDeporte.DataSource = deportes
            cboDeporte.DisplayMember = "Nombre"
            cboDeporte.ValueMember = "Id_tipo_deporte"
            If deportes.Count > 0 Then cboDeporte.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar deportes:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargarDatosCancha()
        If _canchaService Is Nothing Then Return
        Try
            _canchaActual = _canchaService.ObtenerPorId(_idCancha)
            If _canchaActual IsNot Nothing Then
                txtNombre.Text = _canchaActual.Nombre
                cboDeporte.SelectedValue = _canchaActual.Id_tipo_deporte
                txtPrecioHora.Text = _canchaActual.Precio_Hora.ToString("0.##", CultureInfo.CurrentCulture)
                txtUbicacion.Text = If(_canchaActual.Ubicacion, "")
                txtDescripcion.Text = If(_canchaActual.Descripcion, "")
                cboEstado.SelectedItem = _canchaActual.Estado
            End If
        Catch ex As Exception
            MessageBox.Show("Error al cargar datos de la cancha:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmdGuardar_Click(sender As Object, e As EventArgs) Handles cmdGuardar.Click
        erpCancha.Clear()

        Dim cancha As Cancha
        If _idCancha > 0 AndAlso _canchaActual IsNot Nothing Then
            cancha = _canchaActual
        Else
            cancha = New Cancha()
        End If

        cancha.Nombre = txtNombre.Text.Trim()
        If cboDeporte.SelectedValue IsNot Nothing Then
            Dim idDep As Integer
            If Integer.TryParse(cboDeporte.SelectedValue.ToString(), idDep) Then
                cancha.Id_tipo_deporte = idDep
            End If
        End If

        Dim textoPrecio As String = txtPrecioHora.Text.Replace("$", "").Trim()
        ' Normalizar separador decimal para soportar coma y punto
        Dim precio As Decimal = 0
        Dim parseadoOk As Boolean = Decimal.TryParse(textoPrecio, NumberStyles.Any, CultureInfo.CurrentCulture, precio)
        If Not parseadoOk Then
            parseadoOk = Decimal.TryParse(textoPrecio, NumberStyles.Any, CultureInfo.InvariantCulture, precio)
        End If

        If parseadoOk AndAlso precio > 0 Then
            cancha.Precio_Hora = precio
        Else
            erpCancha.SetError(txtPrecioHora, "Ingrese un precio por hora válido mayor a 0.")
            txtPrecioHora.Focus()
            Return
        End If

        cancha.Ubicacion = txtUbicacion.Text.Trim()
        cancha.Descripcion = txtDescripcion.Text.Trim()
        cancha.Estado = If(cboEstado.SelectedItem IsNot Nothing, cboEstado.SelectedItem.ToString(), "Activa")

        Try
            _canchaService.Guardar(cancha)
            MessageBox.Show("Cancha guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As ValidacionException
            Dim msgLower As String = ex.Message.ToLower()
            If msgLower.Contains("nombre") OrElse msgLower.Contains("existe una cancha") Then
                erpCancha.SetError(txtNombre, ex.Message)
                txtNombre.Focus()
            ElseIf msgLower.Contains("deporte") Then
                erpCancha.SetError(cboDeporte, ex.Message)
                cboDeporte.Focus()
            ElseIf msgLower.Contains("precio") Then
                erpCancha.SetError(txtPrecioHora, ex.Message)
                txtPrecioHora.Focus()
            ElseIf msgLower.Contains("ubicación") OrElse msgLower.Contains("ubicacion") Then
                erpCancha.SetError(txtUbicacion, ex.Message)
                txtUbicacion.Focus()
            End If
            MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Error al guardar la cancha:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmdCancelar_Click(sender As Object, e As EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
