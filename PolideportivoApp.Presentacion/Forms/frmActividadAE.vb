Imports System
Imports System.Collections.Generic
Imports System.Windows.Forms
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Negocio.Excepciones
Imports PolideportivoApp.Presentacion.Helpers

Public Class frmActividadAE
    Private ReadOnly _actividadService As ActividadService
    Private ReadOnly _canchaService As CanchaService
    Private ReadOnly _usuarioService As UsuarioService
    Private _actividadActual As Actividad
    Private _idActividad As Integer = 0

    Public Sub New()
        _actividadService = New ActividadService()
        _canchaService = New CanchaService()
        _usuarioService = New UsuarioService()
        InitializeComponent()
    End Sub

    Public Sub New(actividad As Actividad)
        _actividadService = New ActividadService()
        _canchaService = New CanchaService()
        _usuarioService = New UsuarioService()
        _actividadActual = actividad
        If actividad IsNot Nothing Then
            _idActividad = actividad.Id_actividad
        End If
        InitializeComponent()
    End Sub

    Private Sub frmActividadAE_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _idActividad = 0 Then
            If Not SesionActual.EstaAutenticado OrElse SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper() <> "PROFESOR" Then
                MessageBox.Show("Solo los usuarios con rol Profesor están autorizados para crear nuevas actividades.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Return
            End If
        End If

        ValidacionEntradaHelper.ConfigurarTituloAlfanumerico(txtNombre, 100)

        CargarCanchas()
        CargarProfesores()
        cboDia.SelectedIndex = 0
        dtpHoraInicio.Value = DateTime.Today.AddHours(18)
        dtpHoraFin.Value = DateTime.Today.AddHours(19).AddMinutes(30)
        dtpFechaInicio.MinDate = DateTimePicker.MinimumDateTime
        dtpFechaFin.MinDate = DateTimePicker.MinimumDateTime
        dtpFechaInicio.Value = DateTime.Today
        dtpFechaFin.Value = DateTime.Today.AddMonths(3)

        If _idActividad > 0 AndAlso _actividadActual IsNot Nothing Then
            lblTituloHeader.Text = "Modificar Actividad"
            Me.Text = "Modificar Actividad #" & _idActividad.ToString()
            CargarDatosActividad()
        Else
            dtpFechaInicio.MinDate = DateTime.Today
            dtpFechaFin.MinDate = DateTime.Today
            lblTituloHeader.Text = "Nueva Actividad"
            Me.Text = "Nueva Actividad"
        End If

        ' Si es profesor, siempre bloquear el combo a su propio usuario
        If SesionActual.UsuarioLogueado IsNot Nothing AndAlso SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper() = "PROFESOR" Then
            cboProfesor.SelectedValue = SesionActual.UsuarioLogueado.Id_usuario
            cboProfesor.Enabled = False
        End If
    End Sub

    Private Sub CargarCanchas()
        If _canchaService Is Nothing Then Return
        Try
            Dim canchas = _canchaService.Listar("", "Activa")
            cboCancha.DataSource = canchas
            cboCancha.DisplayMember = "Nombre"
            cboCancha.ValueMember = "Id_cancha"
            If canchas.Count > 0 Then cboCancha.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar canchas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargarProfesores()
        If _usuarioService Is Nothing Then Return
        Try
            Dim usuarios = _usuarioService.Buscar("", True)
            Dim profesores As New List(Of Usuario)()
            For Each u In usuarios
                If u.Nombre_Rol.ToUpper() = "PROFESOR" Then
                    profesores.Add(u)
                End If
            Next

            cboProfesor.DataSource = profesores
            cboProfesor.DisplayMember = "NombreCompleto"
            cboProfesor.ValueMember = "Id_usuario"
            If profesores.Count > 0 Then cboProfesor.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar profesores: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargarDatosActividad()
        If _actividadActual Is Nothing Then Return
        txtNombre.Text = _actividadActual.Nombre
        txtDescripcion.Text = If(_actividadActual.Descripcion, "")
        cboCancha.SelectedValue = _actividadActual.Id_cancha
        cboProfesor.SelectedValue = _actividadActual.Id_profesor

        ' Normalizar coincidencia de día sin importar acentos
        Dim diaBuscado = _actividadActual.Dia_Semana.Replace("é", "e").Replace("á", "a")
        Dim indexEncontrado As Integer = 0
        For i As Integer = 0 To cboDia.Items.Count - 1
            Dim itemNorm = cboDia.Items(i).ToString().Replace("é", "e").Replace("á", "a")
            If String.Equals(itemNorm, diaBuscado, StringComparison.OrdinalIgnoreCase) Then
                indexEncontrado = i
                Exit For
            End If
        Next
        cboDia.SelectedIndex = indexEncontrado

        dtpHoraInicio.Value = DateTime.Today.Add(_actividadActual.Hora_Inicio)
        dtpHoraFin.Value = DateTime.Today.Add(_actividadActual.Hora_Fin)
        dtpFechaInicio.Value = _actividadActual.Fecha_Inicio
        dtpFechaFin.Value = _actividadActual.Fecha_Fin
    End Sub

    Private Sub cmdGuardar_Click(sender As Object, e As EventArgs) Handles cmdGuardar.Click
        erpActividad.Clear()

        Dim act As Actividad
        If _idActividad > 0 AndAlso _actividadActual IsNot Nothing Then
            act = _actividadActual
        Else
            act = New Actividad()
        End If

        act.Nombre = txtNombre.Text.Trim()
        act.Descripcion = txtDescripcion.Text.Trim()

        If cboCancha.SelectedValue IsNot Nothing Then
            act.Id_cancha = Convert.ToInt32(cboCancha.SelectedValue)
        End If

        If cboProfesor.SelectedValue IsNot Nothing Then
            act.Id_profesor = Convert.ToInt32(cboProfesor.SelectedValue)
        End If

        act.Dia_Semana = If(cboDia.SelectedItem IsNot Nothing, cboDia.SelectedItem.ToString(), "Lunes")
        act.Hora_Inicio = dtpHoraInicio.Value.TimeOfDay
        act.Hora_Fin = dtpHoraFin.Value.TimeOfDay
        act.Fecha_Inicio = dtpFechaInicio.Value.Date
        act.Fecha_Fin = dtpFechaFin.Value.Date
        act.Estado = "Activa"

        Dim rolActual As String = If(SesionActual.EstaAutenticado, SesionActual.UsuarioLogueado.Nombre_Rol, "")
        Dim idEjecutor As Integer = If(SesionActual.EstaAutenticado, SesionActual.UsuarioLogueado.Id_usuario, 0)

        Try
            _actividadService.Guardar(act, rolActual, idEjecutor)
            MessageBox.Show("Actividad guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As ValidacionException
            Dim msgLower As String = ex.Message.ToLower()
            If msgLower.Contains("nombre") Then
                erpActividad.SetError(txtNombre, ex.Message)
                txtNombre.Focus()
            ElseIf msgLower.Contains("cancha") AndAlso Not msgLower.Contains("conflicto") Then
                erpActividad.SetError(cboCancha, ex.Message)
            ElseIf msgLower.Contains("hora") OrElse msgLower.Contains("horario") OrElse msgLower.Contains("duración") Then
                erpActividad.SetError(dtpHoraInicio, ex.Message)
            ElseIf msgLower.Contains("fecha") Then
                erpActividad.SetError(dtpFechaInicio, ex.Message)
            End If
            MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Error al guardar la actividad: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dtpFechaInicio_ValueChanged(sender As Object, e As EventArgs) Handles dtpFechaInicio.ValueChanged
        If dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date Then
            dtpFechaFin.Value = dtpFechaInicio.Value.Date
        End If
    End Sub

    Private Sub cmdCancelar_Click(sender As Object, e As EventArgs) Handles cmdCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub
End Class
