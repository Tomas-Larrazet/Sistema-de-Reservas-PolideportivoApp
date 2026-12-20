Imports System
Imports System.Collections.Generic
Imports System.Text.RegularExpressions
Imports PolideportivoApp.Datos
Imports PolideportivoApp.Datos.Entidades
Imports PolideportivoApp.Negocio.Excepciones
Imports PolideportivoApp.Negocio.Helpers

''' <summary>
''' Servicio de negocio encargado de la gestión, validación, autenticación y seguridad de usuarios.
''' </summary>
Public Class UsuarioService
    Private ReadOnly _usuarioRepo As UsuarioRepository

    Public Sub New()
        _usuarioRepo = New UsuarioRepository()
    End Sub

    Public Sub New(usuarioRepo As UsuarioRepository)
        _usuarioRepo = usuarioRepo
    End Sub

    Public Sub Validar(usuario As Usuario, esNuevo As Boolean, Optional confirmacionContrasena As String = "")
        If usuario Is Nothing Then
            Throw New ValidacionException("Los datos del usuario no pueden ser nulos.")
        End If

        ' 0. Validar DNI
        If String.IsNullOrEmpty(usuario.Dni) OrElse String.IsNullOrEmpty(usuario.Dni.Trim()) Then
            Throw New ValidacionException("El DNI es obligatorio.")
        End If
        Dim dniLimpio As String = Regex.Replace(usuario.Dni, "[\s\.\-]", "")
        If Not Regex.IsMatch(dniLimpio, "^\d{7,10}$") Then
            Throw New ValidacionException("El DNI debe ser numérico y contener entre 7 y 10 dígitos.")
        End If
        usuario.Dni = dniLimpio
        If _usuarioRepo.VerificarDniExiste(usuario.Dni, usuario.Id_usuario) Then
            Throw New ValidacionException("El DNI '" & usuario.Dni & "' ya se encuentra registrado por otro usuario.")
        End If

        ' 1. Validar Nombre
        If String.IsNullOrEmpty(usuario.Nombre) OrElse String.IsNullOrEmpty(usuario.Nombre.Trim()) Then
            Throw New ValidacionException("El nombre es obligatorio.")
        End If
        If usuario.Nombre.Trim().Length < 2 Then
            Throw New ValidacionException("El nombre debe tener al menos 2 caracteres.")
        End If
        If usuario.Nombre.Trim().Length > 100 Then
            Throw New ValidacionException("El nombre no puede superar los 100 caracteres.")
        End If
        If Not Regex.IsMatch(usuario.Nombre.Trim(), "^[\p{L}\s']+$") Then
            Throw New ValidacionException("El nombre solo puede contener letras y espacios (sin números ni símbolos).")
        End If

        ' 2. Validar Apellido
        If String.IsNullOrEmpty(usuario.Apellido) OrElse String.IsNullOrEmpty(usuario.Apellido.Trim()) Then
            Throw New ValidacionException("El apellido es obligatorio.")
        End If
        If usuario.Apellido.Trim().Length < 2 Then
            Throw New ValidacionException("El apellido debe tener al menos 2 caracteres.")
        End If
        If usuario.Apellido.Trim().Length > 100 Then
            Throw New ValidacionException("El apellido no puede superar los 100 caracteres.")
        End If
        If Not Regex.IsMatch(usuario.Apellido.Trim(), "^[\p{L}\s']+$") Then
            Throw New ValidacionException("El apellido solo puede contener letras y espacios (sin números ni símbolos).")
        End If

        ' 3. Validar Email
        If String.IsNullOrEmpty(usuario.Email) OrElse String.IsNullOrEmpty(usuario.Email.Trim()) Then
            Throw New ValidacionException("El correo electrónico es obligatorio.")
        End If
        Dim patronEmail As String = "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
        If Not Regex.IsMatch(usuario.Email.Trim(), patronEmail) Then
            Throw New ValidacionException("El formato del correo electrónico no es válido.")
        End If

        ' 4. Validar Email Único
        Dim emailExiste As Boolean = _usuarioRepo.VerificarEmailExiste(usuario.Email.Trim(), usuario.Id_usuario)
        If emailExiste Then
            Throw New ValidacionException("El correo '" & usuario.Email.Trim() & "' ya se encuentra registrado por otro usuario.")
        End If

        ' 5. Validar Contraseña
        If esNuevo Then
            If String.IsNullOrEmpty(usuario.Contrasena) OrElse String.IsNullOrEmpty(usuario.Contrasena.Trim()) Then
                Throw New ValidacionException("La contraseña es obligatoria para un nuevo usuario.")
            End If
            If usuario.Contrasena.Length < 6 Then
                Throw New ValidacionException("La contraseña debe tener un mínimo de 6 caracteres.")
            End If
            If usuario.Contrasena <> confirmacionContrasena Then
                Throw New ValidacionException("Las contraseñas ingresadas no coinciden.")
            End If
        Else
            If Not String.IsNullOrEmpty(usuario.Contrasena) Then
                If usuario.Contrasena.Length < 6 Then
                    Throw New ValidacionException("La nueva contraseña debe tener un mínimo de 6 caracteres.")
                End If
                If usuario.Contrasena <> confirmacionContrasena Then
                    Throw New ValidacionException("Las contraseñas ingresadas no coinciden.")
                End If
            End If
        End If

        ' 6. Validar Rol
        If usuario.Id_rol <= 0 Then
            Throw New ValidacionException("Debe seleccionar un rol para el usuario.")
        End If

        ' 7. Validar Teléfono
        If Not String.IsNullOrEmpty(usuario.Telefono) AndAlso Not String.IsNullOrEmpty(usuario.Telefono.Trim()) Then
            Dim telLimpio As String = Regex.Replace(usuario.Telefono, "[\s\-\(\)\+]", "")
            If Not Regex.IsMatch(telLimpio, "^\d{6,15}$") Then
                Throw New ValidacionException("El teléfono debe contener únicamente números (entre 6 y 15 dígitos).")
            End If
            usuario.Telefono = telLimpio
        End If

        ' 8. Validar Pregunta y Respuesta de Seguridad
        If String.IsNullOrEmpty(usuario.Pregunta_Seguridad) OrElse String.IsNullOrEmpty(usuario.Pregunta_Seguridad.Trim()) Then
            Throw New ValidacionException("La pregunta de seguridad es obligatoria.")
        End If
        If String.IsNullOrEmpty(usuario.Respuesta_Seguridad) OrElse String.IsNullOrEmpty(usuario.Respuesta_Seguridad.Trim()) Then
            Throw New ValidacionException("La respuesta de seguridad es obligatoria.")
        End If
        If usuario.Respuesta_Seguridad.Trim().Length < 2 Then
            Throw New ValidacionException("La respuesta de seguridad debe tener al menos 2 caracteres.")
        End If
    End Sub

    Public Function Guardar(usuario As Usuario, Optional confirmacionContrasena As String = "") As Integer
        Dim esNuevo As Boolean = (usuario.Id_usuario = 0)
        Validar(usuario, esNuevo, confirmacionContrasena)

        Dim claveOriginal As String = usuario.Contrasena
        If Not String.IsNullOrEmpty(claveOriginal) Then
            usuario.Contrasena = SeguridadHelper.HashSHA256(claveOriginal)
        End If

        Try
            If esNuevo Then
                Dim idGenerado As Integer = _usuarioRepo.Insertar(usuario)
                usuario.Id_usuario = idGenerado
                Return idGenerado
            Else
                ' Si se modifica un usuario existente que es administrador
                Dim usuarioPrevio = _usuarioRepo.ObtenerPorId(usuario.Id_usuario)
                If usuarioPrevio IsNot Nothing AndAlso usuarioPrevio.Nombre_Rol.ToUpper() = "ADMINISTRADOR" Then
                    Dim sigueSiendoAdminActivo As Boolean = (usuario.Activo AndAlso usuario.Id_rol = usuarioPrevio.Id_rol)
                    If Not sigueSiendoAdminActivo Then
                        Dim todosLosAdmins = _usuarioRepo.Buscar("", True)
                        Dim totalAdminsActivos As Integer = 0
                        For Each u In todosLosAdmins
                            If u.Nombre_Rol.ToUpper() = "ADMINISTRADOR" Then
                                totalAdminsActivos += 1
                            End If
                        Next
                        If totalAdminsActivos <= 1 Then
                            Throw New ValidacionException("No es posible desactivar ni cambiar el rol al único Administrador activo del sistema.")
                        End If
                    End If
                End If

                _usuarioRepo.Modificar(usuario)
                Return usuario.Id_usuario
            End If
        Finally
            usuario.Contrasena = claveOriginal
        End Try
    End Function

    Public Function DarDeBaja(idUsuario As Integer) As Boolean
        If idUsuario <= 0 Then
            Throw New ValidacionException("El ID del usuario a dar de baja no es válido.")
        End If

        Dim usuarioExistente = _usuarioRepo.ObtenerPorId(idUsuario)
        If usuarioExistente Is Nothing Then
            Throw New ValidacionException("El usuario seleccionado no existe.")
        End If

        If usuarioExistente.Nombre_Rol.ToUpper() = "ADMINISTRADOR" Then
            Dim todosLosAdmins = _usuarioRepo.Buscar("", True)
            Dim totalAdminsActivos = 0
            For Each u In todosLosAdmins
                If u.Nombre_Rol.ToUpper() = "ADMINISTRADOR" Then
                    totalAdminsActivos += 1
                End If
            Next

            If totalAdminsActivos <= 1 Then
                Throw New ValidacionException("No es posible dar de baja al único Administrador activo del sistema.")
            End If
        End If

        Return _usuarioRepo.DarDeBajaLogica(idUsuario)
    End Function

    Public Function Buscar(criterio As String, Optional soloActivos As Boolean = True) As List(Of Usuario)
        Return _usuarioRepo.Buscar(criterio, soloActivos)
    End Function

    Public Function ObtenerPorId(idUsuario As Integer) As Usuario
        If idUsuario <= 0 Then
            Throw New ValidacionException("El ID del usuario es inválido.")
        End If
        Return _usuarioRepo.ObtenerPorId(idUsuario)
    End Function

    Public Function IniciarSesion(email As String, contrasena As String) As Usuario
        If String.IsNullOrEmpty(email) OrElse String.IsNullOrEmpty(email.Trim()) Then
            Throw New ValidacionException("Debe ingresar el correo electrónico.")
        End If
        If String.IsNullOrEmpty(contrasena) OrElse String.IsNullOrEmpty(contrasena.Trim()) Then
            Throw New ValidacionException("Debe ingresar la contraseña.")
        End If

        Dim usuarioLogueado As Usuario = Nothing
        Try
            usuarioLogueado = _usuarioRepo.Login(email.Trim(), SeguridadHelper.HashSHA256(contrasena))
        Catch ex As System.Data.SqlClient.SqlException
            If ex.Number = 50000 Then
                Throw New ValidacionException(ex.Message)
            End If
            Throw
        End Try

        If usuarioLogueado Is Nothing Then
            Throw New ValidacionException("Credenciales incorrectas o usuario inactivo.")
        End If

        Return usuarioLogueado
    End Function

    Public Function ObtenerPreguntaSeguridad(email As String, ByRef idUsuario As Integer, ByRef pregunta As String, ByRef nombre As String) As Boolean
        If String.IsNullOrEmpty(email) OrElse String.IsNullOrEmpty(email.Trim()) Then
            Throw New ValidacionException("Debe ingresar su correo electrónico.")
        End If
        Dim encontrado As Boolean = _usuarioRepo.ObtenerPreguntaSeguridad(email.Trim(), idUsuario, pregunta, nombre)
        If Not encontrado Then
            Throw New ValidacionException("No se encontró ningún usuario activo con el correo ingresado.")
        End If
        Return True
    End Function

    Public Function RestablecerContrasena(idUsuario As Integer, respuestaSeguridad As String, nuevaContrasena As String, confirmacion As String) As Boolean
        If idUsuario <= 0 Then
            Throw New ValidacionException("Usuario inválido.")
        End If
        If String.IsNullOrEmpty(respuestaSeguridad) OrElse String.IsNullOrEmpty(respuestaSeguridad.Trim()) Then
            Throw New ValidacionException("Debe ingresar la respuesta de seguridad.")
        End If
        If String.IsNullOrEmpty(nuevaContrasena) OrElse nuevaContrasena.Length < 6 Then
            Throw New ValidacionException("La nueva contraseña debe tener al menos 6 caracteres.")
        End If
        If nuevaContrasena <> confirmacion Then
            Throw New ValidacionException("Las contraseñas no coinciden.")
        End If

        Dim exito As Boolean = _usuarioRepo.RestablecerContrasena(idUsuario, respuestaSeguridad.Trim(), SeguridadHelper.HashSHA256(nuevaContrasena))
        If Not exito Then
            Throw New ValidacionException("La respuesta a la pregunta de seguridad es incorrecta.")
        End If
        Return True
    End Function
End Class
