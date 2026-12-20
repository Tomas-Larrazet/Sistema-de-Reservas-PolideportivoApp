Imports System
Imports System.Collections.Generic
Imports System.Windows.Forms
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Negocio.Excepciones
Imports PolideportivoApp.Presentacion.Helpers

Public Class frmActividadesLista
    Private ReadOnly _actividadService As ActividadService
    Private ReadOnly _canchaService As CanchaService
    Private ReadOnly _deporteService As TipoDeporteService
    Private _listaActividades As List(Of Actividad)

    Public Sub New()
        _actividadService = New ActividadService()
        _canchaService = New CanchaService()
        _deporteService = New TipoDeporteService()
        InitializeComponent()
    End Sub

    Private Sub frmActividadesLista_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDeportes()
        CargarCanchas()
        cboFiltroEstado.SelectedIndex = 0
        CargarActividades()
        AplicarPermisosRol()
    End Sub

    Private Sub AplicarPermisosRol()
        Dim rol As String = If(SesionActual.UsuarioLogueado IsNot Nothing, SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper(), "")
        Dim esProfesor As Boolean = (rol = "PROFESOR")

        ' Solo los profesores pueden crear nuevas actividades
        cmdNueva.Visible = esProfesor
        cmdNueva.Enabled = esProfesor

        If rol = "CANCHERO" Then
            ' Canchero solo puede ver la agenda
            cmdModificar.Visible = False
            cmdCancelarActividad.Visible = False
        ElseIf Not esProfesor Then
            ' Administrador / Gerente: pueden consultar, modificar o cancelar/reactivar, pero no crear
            cmdModificar.Visible = True
            cmdCancelarActividad.Visible = True
            cmdModificar.Location = New System.Drawing.Point(160, 10)
            cmdCancelarActividad.Location = New System.Drawing.Point(266, 10)
        Else
            ' Profesor: gestiona sus propias actividades (incluyendo crear)
            cmdModificar.Visible = True
            cmdCancelarActividad.Visible = True
            cmdModificar.Location = New System.Drawing.Point(242, 10)
            cmdCancelarActividad.Location = New System.Drawing.Point(348, 10)
        End If
    End Sub

    Private Sub CargarDeportes()
        Try
            Dim deportes = _deporteService.ListarTodos()
            Dim listaCombo As New List(Of TipoDeporte)()
            Dim dTodos As New TipoDeporte()
            dTodos.Id_tipo_deporte = 0
            dTodos.Nombre = "-- Todos los Deportes --"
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

    Public Sub CargarActividades()
        Try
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

            Dim idProfesor As Integer = 0
            If SesionActual.UsuarioLogueado IsNot Nothing AndAlso SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper() = "PROFESOR" Then
                idProfesor = SesionActual.UsuarioLogueado.Id_usuario
            End If

            _listaActividades = _actividadService.Listar(estado, idProfesor, idCancha, idDeporte)
            dgvActividades.DataSource = Nothing
            dgvActividades.AutoGenerateColumns = False
            dgvActividades.DataSource = _listaActividades

            lblTotalRegistros.Text = "Total de actividades: " & _listaActividades.Count.ToString()
            ActualizarBotones()
        Catch ex As Exception
            MessageBox.Show("Error al cargar actividades: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ActualizarBotones()
        Dim haySeleccion As Boolean = dgvActividades.SelectedRows.Count > 0
        cmdModificar.Enabled = haySeleccion
        cmdCancelarActividad.Enabled = False

        If haySeleccion Then
            Dim a = CType(dgvActividades.SelectedRows(0).DataBoundItem, Actividad)
            If a IsNot Nothing Then
                If a.Estado = "Activa" Then
                    cmdCancelarActividad.Enabled = True
                    cmdCancelarActividad.Text = "Cancelar Actividad"
                    cmdCancelarActividad.BackColor = System.Drawing.Color.FromArgb(231, 76, 60)
                ElseIf a.Estado = "Cancelada" Then
                    cmdCancelarActividad.Enabled = True
                    cmdCancelarActividad.Text = "Reactivar Actividad"
                    cmdCancelarActividad.BackColor = System.Drawing.Color.FromArgb(41, 128, 185)
                Else
                    cmdCancelarActividad.Enabled = False
                    cmdCancelarActividad.Text = "Cancelar Actividad"
                    cmdCancelarActividad.BackColor = System.Drawing.Color.FromArgb(231, 76, 60)
                End If
            End If
        End If
    End Sub

    Private Sub cmdBuscar_Click(sender As Object, e As EventArgs) Handles cmdBuscar.Click
        CargarActividades()
    End Sub

    Private Sub cmdLimpiar_Click(sender As Object, e As EventArgs) Handles cmdLimpiar.Click
        cboFiltroDeporte.SelectedIndex = 0
        cboFiltroCancha.SelectedIndex = 0
        cboFiltroEstado.SelectedIndex = 0
        CargarActividades()
    End Sub

    Private Sub dgvActividades_SelectionChanged(sender As Object, e As EventArgs) Handles dgvActividades.SelectionChanged
        ActualizarBotones()
    End Sub

    Private Sub cmdNueva_Click(sender As Object, e As EventArgs) Handles cmdNueva.Click
        If Not SesionActual.EstaAutenticado OrElse SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper() <> "PROFESOR" Then
            MessageBox.Show("Solo los usuarios con rol Profesor están autorizados para crear nuevas actividades.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using frm As New frmActividadAE()
            If frm.ShowDialog(Me) = DialogResult.OK Then
                CargarActividades()
            End If
        End Using
    End Sub

    Private Sub cmdModificar_Click(sender As Object, e As EventArgs) Handles cmdModificar.Click
        If dgvActividades.SelectedRows.Count = 0 Then Return
        Dim a = CType(dgvActividades.SelectedRows(0).DataBoundItem, Actividad)
        If a Is Nothing Then Return

        Using frm As New frmActividadAE(a)
            If frm.ShowDialog(Me) = DialogResult.OK Then
                CargarActividades()
            End If
        End Using
    End Sub

    Private Sub cmdCancelarActividad_Click(sender As Object, e As EventArgs) Handles cmdCancelarActividad.Click
        If dgvActividades.SelectedRows.Count = 0 Then Return
        Dim a = CType(dgvActividades.SelectedRows(0).DataBoundItem, Actividad)
        If a Is Nothing Then Return

        Dim detalleAct As String = "ID: #" & a.Id_actividad.ToString() & Environment.NewLine &
                                   "Actividad: " & a.Nombre & Environment.NewLine &
                                   "Deporte: " & If(String.IsNullOrEmpty(a.NombreDeporte), "-", a.NombreDeporte) & Environment.NewLine &
                                   "Cancha: " & a.NombreCancha & Environment.NewLine &
                                   "Profesor: " & If(String.IsNullOrEmpty(a.NombreProfesor), "-", a.NombreProfesor) & Environment.NewLine &
                                   "Día y horario: " & a.Dia_Semana & " (" & a.HorarioFormateado & ")" & Environment.NewLine &
                                   "Vigencia: " & a.Fecha_Inicio.ToString("dd/MM/yyyy") & " al " & a.Fecha_Fin.ToString("dd/MM/yyyy") & Environment.NewLine &
                                   "Estado actual: " & a.Estado

        If a.Estado = "Activa" Then
            Dim rta = MessageBox.Show("¿Está seguro de cancelar la siguiente actividad?" & Environment.NewLine & Environment.NewLine &
                                      detalleAct,
                                      "Confirmar Cancelación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
            If rta = DialogResult.Yes Then
                Try
                    _actividadService.Cancelar(a.Id_actividad)
                    MessageBox.Show("Actividad cancelada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    CargarActividades()
                Catch ex As Exception
                    MessageBox.Show("Error al cancelar actividad: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        ElseIf a.Estado = "Cancelada" Then
            Dim rta = MessageBox.Show("¿Desea reactivar la siguiente actividad?" & Environment.NewLine & Environment.NewLine &
                                      detalleAct,
                                      "Confirmar Reactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            If rta = DialogResult.Yes Then
                Try
                    _actividadService.Reactivar(a.Id_actividad)
                    MessageBox.Show("Actividad reactivada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    CargarActividades()
                Catch ex As ValidacionException
                    MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Catch ex As Exception
                    MessageBox.Show("Error al reactivar actividad: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End If
    End Sub

    Private Sub cmdActualizar_Click(sender As Object, e As EventArgs) Handles cmdActualizar.Click
        CargarActividades()
    End Sub

    Private Sub cmdCerrar_Click(sender As Object, e As EventArgs) Handles cmdCerrar.Click
        Me.Close()
    End Sub
End Class
