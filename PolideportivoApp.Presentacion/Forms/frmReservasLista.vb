Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Negocio.Excepciones
Imports PolideportivoApp.Presentacion.Helpers

Public Class frmReservasLista
    Private ReadOnly _reservaService As ReservaService
    Private ReadOnly _canchaService As CanchaService
    Private ReadOnly _deporteService As TipoDeporteService
    Private _listaReservas As List(Of Reserva)

    Public Sub New()
        _reservaService = New ReservaService()
        _canchaService = New CanchaService()
        _deporteService = New TipoDeporteService()
        InitializeComponent()
    End Sub

    Private Function EsCancheroActual() As Boolean
        Return SesionActual.EstaAutenticado AndAlso SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper() = "CANCHERO"
    End Function

    Private Sub frmReservasLista_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If SesionActual.EstaAutenticado AndAlso SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper() = "GERENTE" Then
            MessageBox.Show("El perfil Gerente no tiene acceso al historial de reservas; utilice la sección Reportes y Estadísticas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Return
        End If

        ValidacionEntradaHelper.ConfigurarSoloLetras(txtFiltroCliente, 100)
        AplicarPermisosRol()
        InicializarRangoFechas()
        cboFiltroEstado.SelectedIndex = 0
        CargarDeportes()
        CargarCanchas()
        CargarReservas()
    End Sub

    Private Sub InicializarRangoFechas()
        dtpDesde.MinDate = DateTimePicker.MinimumDateTime
        dtpHasta.MinDate = DateTimePicker.MinimumDateTime

        If EsCancheroActual() Then
            dtpDesde.Value = DateTime.Today
            dtpHasta.Value = DateTime.Today.AddDays(30)
            dtpDesde.MinDate = DateTime.Today
            dtpHasta.MinDate = DateTime.Today
        Else
            dtpDesde.Value = DateTime.Today.AddDays(-7)
            dtpHasta.Value = DateTime.Today.AddDays(30)
        End If
    End Sub

    Private Sub AplicarPermisosRol()
        Dim esCanchero As Boolean = EsCancheroActual()
        cmdNuevo.Visible = esCanchero
        cmdNuevo.Enabled = esCanchero

        If esCanchero Then
            lblTituloHeader.Text = "Control de Reservas Vigentes"
            lblDescripcionHeader.Text = "Registro y gestión de turnos desde hoy en adelante"
            cmdConfirmar.Location = New Point(262, 10)
            cmdEfectuada.Location = New Point(368, 10)
            cmdCancelarReserva.Location = New Point(494, 10)
        Else
            lblTituloHeader.Text = "Gestión e Historial de Reservas"
            lblDescripcionHeader.Text = "Consulta de historial completo y seguimiento de reservas de canchas deportivas"
            cmdConfirmar.Location = New Point(160, 10)
            cmdEfectuada.Location = New Point(266, 10)
            cmdCancelarReserva.Location = New Point(392, 10)
        End If
    End Sub

    Private Sub CargarDeportes()
        Try
            Dim deportes = _deporteService.ListarTodos()
            Dim listaCombo As New List(Of TipoDeporte)()
            Dim dTodos As New TipoDeporte()
            dTodos.Id_tipo_deporte = 0
            dTodos.Nombre = "-- Todos --"
            listaCombo.Add(dTodos)
            listaCombo.AddRange(deportes)

            RemoveHandler cboFiltroDeporte.SelectedIndexChanged, AddressOf cboFiltroDeporte_SelectedIndexChanged
            cboFiltroDeporte.DataSource = listaCombo
            cboFiltroDeporte.DisplayMember = "Nombre"
            cboFiltroDeporte.ValueMember = "Id_tipo_deporte"
            cboFiltroDeporte.SelectedIndex = 0
            AddHandler cboFiltroDeporte.SelectedIndexChanged, AddressOf cboFiltroDeporte_SelectedIndexChanged
        Catch ex As Exception
            MessageBox.Show("Error al cargar deportes: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cboFiltroDeporte_SelectedIndexChanged(sender As Object, e As EventArgs)
        CargarCanchas()
    End Sub

    Private Sub CargarCanchas()
        Try
            Dim idDeporte As Integer = 0
            If cboFiltroDeporte.SelectedValue IsNot Nothing Then
                Integer.TryParse(cboFiltroDeporte.SelectedValue.ToString(), idDeporte)
            End If

            Dim canchas = _canchaService.Listar("", "", idDeporte)
            Dim listaCombo As New List(Of Cancha)()
            Dim cTodas As New Cancha()
            cTodas.Id_cancha = 0
            cTodas.Nombre = "-- Todas las Canchas --"
            listaCombo.Add(cTodas)
            listaCombo.AddRange(canchas)

            cboFiltroCancha.DataSource = listaCombo
            cboFiltroCancha.DisplayMember = "Nombre"
            cboFiltroCancha.ValueMember = "Id_cancha"
            cboFiltroCancha.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar canchas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargarReservas()
        Try
            ' Auto-efectuar reservas vencidas antes de cargar
            _reservaService.AutoEfectuarVencidas()

            If dtpDesde.Value.Date > dtpHasta.Value.Date Then
                MessageBox.Show("La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.", "Filtro de Fechas", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim estado As String = ""
            If cboFiltroEstado.SelectedIndex > 0 Then
                estado = cboFiltroEstado.SelectedItem.ToString()
            End If

            Dim idDeporte As Integer = 0
            If cboFiltroDeporte.SelectedValue IsNot Nothing Then
                Integer.TryParse(cboFiltroDeporte.SelectedValue.ToString(), idDeporte)
            End If

            Dim idCancha As Integer = 0
            If cboFiltroCancha.SelectedValue IsNot Nothing Then
                Integer.TryParse(cboFiltroCancha.SelectedValue.ToString(), idCancha)
            End If

            Dim cliente As String = txtFiltroCliente.Text.Trim()
            Dim rolActual As String = If(SesionActual.EstaAutenticado, SesionActual.UsuarioLogueado.Nombre_Rol, "")
            Dim fechaDesdeConsulta As DateTime = If(EsCancheroActual() AndAlso dtpDesde.Value.Date < DateTime.Today, DateTime.Today, dtpDesde.Value.Date)

            _listaReservas = _reservaService.ListarHistorial(estado, fechaDesdeConsulta, dtpHasta.Value.Date, idCancha, cliente, idDeporte, rolActual)
            dgvReservas.DataSource = Nothing
            dgvReservas.AutoGenerateColumns = False
            dgvReservas.DataSource = _listaReservas

            lblTotalRegistros.Text = "Total de reservas: " & _listaReservas.Count.ToString()
            ActualizarEstadoBotones()
        Catch ex As Exception
            MessageBox.Show("Error al cargar reservas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ActualizarEstadoBotones()
        Dim haySeleccion As Boolean = dgvReservas.SelectedRows.Count > 0
        cmdConfirmar.Enabled = False
        cmdEfectuada.Enabled = False
        cmdCancelarReserva.Enabled = False

        If haySeleccion Then
            Dim r = CType(dgvReservas.SelectedRows(0).DataBoundItem, Reserva)
            If r IsNot Nothing Then
                If r.Estado = "Pendiente" Then
                    cmdConfirmar.Enabled = True
                    cmdCancelarReserva.Enabled = True
                ElseIf r.Estado = "Confirmada" Then
                    cmdEfectuada.Enabled = True
                    cmdCancelarReserva.Enabled = True
                End If
            End If
        End If
    End Sub

    Private Sub cmdBuscar_Click(sender As Object, e As EventArgs) Handles cmdBuscar.Click
        CargarReservas()
    End Sub

    Private Sub cmdLimpiar_Click(sender As Object, e As EventArgs) Handles cmdLimpiar.Click
        InicializarRangoFechas()
        cboFiltroEstado.SelectedIndex = 0
        cboFiltroDeporte.SelectedIndex = 0
        cboFiltroCancha.SelectedIndex = 0
        txtFiltroCliente.Clear()
        CargarReservas()
    End Sub

    Private Sub dgvReservas_SelectionChanged(sender As Object, e As EventArgs) Handles dgvReservas.SelectionChanged
        ActualizarEstadoBotones()
    End Sub

    Private Sub cmdNuevo_Click(sender As Object, e As EventArgs) Handles cmdNuevo.Click
        If Not SesionActual.EstaAutenticado OrElse SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper() <> "CANCHERO" Then
            MessageBox.Show("Solo los usuarios con rol Canchero están autorizados para crear nuevas reservas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using frm As New frmNuevaReserva()
            If frm.ShowDialog(Me) = DialogResult.OK Then
                CargarReservas()
            End If
        End Using
    End Sub

    Private Sub cmdConfirmar_Click(sender As Object, e As EventArgs) Handles cmdConfirmar.Click
        CambiarEstadoReserva("Confirmada", "¿Confirmar la reserva seleccionada?")
    End Sub

    Private Sub cmdEfectuada_Click(sender As Object, e As EventArgs) Handles cmdEfectuada.Click
        CambiarEstadoReserva("Efectuada", "¿Marcar la reserva como efectuada (concluida)?")
    End Sub

    Private Sub cmdCancelarReserva_Click(sender As Object, e As EventArgs) Handles cmdCancelarReserva.Click
        CambiarEstadoReserva("Cancelada", "¿Está seguro de cancelar esta reserva? El turno quedará liberado.")
    End Sub

    Private Sub CambiarEstadoReserva(nuevoEstado As String, mensajePregunta As String)
        If dgvReservas.SelectedRows.Count = 0 Then Return
        Dim r = CType(dgvReservas.SelectedRows(0).DataBoundItem, Reserva)
        If r Is Nothing Then Return

        Dim detalleReserva As String = "N° Reserva: #" & r.Id_reserva.ToString() & Environment.NewLine &
                                       "Cliente: " & r.Nombre_Cliente & " (Tel: " & r.Telefono_Cliente & ")" & Environment.NewLine &
                                       "Cancha: " & r.NombreCancha & " (" & r.TipoDeporte & ")" & Environment.NewLine &
                                       "Fecha y horario: " & r.Fecha_Reserva.ToString("dd/MM/yyyy") & " | " & r.HorarioFormateado & Environment.NewLine &
                                       "Monto total: $" & r.Monto_Total.ToString("N2") & Environment.NewLine &
                                       "Estado actual: " & r.Estado

        Dim icono = If(nuevoEstado = "Cancelada", MessageBoxIcon.Warning, MessageBoxIcon.Question)
        Dim rta = MessageBox.Show(mensajePregunta & Environment.NewLine & Environment.NewLine & detalleReserva,
                                  "Confirmación", MessageBoxButtons.YesNo, icono, MessageBoxDefaultButton.Button2)
        If rta = DialogResult.Yes Then
            Try
                Dim rol = If(SesionActual.EstaAutenticado, SesionActual.UsuarioLogueado.Nombre_Rol, "")
                _reservaService.CambiarEstado(r.Id_reserva, nuevoEstado, rol)
                MessageBox.Show("Estado actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CargarReservas()
            Catch ex As ValidacionException
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                MessageBox.Show("Error al cambiar estado: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub cmdActualizar_Click(sender As Object, e As EventArgs) Handles cmdActualizar.Click
        CargarReservas()
    End Sub

    Private Sub cmdCerrar_Click(sender As Object, e As EventArgs) Handles cmdCerrar.Click
        Me.Close()
    End Sub
End Class
