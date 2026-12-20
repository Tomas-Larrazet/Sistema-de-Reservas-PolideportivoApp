Imports System
Imports System.Collections.Generic
Imports System.Windows.Forms
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Negocio.Excepciones
Imports PolideportivoApp.Presentacion.Helpers

Public Class frmNuevaReserva
    Private ReadOnly _reservaService As ReservaService
    Private ReadOnly _canchaService As CanchaService
    Private ReadOnly _dispService As DisponibilidadService
    Private _slotsDisponibles As List(Of Disponibilidad)

    Public Sub New()
        _reservaService = New ReservaService()
        _canchaService = New CanchaService()
        _dispService = New DisponibilidadService()
        InitializeComponent()
    End Sub

    Private Sub frmNuevaReserva_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not SesionActual.EstaAutenticado OrElse SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper() <> "CANCHERO" Then
            MessageBox.Show("Solo los usuarios con rol Canchero están autorizados para crear nuevas reservas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Return
        End If

        ValidacionEntradaHelper.ConfigurarSoloLetras(txtCliente, 100)
        ValidacionEntradaHelper.ConfigurarSoloNumeros(txtTelefono, 15)

        dtpFecha.MinDate = DateTimePicker.MinimumDateTime
        dtpFecha.MaxDate = DateTimePicker.MaximumDateTime
        dtpFecha.Value = DateTime.Today
        dtpFecha.MinDate = DateTime.Today
        dtpFecha.MaxDate = DateTime.Today.AddDays(30)
        CargarCanchas()
    End Sub

    Private Sub CargarCanchas()
        Try
            Dim canchas = _canchaService.Listar("", "Activa")
            cboCancha.DataSource = canchas
            cboCancha.DisplayMember = "Nombre"
            cboCancha.ValueMember = "Id_cancha"
            If canchas.Count > 0 Then
                cboCancha.SelectedIndex = 0
                ActualizarTurnos()
            End If
        Catch ex As Exception
            MessageBox.Show("Error al cargar canchas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmdBuscarTurnos_Click(sender As Object, e As EventArgs) Handles cmdBuscarTurnos.Click
        ActualizarTurnos()
    End Sub

    Private Sub cboCancha_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCancha.SelectedIndexChanged
        If TypeOf cboCancha.SelectedItem Is Cancha Then
            Dim c = DirectCast(cboCancha.SelectedItem, Cancha)
            lblPrecioInfo.Text = "Precio: $" & c.Precio_Hora.ToString("N2") & " / hora"
        End If
        ActualizarTurnos()
    End Sub

    Private Sub dtpFecha_ValueChanged(sender As Object, e As EventArgs) Handles dtpFecha.ValueChanged
        ActualizarTurnos()
    End Sub

    Private Sub ActualizarTurnos()
        If _dispService Is Nothing Then Return
        If cboCancha.SelectedValue Is Nothing Then Return
        Dim idCancha As Integer
        If Not Integer.TryParse(cboCancha.SelectedValue.ToString(), idCancha) OrElse idCancha <= 0 Then Return

        Try
            _slotsDisponibles = _dispService.ObtenerSlotsDisponibles(idCancha, dtpFecha.Value.Date)
            cboTurnos.DataSource = Nothing
            cboTurnos.Items.Clear()

            If _slotsDisponibles Is Nothing OrElse _slotsDisponibles.Count = 0 Then
                cboTurnos.Items.Add("-- No hay turnos disponibles para esta fecha --")
                cboTurnos.SelectedIndex = 0
                cboTurnos.Enabled = False
            Else
                cboTurnos.Enabled = True
                cboTurnos.DataSource = _slotsDisponibles
                cboTurnos.DisplayMember = "HorarioFormateado"
                cboTurnos.ValueMember = "Id_disponibilidad"
                cboTurnos.SelectedIndex = 0
            End If
        Catch ex As ValidacionException
            MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Error al consultar turnos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmdGuardar_Click(sender As Object, e As EventArgs) Handles cmdGuardar.Click
        erpReserva.Clear()

        If Not cboTurnos.Enabled OrElse cboTurnos.SelectedValue Is Nothing Then
            erpReserva.SetError(cboTurnos, "Debe seleccionar un turno disponible.")
            Return
        End If

        Dim cliente = txtCliente.Text.Trim()
        If String.IsNullOrEmpty(cliente) Then
            erpReserva.SetError(txtCliente, "Ingrese el nombre del cliente.")
            txtCliente.Focus()
            Return
        End If

        Dim telefono = txtTelefono.Text.Trim()
        If String.IsNullOrEmpty(telefono) Then
            erpReserva.SetError(txtTelefono, "Ingrese el teléfono de contacto.")
            txtTelefono.Focus()
            Return
        End If

        Dim r As New Reserva()
        r.Nombre_Cliente = cliente
        r.Telefono_Cliente = telefono
        r.Fecha_Reserva = dtpFecha.Value.Date
        r.Id_disponibilidad = Convert.ToInt32(cboTurnos.SelectedValue)

        If TypeOf cboCancha.SelectedItem Is Cancha Then
            Dim canchaSeleccionada = DirectCast(cboCancha.SelectedItem, Cancha)
            r.Monto_Total = canchaSeleccionada.Precio_Hora
        End If

        If Not SesionActual.EstaAutenticado Then
            MessageBox.Show("No hay una sesión activa válida.", "Sesión Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        r.Id_usuario_creador = SesionActual.UsuarioLogueado.Id_usuario
        Dim rolActual As String = SesionActual.UsuarioLogueado.Nombre_Rol

        Try
            Dim nuevoId = _reservaService.Crear(r, rolActual)
            MessageBox.Show("¡Reserva registrada con éxito!" & Environment.NewLine &
                            "Número de Reserva: #" & nuevoId.ToString(),
                            "Reserva Confirmada", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As ValidacionException
            Dim msgLower As String = ex.Message.ToLower()
            If msgLower.Contains("nombre") Then
                erpReserva.SetError(txtCliente, ex.Message)
                txtCliente.Focus()
            ElseIf msgLower.Contains("teléfono") OrElse msgLower.Contains("telefono") Then
                erpReserva.SetError(txtTelefono, ex.Message)
                txtTelefono.Focus()
            ElseIf msgLower.Contains("fecha") OrElse msgLower.Contains("anticipación") OrElse msgLower.Contains("anticipacion") Then
                erpReserva.SetError(dtpFecha, ex.Message)
                dtpFecha.Focus()
            ElseIf msgLower.Contains("turno") OrElse msgLower.Contains("horario") Then
                erpReserva.SetError(cboTurnos, ex.Message)
                cboTurnos.Focus()
            End If
            MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Error al guardar reserva: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmdCancelar_Click(sender As Object, e As EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
