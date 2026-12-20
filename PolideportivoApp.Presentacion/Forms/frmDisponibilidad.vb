Imports System
Imports System.Collections.Generic
Imports System.Windows.Forms
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Negocio.Excepciones

Public Class frmDisponibilidad
    Private ReadOnly _dispService As DisponibilidadService
    Private _idCancha As Integer
    Private _nombreCancha As String
    Private _listaDisponibilidad As List(Of Disponibilidad)

    Public Sub New()
        _dispService = New DisponibilidadService()
        InitializeComponent()
    End Sub

    Public Sub New(idCancha As Integer, nombreCancha As String)
        _dispService = New DisponibilidadService()
        _idCancha = idCancha
        _nombreCancha = nombreCancha
        InitializeComponent()
    End Sub

    Private Sub frmDisponibilidad_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTituloHeader.Text = "Horarios de Cancha: " & _nombreCancha
        Me.Text = "Configurar Horarios - " & _nombreCancha
        cboDia.SelectedIndex = 0
        dtpHoraInicio.Value = DateTime.Today.AddHours(14)
        dtpHoraFin.Value = DateTime.Today.AddHours(15)
        CargarHorarios()
    End Sub

    Private Sub CargarHorarios()
        If _dispService Is Nothing Then Return
        Try
            _listaDisponibilidad = _dispService.ListarPorCancha(_idCancha)
            dgvDisponibilidad.DataSource = Nothing
            dgvDisponibilidad.AutoGenerateColumns = False
            dgvDisponibilidad.DataSource = _listaDisponibilidad

            lblTotalSlots.Text = "Total de turnos configurados: " & _listaDisponibilidad.Count.ToString()
            cmdEliminar.Enabled = dgvDisponibilidad.SelectedRows.Count > 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar horarios:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmdAgregar_Click(sender As Object, e As EventArgs) Handles cmdAgregar.Click
        Try
            Dim disp As New Disponibilidad()
            disp.Id_cancha = _idCancha
            disp.Dia_Semana = If(cboDia.SelectedItem IsNot Nothing, cboDia.SelectedItem.ToString(), "Lunes")
            disp.Hora_Inicio = dtpHoraInicio.Value.TimeOfDay
            disp.Hora_Fin = dtpHoraFin.Value.TimeOfDay
            disp.Disponible = True

            _dispService.Guardar(disp)
            MessageBox.Show("Turno semanal agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Avanzar hora inicio y hora fin automáticamente 1 hora para facilitar carga rápida
            dtpHoraInicio.Value = dtpHoraFin.Value
            dtpHoraFin.Value = dtpHoraInicio.Value.AddHours(1)

            CargarHorarios()
        Catch ex As ValidacionException
            MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Error al agregar horario:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmdEliminar_Click(sender As Object, e As EventArgs) Handles cmdEliminar.Click
        If dgvDisponibilidad.SelectedRows.Count = 0 Then Return
        Dim disp = CType(dgvDisponibilidad.SelectedRows(0).DataBoundItem, Disponibilidad)
        If disp Is Nothing Then Return

        Dim detalleSlot As String = "Cancha: " & _nombreCancha & Environment.NewLine &
                                    "Día: " & disp.Dia_Semana & Environment.NewLine &
                                    "Horario: " & disp.HorarioFormateado

        Dim rta = MessageBox.Show("¿Está seguro de desactivar el siguiente turno semanal?" & Environment.NewLine & Environment.NewLine &
                                  detalleSlot,
                                  "Confirmar Baja de Horario", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
        If rta = DialogResult.Yes Then
            Try
                _dispService.DarDeBaja(disp.Id_disponibilidad)
                MessageBox.Show("Turno desactivado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CargarHorarios()
            Catch ex As Exception
                MessageBox.Show("Error al desactivar turno:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub dgvDisponibilidad_SelectionChanged(sender As Object, e As EventArgs) Handles dgvDisponibilidad.SelectionChanged
        cmdEliminar.Enabled = dgvDisponibilidad.SelectedRows.Count > 0
    End Sub

    Private Sub cmdCerrar_Click(sender As Object, e As EventArgs) Handles cmdCerrar.Click
        Me.Close()
    End Sub
End Class
