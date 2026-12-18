Imports System.Collections.Generic
Imports PolideportivoApp.Datos
Imports PolideportivoApp.Datos.Entidades

Public Class RolService
    Private ReadOnly _rolRepo As RolRepository

    Public Sub New()
        _rolRepo = New RolRepository()
    End Sub

    Public Sub New(rolRepo As RolRepository)
        _rolRepo = rolRepo
    End Sub

    Public Function ListarTodos() As List(Of Rol)
        Return _rolRepo.ListarTodos()
    End Function
End Class
