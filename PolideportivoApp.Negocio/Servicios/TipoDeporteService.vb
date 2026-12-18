Imports System
Imports System.Collections.Generic
Imports PolideportivoApp.Datos
Imports PolideportivoApp.Datos.Entidades

Public Class TipoDeporteService
    Private ReadOnly _repo As TipoDeporteRepository

    Public Sub New()
        _repo = New TipoDeporteRepository()
    End Sub

    Public Sub New(repo As TipoDeporteRepository)
        _repo = repo
    End Sub

    Public Function ListarTodos() As List(Of TipoDeporte)
        Return _repo.ListarTodos()
    End Function
End Class
