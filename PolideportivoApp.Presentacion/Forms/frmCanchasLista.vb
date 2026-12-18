Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio
Imports PolideportivoApp.Negocio.Excepciones
Imports PolideportivoApp.Presentacion.Helpers

Public Class frmCanchasLista
    Private ReadOnly _canchaService As CanchaService
    Private ReadOnly _tipoDeporteService As TipoDeporteService
    Private _listaCanchas As List(Of Cancha)

    Public Sub New()
        _canchaService = New CanchaService()
        _tipoDeporteService = New TipoDeporteService()
        InitializeComponent()
    End Sub

    Private Sub frmCanchasLista_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarTiposDeporte()
        cboFiltroEstado.SelectedIndex = 0
        CargarCanchas()
        AplicarPermisosRol()
    End Sub

    Private Sub AplicarPermisosRol()
        If SesionActual.UsuarioLogueado IsNot Nothing AndAlso SesionActual.UsuarioLogueado.Nombre_Rol.ToUpper() = "CANCHERO" Then
            cmdNuevo.Visible = False
            cmdBaja.Visible = False
            cmdModificar.Visible = False
        End If
    End Sub

    Private Sub CargarTiposDeporte()
        If _tipoDeporteService Is Nothing Then Return
        Try
            Dim deportes = _tipoDeporteService.ListarTodos()
            Dim listaConTodos As New List(Of TipoDeporte)()
            listaConTodos.Add(New TipoDeporte(0, "-- Todos los Deportes --"))
            listaConTodos.AddRange(deportes)

            cboFiltroDeporte.DataSource = listaConTodos
            cboFiltroDeporte.DisplayMember = "Nombre"
            cboFiltroDeporte.ValueMember = "Id_tipo_deporte"
            cboFiltroDeporte.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show("Error al cargar deportes:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub CargarCanchas()
        Try
            Dim filtroNombre As String = txtBuscar.Text.Trim()
            Dim filtroEstado As String = ""
            If cboFiltroEstado.SelectedIndex = 1 Then filtroEstado = "Activa"
            If cboFiltroEstado.SelectedIndex = 2 Then filtroEstado = "Inactiva"

            Dim filtroDeporte As Integer = 0
            If cboFiltroDeporte.SelectedValue IsNot Nothing Then
                Integer.TryParse(cboFiltroDeporte.SelectedValue.ToString(), filtroDeporte)
            End If

            _listaCanchas = _canchaService.Listar(filtroNombre, filtroEstado, filtroDeporte)
            dgvCanchas.DataSource = Nothing
            dgvCanchas.AutoGenerateColumns = False
            dgvCanchas.DataSource = _listaCanchas

            lblTotalRegistros.Text = "Total de canchas: " & _listaCanchas.Count.ToString()
            ActualizarEstadoBotones()
        Catch ex As Exception
            MessageBox.Show("Error al cargar canchas:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ActualizarEstadoBotones()
        Dim haySeleccion As Boolean = dgvCanchas.SelectedRows.Count > 0
        cmdModificar.Enabled = haySeleccion
        cmdBaja.Enabled = haySeleccion
        cmdHorarios.Enabled = haySeleccion

        If haySeleccion Then
            Dim cancha = CType(dgvCanchas.SelectedRows(0).DataBoundItem, Cancha)
            If cancha IsNot Nothing Then
                If cancha.Estado = "Inactiva" Then
                    cmdBaja.Text = "Activar"
                    cmdBaja.BackColor = Color.FromArgb(41, 128, 185)
                Else
                    cmdBaja.Text = "Dar de Baja"
                    cmdBaja.BackColor = Color.FromArgb(231, 76, 60)
                End If
            End If
        End If
    End Sub

    Private Sub cmdBuscar_Click(sender As Object, e As EventArgs) Handles cmdBuscar.Click
        CargarCanchas()
    End Sub

    Private Sub cmdLimpiar_Click(sender As Object, e As EventArgs) Handles cmdLimpiar.Click
        txtBuscar.Clear()
        cboFiltroEstado.SelectedIndex = 0
        cboFiltroDeporte.SelectedIndex = 0
        CargarCanchas()
    End Sub

    Private Sub dgvCanchas_SelectionChanged(sender As Object, e As EventArgs) Handles dgvCanchas.SelectionChanged
        ActualizarEstadoBotones()
    End Sub

    Private Sub dgvCanchas_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCanchas.CellDoubleClick
        If e.RowIndex >= 0 Then
            cmdModificar.PerformClick()
        End If
    End Sub

    Private Sub cmdNuevo_Click(sender As Object, e As EventArgs) Handles cmdNuevo.Click
        Using frm As New frmCanchaAE()
            If frm.ShowDialog(Me) = DialogResult.OK Then
                CargarCanchas()
            End If
        End Using
    End Sub

    Private Sub cmdModificar_Click(sender As Object, e As EventArgs) Handles cmdModificar.Click
        If dgvCanchas.SelectedRows.Count = 0 Then Return
        Dim cancha = CType(dgvCanchas.SelectedRows(0).DataBoundItem, Cancha)
        If cancha Is Nothing Then Return

        Using frm As New frmCanchaAE(cancha.Id_cancha)
            If frm.ShowDialog(Me) = DialogResult.OK Then
                CargarCanchas()
            End If
        End Using
    End Sub

    Private Sub cmdBaja_Click(sender As Object, e As EventArgs) Handles cmdBaja.Click
        If dgvCanchas.SelectedRows.Count = 0 Then Return
        Dim cancha = CType(dgvCanchas.SelectedRows(0).DataBoundItem, Cancha)
        If cancha Is Nothing Then Return

        If cancha.Estado = "Activa" Then
            Dim detalleCancha As String = "ID: #" & cancha.Id_cancha.ToString() & Environment.NewLine &
                                          "Nombre: " & cancha.Nombre & Environment.NewLine &
                                          "Deporte: " & If(String.IsNullOrEmpty(cancha.NombreDeporte), "-", cancha.NombreDeporte) & Environment.NewLine &
                                          "Precio por hora: $" & cancha.Precio_Hora.ToString("N2") & Environment.NewLine &
                                          "Ubicación: " & If(String.IsNullOrEmpty(cancha.Ubicacion), "-", cancha.Ubicacion) & Environment.NewLine &
                                          "Descripción: " & If(String.IsNullOrEmpty(cancha.Descripcion), "-", cancha.Descripcion) & Environment.NewLine &
                                          "Estado actual: " & cancha.Estado & Environment.NewLine &
                                          "Fecha de alta: " & cancha.Fecha_Alta.ToString("dd/MM/yyyy")

            Dim rta = MessageBox.Show("¿Está seguro de que desea dar de baja la siguiente cancha?" & Environment.NewLine & Environment.NewLine &
                                      detalleCancha,
                                      "Confirmar Baja", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
            If rta = DialogResult.Yes Then
                Try
                    _canchaService.DarDeBaja(cancha.Id_cancha)
                    MessageBox.Show("Cancha dada de baja con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    CargarCanchas()
                Catch ex As ValidacionException
                    MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Catch ex As Exception
                    MessageBox.Show("Error al dar de baja:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        Else
            cancha.Estado = "Activa"
            Try
                _canchaService.Guardar(cancha)
                MessageBox.Show("Cancha activada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CargarCanchas()
            Catch ex As Exception
                MessageBox.Show("Error al activar cancha:" & Environment.NewLine & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub cmdHorarios_Click(sender As Object, e As EventArgs) Handles cmdHorarios.Click
        If dgvCanchas.SelectedRows.Count = 0 Then Return
        Dim cancha = CType(dgvCanchas.SelectedRows(0).DataBoundItem, Cancha)
        If cancha Is Nothing Then Return

        Using frm As New frmDisponibilidad(cancha.Id_cancha, cancha.Nombre)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Sub cmdActualizar_Click(sender As Object, e As EventArgs) Handles cmdActualizar.Click
        CargarCanchas()
    End Sub

    Private Sub cmdCerrar_Click(sender As Object, e As EventArgs) Handles cmdCerrar.Click
        Me.Close()
    End Sub
End Class
