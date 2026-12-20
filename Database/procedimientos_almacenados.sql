-- ============================================================================
-- PROCEDIMIENTOS ALMACENADOS Y FUNCIONES (VERSION COMPACTADA)
-- Base de Datos: PolideportivoDB (.\SQLEXPRESS)
-- Objetos: 1 Funcion Escalar (UDF) + 11 Procedimientos Almacenados
-- ============================================================================
USE PolideportivoDB;
GO

-- ============================================================================
-- FUNCION ESCALAR: dbo.fn_MinutosOperativos
-- Normaliza horarios con cruce de medianoche (00:00 a 06:00 -> +1440 min)
-- ============================================================================
CREATE OR ALTER FUNCTION dbo.fn_MinutosOperativos(@Hora TIME, @EsFin BIT)
RETURNS INT
AS
BEGIN
    RETURN DATEDIFF(MINUTE, '00:00', @Hora)
         + CASE WHEN (@EsFin = 0 AND @Hora < '06:00') OR (@EsFin = 1 AND @Hora <= '06:00')
                THEN 1440 ELSE 0 END;
END;
GO

-- ============================================================================
-- 1. dbo.sp_ABM_Rol (A: Alta, B: Baja, M: Modificacion, L: Listar)
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_ABM_Rol
    @Operacion CHAR(1),
    @Id_rol INT = NULL,
    @Nombre_Rol VARCHAR(100) = NULL,
    @Descripcion VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Operacion = UPPER(@Operacion);
    SET @Nombre_Rol = NULLIF(LTRIM(RTRIM(@Nombre_Rol)), '');

    IF @Operacion = 'L'
    BEGIN
        SELECT Id_rol, Nombre_Rol, ISNULL(Descripcion, '') AS Descripcion
        FROM dbo.Rol
        ORDER BY Nombre_Rol ASC;
        RETURN;
    END

    DECLARE @Err VARCHAR(200) = CASE
        WHEN @Operacion = 'A' AND @Nombre_Rol IS NULL THEN 'El nombre del rol es obligatorio.'
        WHEN @Operacion = 'B' AND @Id_rol IS NULL THEN 'Debe especificar el Id_rol para dar de baja.'
        WHEN @Operacion = 'M' AND (@Id_rol IS NULL OR @Nombre_Rol IS NULL) THEN 'Id_rol y Nombre_Rol son requeridos para modificar.'
        WHEN @Operacion NOT IN ('A', 'B', 'M') THEN 'Operacion no valida. Use A, B, M o L.'
    END;
    IF @Err IS NOT NULL BEGIN RAISERROR(@Err, 16, 1); RETURN; END

    IF @Operacion = 'A'
    BEGIN
        INSERT INTO dbo.Rol (Nombre_Rol, Descripcion) VALUES (@Nombre_Rol, @Descripcion);
        SELECT SCOPE_IDENTITY() AS NuevoId_rol;
    END
    ELSE IF @Operacion = 'M'
        UPDATE dbo.Rol SET Nombre_Rol = @Nombre_Rol, Descripcion = @Descripcion WHERE Id_rol = @Id_rol;
    ELSE IF @Operacion = 'B'
        DELETE FROM dbo.Rol WHERE Id_rol = @Id_rol;
END;
GO

-- ============================================================================
-- 2. dbo.sp_ABM_Usuario
--    Operaciones: A (Alta), B (Baja), M (Modif), L (Listar/Buscar),
--                 O (Obtener por ID), D (Existe DNI), E (Existe Email)
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_ABM_Usuario
    @Operacion CHAR(1),
    @Id_usuario INT = NULL,
    @Dni VARCHAR(20) = NULL,
    @Nombre VARCHAR(100) = NULL,
    @Apellido VARCHAR(100) = NULL,
    @Email VARCHAR(150) = NULL,
    @Contrasena VARCHAR(255) = NULL,
    @Telefono VARCHAR(50) = NULL,
    @Pregunta_Seguridad VARCHAR(255) = NULL,
    @Respuesta_Seguridad VARCHAR(255) = NULL,
    @Id_rol INT = NULL,
    @Activo BIT = 1,
    @Criterio VARCHAR(150) = NULL,
    @SoloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET @Operacion = UPPER(@Operacion);
    SELECT @Dni = NULLIF(LTRIM(RTRIM(@Dni)), ''),
           @Nombre = NULLIF(LTRIM(RTRIM(@Nombre)), ''),
           @Apellido = NULLIF(LTRIM(RTRIM(@Apellido)), ''),
           @Email = NULLIF(LTRIM(RTRIM(@Email)), ''),
           @Telefono = LTRIM(RTRIM(@Telefono)),
           @Pregunta_Seguridad = NULLIF(LTRIM(RTRIM(@Pregunta_Seguridad)), ''),
           @Respuesta_Seguridad = NULLIF(LTRIM(RTRIM(@Respuesta_Seguridad)), ''),
           @Criterio = NULLIF(LTRIM(RTRIM(@Criterio)), '');

    IF @Operacion IN ('L', 'O')
    BEGIN
        SELECT u.Id_usuario, u.Dni, u.Nombre, u.Apellido, u.Email, u.Telefono,
               u.Pregunta_Seguridad, u.Respuesta_Seguridad, u.Fecha_Registro,
               u.Id_rol, r.Nombre_Rol, u.Activo
        FROM dbo.Usuario u
        INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
        WHERE (@Operacion = 'O' AND u.Id_usuario = @Id_usuario)
           OR (@Operacion = 'L'
               AND (@SoloActivos = 0 OR u.Activo = 1)
               AND (@Criterio IS NULL OR u.Dni LIKE '%' + @Criterio + '%' OR u.Nombre LIKE '%' + @Criterio + '%'
                    OR u.Apellido LIKE '%' + @Criterio + '%' OR u.Email LIKE '%' + @Criterio + '%'
                    OR r.Nombre_Rol LIKE '%' + @Criterio + '%' OR u.Telefono LIKE '%' + @Criterio + '%'))
        ORDER BY u.Apellido ASC, u.Nombre ASC;
        RETURN;
    END

    IF @Operacion = 'D'
    BEGIN
        SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Usuario WHERE Dni = @Dni AND (ISNULL(@Id_usuario, 0) = 0 OR Id_usuario <> @Id_usuario))
                    THEN 1 ELSE 0 END AS Existe;
        RETURN;
    END

    IF @Operacion = 'E'
    BEGIN
        SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Usuario WHERE Email = @Email AND (ISNULL(@Id_usuario, 0) = 0 OR Id_usuario <> @Id_usuario))
                    THEN 1 ELSE 0 END AS Existe;
        RETURN;
    END

    DECLARE @Err VARCHAR(200) = NULL;
    IF @Operacion = 'A'
        SET @Err = CASE
            WHEN @Dni IS NULL THEN 'El DNI es obligatorio.'
            WHEN @Nombre IS NULL THEN 'El nombre es obligatorio.'
            WHEN @Apellido IS NULL THEN 'El apellido es obligatorio.'
            WHEN @Email IS NULL THEN 'El correo electronico es obligatorio.'
            WHEN NULLIF(LTRIM(RTRIM(@Contrasena)), '') IS NULL THEN 'La contrasena es obligatoria.'
            WHEN @Pregunta_Seguridad IS NULL THEN 'La pregunta de seguridad es obligatoria.'
            WHEN @Respuesta_Seguridad IS NULL THEN 'La respuesta de seguridad es obligatoria.'
            WHEN ISNULL(@Id_rol, 0) <= 0 THEN 'Debe seleccionar un rol valido.'
            WHEN EXISTS (SELECT 1 FROM dbo.Usuario WHERE Dni = @Dni) THEN 'El DNI ingresado ya se encuentra registrado por otro usuario.'
            WHEN EXISTS (SELECT 1 FROM dbo.Usuario WHERE Email = @Email) THEN 'El correo electronico ya se encuentra registrado por otro usuario.'
        END;
    ELSE IF @Operacion IN ('B', 'M')
        SET @Err = CASE
            WHEN @Id_usuario IS NULL THEN 'Debe especificar el Id_usuario.'
            WHEN NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE Id_usuario = @Id_usuario) THEN 'El usuario especificado no existe.'
            WHEN @Operacion = 'M' AND EXISTS (SELECT 1 FROM dbo.Usuario WHERE Dni = @Dni AND Id_usuario <> @Id_usuario) THEN 'El DNI ingresado ya pertenece a otro usuario.'
            WHEN @Operacion = 'M' AND EXISTS (SELECT 1 FROM dbo.Usuario WHERE Email = @Email AND Id_usuario <> @Id_usuario) THEN 'El correo electronico ya pertenece a otro usuario.'
        END;
    ELSE
        SET @Err = 'Operacion no valida. Use A, B, M, L, O, D o E.';

    IF @Err IS NOT NULL BEGIN RAISERROR(@Err, 16, 1); RETURN; END

    IF @Operacion = 'A'
    BEGIN
        INSERT INTO dbo.Usuario (Dni, Nombre, Apellido, Email, Contrasena, Telefono, Pregunta_Seguridad, Respuesta_Seguridad, Id_rol, Activo)
        VALUES (@Dni, @Nombre, @Apellido, @Email, @Contrasena, @Telefono, @Pregunta_Seguridad, @Respuesta_Seguridad, @Id_rol, 1);
        SELECT SCOPE_IDENTITY() AS NuevoId_usuario;
    END
    ELSE
    BEGIN
        BEGIN TRY
            BEGIN TRANSACTION;
            IF @Operacion = 'B'
                UPDATE dbo.Usuario SET Activo = 0 WHERE Id_usuario = @Id_usuario;
            ELSE
                UPDATE dbo.Usuario
                SET Dni = @Dni, Nombre = @Nombre, Apellido = @Apellido, Email = @Email,
                    Telefono = @Telefono, Pregunta_Seguridad = @Pregunta_Seguridad,
                    Respuesta_Seguridad = @Respuesta_Seguridad, Id_rol = @Id_rol, Activo = @Activo,
                    Contrasena = CASE WHEN NULLIF(LTRIM(RTRIM(@Contrasena)), '') IS NOT NULL THEN @Contrasena ELSE Contrasena END
                WHERE Id_usuario = @Id_usuario;

            IF @Operacion = 'B' OR @Activo = 0
                DELETE FROM dbo.Actividad WHERE Id_profesor = @Id_usuario;

            COMMIT TRANSACTION;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
            THROW;
        END CATCH
    END
END;
GO

-- ============================================================================
-- 3. dbo.sp_Seguridad_Usuario
--    Operaciones: L (Login con bloqueo), R (Recuperar clave),
--                 C (Verificar respuesta y cambiar clave), V (Validar clave por rol)
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_Seguridad_Usuario
    @Operacion CHAR(1),
    @Id_usuario INT = NULL OUTPUT,
    @Email VARCHAR(150) = NULL,
    @Contrasena VARCHAR(255) = NULL,
    @RespuestaHash VARCHAR(255) = NULL,
    @NombreRol VARCHAR(50) = NULL,
    @PreguntaSeguridad VARCHAR(255) = NULL OUTPUT,
    @Nombre VARCHAR(200) = NULL OUTPUT,
    @Exito BIT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Operacion = UPPER(@Operacion);
    SET @Email = LTRIM(RTRIM(@Email));

    IF @Operacion = 'L'
    BEGIN
        DECLARE @ContrasenaDB VARCHAR(255), @Intentos INT, @BloqueadoHasta DATETIME;
        SELECT @Id_usuario = Id_usuario, @ContrasenaDB = Contrasena,
               @Intentos = Intentos_Fallidos, @BloqueadoHasta = Bloqueado_Hasta
        FROM dbo.Usuario
        WHERE (Email = @Email OR Dni = @Email) AND Activo = 1;

        IF @Id_usuario IS NULL RETURN;

        IF @BloqueadoHasta IS NOT NULL AND @BloqueadoHasta > GETDATE()
        BEGIN
            DECLARE @MinRestantes INT = DATEDIFF(MINUTE, GETDATE(), @BloqueadoHasta) + 1;
            RAISERROR('La cuenta se encuentra bloqueada temporalmente por multiples intentos fallidos. Intente nuevamente en %d minuto(s).', 16, 1, @MinRestantes);
            RETURN;
        END

        IF @ContrasenaDB = @Contrasena
        BEGIN
            UPDATE dbo.Usuario SET Intentos_Fallidos = 0, Bloqueado_Hasta = NULL WHERE Id_usuario = @Id_usuario;
            SELECT u.Id_usuario, u.Dni, u.Nombre, u.Apellido, u.Email, u.Telefono, u.Id_rol, r.Nombre_Rol, u.Activo
            FROM dbo.Usuario u INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
            WHERE u.Id_usuario = @Id_usuario;
        END
        ELSE
        BEGIN
            SET @Intentos = ISNULL(@Intentos, 0) + 1;
            UPDATE dbo.Usuario
            SET Intentos_Fallidos = CASE WHEN @Intentos >= 5 THEN 0 ELSE @Intentos END,
                Bloqueado_Hasta   = CASE WHEN @Intentos >= 5 THEN DATEADD(MINUTE, 15, GETDATE()) ELSE NULL END
            WHERE Id_usuario = @Id_usuario;

            IF @Intentos >= 5
                RAISERROR('Cuenta bloqueada por 15 minutos tras superar los 5 intentos fallidos de inicio de sesion.', 16, 1);
        END
    END
    ELSE IF @Operacion = 'R'
    BEGIN
        SELECT @Id_usuario = Id_usuario,
               @PreguntaSeguridad = Pregunta_Seguridad,
               @Nombre = Nombre + ' ' + Apellido
        FROM dbo.Usuario
        WHERE Email = @Email AND Activo = 1;
    END
    ELSE IF @Operacion = 'C'
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Id_usuario = @Id_usuario AND Activo = 1 AND Respuesta_Seguridad = @RespuestaHash)
        BEGIN
            UPDATE dbo.Usuario SET Contrasena = @Contrasena WHERE Id_usuario = @Id_usuario;
            SET @Exito = 1;
        END
        ELSE
            SET @Exito = 0;
    END
    ELSE IF @Operacion = 'V'
    BEGIN
        SELECT CASE WHEN EXISTS (
            SELECT 1 FROM dbo.Usuario u INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
            WHERE (ISNULL(@Id_usuario, 0) <= 0 OR u.Id_usuario = @Id_usuario)
              AND u.Contrasena = @Contrasena AND u.Activo = 1
              AND UPPER(r.Nombre_Rol) = UPPER(@NombreRol)
        ) THEN 1 ELSE 0 END AS EsValido;
    END
END;
GO

-- ============================================================================
-- 4. dbo.sp_Listar_TiposDeporte
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_Listar_TiposDeporte
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id_tipo_deporte, Nombre, Descripcion FROM dbo.Tipo_Deporte ORDER BY Nombre;
END;
GO

-- ============================================================================
-- 5. dbo.sp_ABM_Cancha (A: Alta, B: Baja, M: Modif, L: Listar, O: Obtener)
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_ABM_Cancha
    @Operacion CHAR(1),
    @Id_cancha INT = NULL,
    @Nombre VARCHAR(100) = NULL,
    @Descripcion VARCHAR(255) = NULL,
    @Precio_Hora DECIMAL(10,2) = NULL,
    @Ubicacion VARCHAR(200) = NULL,
    @Id_tipo_deporte INT = NULL,
    @Estado VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Operacion = UPPER(@Operacion);

    IF @Operacion IN ('L', 'O')
    BEGIN
        SELECT c.Id_cancha, c.Nombre, c.Descripcion, c.Precio_Hora, c.Ubicacion,
               c.Id_tipo_deporte, td.Nombre AS NombreDeporte, c.Estado, c.Fecha_Alta
        FROM dbo.Cancha c
        INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
        WHERE (@Operacion = 'O' AND c.Id_cancha = @Id_cancha)
           OR (@Operacion = 'L'
               AND (@Nombre IS NULL OR c.Nombre LIKE '%' + @Nombre + '%')
               AND (@Estado IS NULL OR c.Estado = @Estado)
               AND (@Id_tipo_deporte IS NULL OR c.Id_tipo_deporte = @Id_tipo_deporte))
        ORDER BY c.Nombre;
        RETURN;
    END

    IF @Operacion = 'A'
    BEGIN
        INSERT INTO dbo.Cancha (Nombre, Descripcion, Precio_Hora, Ubicacion, Id_tipo_deporte, Estado, Fecha_Alta)
        VALUES (@Nombre, @Descripcion, @Precio_Hora, @Ubicacion, @Id_tipo_deporte, ISNULL(@Estado, 'Activa'), GETDATE());
        SELECT SCOPE_IDENTITY() AS NuevoId;
    END
    ELSE IF @Operacion IN ('M', 'B')
    BEGIN
        DECLARE @EstadoDestino VARCHAR(20) = CASE WHEN @Operacion = 'B' THEN 'Inactiva' ELSE @Estado END;
        DECLARE @Err VARCHAR(255) = CASE
            WHEN @EstadoDestino = 'Inactiva' AND EXISTS (
                SELECT 1 FROM dbo.Actividad WHERE Id_cancha = @Id_cancha AND Estado = 'Activa' AND Fecha_Fin >= CAST(GETDATE() AS DATE)
            ) THEN 'No se puede dar de baja la cancha porque posee actividades activas asignadas. Cancele las actividades primero.'
            WHEN @EstadoDestino = 'Inactiva' AND EXISTS (
                SELECT 1 FROM dbo.Detalle_Reserva dr
                INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
                INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
                WHERE d.Id_cancha = @Id_cancha AND r.Estado IN ('Pendiente', 'Confirmada') AND dr.Fecha_Reserva >= CAST(GETDATE() AS DATE)
            ) THEN 'No se puede dar de baja la cancha porque posee reservas futuras pendientes o confirmadas. Cancele las reservas primero.'
        END;
        IF @Err IS NOT NULL BEGIN RAISERROR(@Err, 16, 1); RETURN; END

        IF @Operacion = 'M'
            UPDATE dbo.Cancha
            SET Nombre = @Nombre, Descripcion = @Descripcion, Precio_Hora = @Precio_Hora,
                Ubicacion = @Ubicacion, Id_tipo_deporte = @Id_tipo_deporte, Estado = @Estado
            WHERE Id_cancha = @Id_cancha;
        ELSE
            UPDATE dbo.Cancha SET Estado = 'Inactiva' WHERE Id_cancha = @Id_cancha;
    END
END;
GO

-- ============================================================================
-- 6. dbo.sp_ABM_Disponibilidad
--    Operaciones: A (Alta), B (Baja), M (Modif), L (Grilla por cancha), S (Slots disponibles)
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_ABM_Disponibilidad
    @Operacion CHAR(1),
    @Id_disponibilidad INT = NULL,
    @Id_cancha INT = NULL,
    @Dia_Semana VARCHAR(20) = NULL,
    @Hora_Inicio TIME = NULL,
    @Hora_Fin TIME = NULL,
    @Disponible BIT = NULL,
    @Fecha DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Operacion = UPPER(@Operacion);

    IF @Operacion = 'L'
    BEGIN
        SELECT Id_disponibilidad, Id_cancha, Dia_Semana, Hora_Inicio, Hora_Fin, Disponible
        FROM dbo.Disponibilidad
        WHERE Id_cancha = @Id_cancha
        ORDER BY CASE Dia_Semana
            WHEN 'Lunes' THEN 1 WHEN 'Martes' THEN 2 WHEN 'Miercoles' THEN 3
            WHEN 'Jueves' THEN 4 WHEN 'Viernes' THEN 5 WHEN 'Sabado' THEN 6
            WHEN 'Domingo' THEN 7 ELSE 8 END, Hora_Inicio;
    END
    ELSE IF @Operacion = 'S'
    BEGIN
        SET DATEFIRST 7;
        IF @Fecha < CAST(GETDATE() AS DATE) OR @Fecha > DATEADD(DAY, 30, CAST(GETDATE() AS DATE))
        BEGIN
            SELECT TOP 0 d.Id_disponibilidad, d.Dia_Semana, d.Hora_Inicio, d.Hora_Fin, c.Precio_Hora
            FROM dbo.Disponibilidad d INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha;
            RETURN;
        END

        DECLARE @Dia VARCHAR(20) = CASE DATEPART(WEEKDAY, @Fecha)
            WHEN 1 THEN 'Domingo' WHEN 2 THEN 'Lunes' WHEN 3 THEN 'Martes'
            WHEN 4 THEN 'Miercoles' WHEN 5 THEN 'Jueves' WHEN 6 THEN 'Viernes' WHEN 7 THEN 'Sabado' END;

        SELECT d.Id_disponibilidad, d.Dia_Semana, d.Hora_Inicio, d.Hora_Fin, c.Precio_Hora
        FROM dbo.Disponibilidad d
        INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
        WHERE d.Id_cancha = @Id_cancha
          AND d.Dia_Semana = @Dia
          AND d.Disponible = 1
          AND NOT (d.Hora_Inicio >= '02:00' AND d.Hora_Inicio < '10:00')
          AND DATEADD(MINUTE, dbo.fn_MinutosOperativos(d.Hora_Inicio, 0), CAST(@Fecha AS DATETIME)) > GETDATE()
          AND NOT EXISTS (
              SELECT 1 FROM dbo.Detalle_Reserva dr INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
              WHERE dr.Id_disponibilidad = d.Id_disponibilidad AND dr.Fecha_Reserva = @Fecha AND r.Estado <> 'Cancelada'
          )
          AND NOT EXISTS (
              SELECT 1 FROM dbo.Actividad a
              WHERE a.Id_cancha = @Id_cancha AND a.Dia_Semana = @Dia AND a.Estado = 'Activa'
                AND @Fecha BETWEEN a.Fecha_Inicio AND a.Fecha_Fin
                AND dbo.fn_MinutosOperativos(d.Hora_Inicio, 0) < dbo.fn_MinutosOperativos(a.Hora_Fin, 1)
                AND dbo.fn_MinutosOperativos(d.Hora_Fin, 1) > dbo.fn_MinutosOperativos(a.Hora_Inicio, 0)
          )
        ORDER BY dbo.fn_MinutosOperativos(d.Hora_Inicio, 0);
    END
    ELSE IF @Operacion = 'A'
    BEGIN
        INSERT INTO dbo.Disponibilidad (Id_cancha, Dia_Semana, Hora_Inicio, Hora_Fin, Disponible)
        VALUES (@Id_cancha, @Dia_Semana, @Hora_Inicio, @Hora_Fin, ISNULL(@Disponible, 1));
        SELECT SCOPE_IDENTITY() AS NuevoId;
    END
    ELSE IF @Operacion = 'M'
        UPDATE dbo.Disponibilidad
        SET Dia_Semana = @Dia_Semana, Hora_Inicio = @Hora_Inicio, Hora_Fin = @Hora_Fin, Disponible = @Disponible
        WHERE Id_disponibilidad = @Id_disponibilidad;
    ELSE IF @Operacion = 'B'
        UPDATE dbo.Disponibilidad SET Disponible = 0 WHERE Id_disponibilidad = @Id_disponibilidad;
END;
GO

-- ============================================================================
-- 7. dbo.sp_ABM_Reserva
--    Operaciones: A (Alta), B (Cancelar), M (Cambiar estado),
--                 L (Historial), O (Obtener por ID), E (Auto-efectuar vencidas)
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_ABM_Reserva
    @Operacion CHAR(1),
    @Id_reserva INT = NULL,
    @Nombre_Cliente VARCHAR(200) = NULL,
    @Telefono_Cliente VARCHAR(50) = NULL,
    @Id_disponibilidad INT = NULL,
    @Fecha_Reserva DATE = NULL,
    @Monto_Total DECIMAL(10,2) = NULL,
    @Estado VARCHAR(20) = NULL,
    @Id_usuario_creador INT = NULL,
    @FechaDesde DATE = NULL,
    @FechaHasta DATE = NULL,
    @Id_cancha INT = NULL,
    @Id_tipo_deporte INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Operacion = UPPER(@Operacion);

    IF @Operacion = 'E'
    BEGIN
        UPDATE r SET r.Estado = 'Efectuada'
        FROM dbo.Reserva r
        INNER JOIN dbo.Detalle_Reserva dr ON dr.Id_reserva = r.Id_reserva
        INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
        WHERE r.Estado IN ('Pendiente', 'Confirmada')
          AND DATEADD(MINUTE, dbo.fn_MinutosOperativos(d.Hora_Inicio, 0) + 60, CAST(dr.Fecha_Reserva AS DATETIME)) <= GETDATE();
        SELECT @@ROWCOUNT AS ReservasActualizadas;
        RETURN;
    END

    IF @Operacion IN ('L', 'O')
    BEGIN
        SELECT r.Id_reserva, r.Nombre_Cliente, r.Telefono_Cliente, c.Nombre AS NombreCancha,
               td.Nombre AS TipoDeporte, dr.Fecha_Reserva, dr.Id_disponibilidad, d.Hora_Inicio,
               d.Hora_Fin, r.Estado, r.Monto_Total, r.Fecha_Creacion,
               u.Nombre + ' ' + u.Apellido AS UsuarioRegistro
        FROM dbo.Reserva r
        INNER JOIN dbo.Detalle_Reserva dr ON r.Id_reserva = dr.Id_reserva
        INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
        INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
        INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
        LEFT JOIN dbo.Usuario u ON r.Id_usuario_creador = u.Id_usuario
        WHERE (@Operacion = 'O' AND r.Id_reserva = @Id_reserva)
           OR (@Operacion = 'L'
               AND (@Estado IS NULL OR r.Estado = @Estado)
               AND (@FechaDesde IS NULL OR dr.Fecha_Reserva >= @FechaDesde)
               AND (@FechaHasta IS NULL OR dr.Fecha_Reserva <= @FechaHasta)
               AND (@Id_cancha IS NULL OR c.Id_cancha = @Id_cancha)
               AND (@Id_tipo_deporte IS NULL OR c.Id_tipo_deporte = @Id_tipo_deporte)
               AND (@Nombre_Cliente IS NULL OR r.Nombre_Cliente LIKE '%' + @Nombre_Cliente + '%'))
        ORDER BY dr.Fecha_Reserva DESC, d.Hora_Inicio;
        RETURN;
    END

    IF @Operacion = 'A'
    BEGIN
        DECLARE @IdCancha INT, @DiaSemana VARCHAR(20), @HoraInicio TIME(0), @HoraFin TIME(0),
                @DispActiva BIT, @EstadoCancha VARCHAR(20), @Tel VARCHAR(50) = LTRIM(RTRIM(@Telefono_Cliente));

        SELECT @IdCancha = d.Id_cancha, @DiaSemana = d.Dia_Semana, @HoraInicio = d.Hora_Inicio,
               @HoraFin = d.Hora_Fin, @DispActiva = d.Disponible, @EstadoCancha = c.Estado
        FROM dbo.Disponibilidad d INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
        WHERE d.Id_disponibilidad = @Id_disponibilidad;

        DECLARE @InicioSem DATE = DATEADD(DAY, 1 - DATEPART(WEEKDAY, @Fecha_Reserva), @Fecha_Reserva);
        DECLARE @FinSem DATE = DATEADD(DAY, 7 - DATEPART(WEEKDAY, @Fecha_Reserva), @Fecha_Reserva);
        DECLARE @CantDia INT = 0, @CantSemana INT = 0;

        SELECT @CantDia    = SUM(CASE WHEN dr.Fecha_Reserva = @Fecha_Reserva THEN 1 ELSE 0 END),
               @CantSemana = COUNT(*)
        FROM dbo.Reserva r INNER JOIN dbo.Detalle_Reserva dr ON dr.Id_reserva = r.Id_reserva
        WHERE r.Telefono_Cliente = @Tel AND r.Estado IN ('Pendiente', 'Confirmada')
          AND dr.Fecha_Reserva BETWEEN @InicioSem AND @FinSem;

        DECLARE @ReqStartMin INT = dbo.fn_MinutosOperativos(@HoraInicio, 0);
        DECLARE @ReqEndMin INT   = dbo.fn_MinutosOperativos(@HoraFin, 1);

        DECLARE @Err VARCHAR(255) = CASE
            WHEN NOT EXISTS (SELECT 1 FROM dbo.Usuario u INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
                             WHERE u.Id_usuario = @Id_usuario_creador AND u.Activo = 1 AND UPPER(r.Nombre_Rol) = 'CANCHERO')
                THEN 'Solo los usuarios con rol Canchero estan autorizados para registrar nuevas reservas.'
            WHEN @HoraInicio IS NULL THEN 'El horario/turno seleccionado no existe.'
            WHEN @EstadoCancha <> 'Activa' THEN 'No es posible reservar en una cancha inactiva.'
            WHEN @DispActiva = 0 THEN 'El horario seleccionado no se encuentra habilitado.'
            WHEN @HoraInicio >= '02:00' AND @HoraInicio < '10:00' THEN 'Horario no permitido. El polideportivo opera de 10:00 a 02:00 hs.'
            WHEN DATEADD(MINUTE, @ReqStartMin, CAST(@Fecha_Reserva AS DATETIME)) <= GETDATE() THEN 'No es posible reservar turnos en fechas u horarios pasados.'
            WHEN @Fecha_Reserva > DATEADD(DAY, 30, CAST(GETDATE() AS DATE)) THEN 'No se pueden realizar reservas con mas de 30 dias de anticipacion.'
            WHEN ISNULL(@CantDia, 0) >= 2 THEN 'El cliente ya posee 2 reservas activas para esta fecha (limite diario alcanzado).'
            WHEN ISNULL(@CantSemana, 0) >= 4 THEN 'El cliente ya posee 4 reservas activas en esta semana (limite semanal alcanzado).'
        END;
        IF @Err IS NOT NULL BEGIN RAISERROR(@Err, 16, 1); RETURN; END

        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRY
            BEGIN TRANSACTION;

            IF EXISTS (
                SELECT 1 FROM dbo.Detalle_Reserva dr WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.Reserva r WITH (UPDLOCK, HOLDLOCK) ON dr.Id_reserva = r.Id_reserva
                INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
                WHERE d.Id_cancha = @IdCancha AND dr.Fecha_Reserva = @Fecha_Reserva AND r.Estado <> 'Cancelada'
                  AND @ReqStartMin < dbo.fn_MinutosOperativos(d.Hora_Fin, 1)
                  AND @ReqEndMin   > dbo.fn_MinutosOperativos(d.Hora_Inicio, 0)
            )
            BEGIN ROLLBACK TRANSACTION; RAISERROR('La cancha ya posee una reserva activa para el mismo dia y horario.', 16, 1); RETURN; END

            IF EXISTS (
                SELECT 1 FROM dbo.Actividad a
                WHERE a.Id_cancha = @IdCancha AND a.Dia_Semana = @DiaSemana AND a.Estado = 'Activa'
                  AND @Fecha_Reserva BETWEEN a.Fecha_Inicio AND a.Fecha_Fin
                  AND @ReqStartMin < dbo.fn_MinutosOperativos(a.Hora_Fin, 1)
                  AND @ReqEndMin   > dbo.fn_MinutosOperativos(a.Hora_Inicio, 0)
            )
            BEGIN ROLLBACK TRANSACTION; RAISERROR('El horario seleccionado se encuentra ocupado por una actividad programada.', 16, 1); RETURN; END

            DELETE dr FROM dbo.Detalle_Reserva dr INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
            WHERE dr.Id_disponibilidad = @Id_disponibilidad AND dr.Fecha_Reserva = @Fecha_Reserva AND r.Estado = 'Cancelada';

            INSERT INTO dbo.Reserva (Nombre_Cliente, Telefono_Cliente, Id_usuario_creador, Estado, Monto_Total, Fecha_Creacion)
            VALUES (LTRIM(RTRIM(@Nombre_Cliente)), @Tel, @Id_usuario_creador, 'Pendiente', ISNULL(@Monto_Total, 0), GETDATE());
            DECLARE @NuevoIdReserva INT = SCOPE_IDENTITY();

            INSERT INTO dbo.Detalle_Reserva (Id_reserva, Id_disponibilidad, Fecha_Reserva, Precio)
            VALUES (@NuevoIdReserva, @Id_disponibilidad, @Fecha_Reserva, ISNULL(@Monto_Total, 0));

            COMMIT TRANSACTION;
            SELECT @NuevoIdReserva AS NuevoId;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
            THROW;
        END CATCH
    END
    ELSE IF @Operacion = 'M'
        UPDATE dbo.Reserva SET Estado = @Estado WHERE Id_reserva = @Id_reserva;
    ELSE IF @Operacion = 'B'
        UPDATE dbo.Reserva SET Estado = 'Cancelada' WHERE Id_reserva = @Id_reserva;
END;
GO

-- ============================================================================
-- 8. dbo.sp_ABM_Actividad
--    Operaciones: A (Alta + validar solapamiento), M (Modif + validar),
--                 B (Cancelar), L (Auto-finalizar vencidas + Listar), V (Solo validar)
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_ABM_Actividad
    @Operacion CHAR(1),
    @Id_actividad INT = NULL,
    @Id_profesor INT = NULL,
    @Id_cancha INT = NULL,
    @Nombre VARCHAR(100) = NULL,
    @Descripcion VARCHAR(255) = NULL,
    @Dia_Semana VARCHAR(20) = NULL,
    @Hora_Inicio TIME = NULL,
    @Hora_Fin TIME = NULL,
    @Fecha_Inicio DATE = NULL,
    @Fecha_Fin DATE = NULL,
    @Estado VARCHAR(20) = NULL,
    @Id_usuario_ejecutor INT = NULL,
    @Id_tipo_deporte INT = NULL,
    @HaySolapamiento BIT = NULL OUTPUT,
    @TipoConflicto VARCHAR(50) = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @Operacion = UPPER(@Operacion);

    IF @Operacion = 'L'
    BEGIN
        UPDATE dbo.Actividad SET Estado = 'Finalizada'
        WHERE Estado = 'Activa' AND Fecha_Fin < CAST(GETDATE() AS DATE);

        SELECT a.Id_actividad, a.Nombre, a.Descripcion, a.Id_cancha, c.Nombre AS NombreCancha,
               td.Nombre AS NombreDeporte, a.Dia_Semana, a.Hora_Inicio, a.Hora_Fin,
               a.Fecha_Inicio, a.Fecha_Fin, a.Id_profesor,
               u.Nombre + ' ' + u.Apellido AS NombreProfesor, a.Estado
        FROM dbo.Actividad a
        INNER JOIN dbo.Cancha c ON a.Id_cancha = c.Id_cancha
        INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
        LEFT JOIN dbo.Usuario u ON a.Id_profesor = u.Id_usuario
        WHERE (@Estado IS NULL OR a.Estado = @Estado)
          AND (@Id_profesor IS NULL OR a.Id_profesor = @Id_profesor)
          AND (@Id_cancha IS NULL OR a.Id_cancha = @Id_cancha)
          AND (@Id_tipo_deporte IS NULL OR c.Id_tipo_deporte = @Id_tipo_deporte)
        ORDER BY CASE a.Dia_Semana
            WHEN 'Lunes' THEN 1 WHEN 'Martes' THEN 2 WHEN 'Miercoles' THEN 3
            WHEN 'Jueves' THEN 4 WHEN 'Viernes' THEN 5 WHEN 'Sabado' THEN 6
            WHEN 'Domingo' THEN 7 ELSE 8 END, a.Hora_Inicio;
        RETURN;
    END

    IF @Operacion = 'B'
    BEGIN
        UPDATE dbo.Actividad SET Estado = 'Cancelada' WHERE Id_actividad = @Id_actividad;
        RETURN;
    END

    -- Validacion de roles en Alta
    IF @Operacion = 'A'
    BEGIN
        DECLARE @ErrRol VARCHAR(200) = CASE
            WHEN NOT EXISTS (SELECT 1 FROM dbo.Usuario u INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
                             WHERE u.Id_usuario = @Id_usuario_ejecutor AND u.Activo = 1 AND UPPER(r.Nombre_Rol) = 'PROFESOR')
                THEN 'Solo los usuarios con rol Profesor estan autorizados para crear nuevas actividades.'
            WHEN NOT EXISTS (SELECT 1 FROM dbo.Usuario u INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
                             WHERE u.Id_usuario = @Id_profesor AND u.Activo = 1 AND UPPER(r.Nombre_Rol) = 'PROFESOR')
                THEN 'La actividad debe estar asignada a un usuario activo con rol Profesor.'
        END;
        IF @ErrRol IS NOT NULL BEGIN RAISERROR(@ErrRol, 16, 1); RETURN; END
    END

    -- Validacion de solapamientos (Cancha con 15 min de margen, Reservas y Profesor)
    IF @Operacion IN ('A', 'M', 'V') AND ISNULL(@Estado, 'Activa') = 'Activa'
    BEGIN
        DECLARE @ReqStartMin INT = dbo.fn_MinutosOperativos(@Hora_Inicio, 0);
        DECLARE @ReqEndMin INT   = dbo.fn_MinutosOperativos(@Hora_Fin, 1);

        SET @TipoConflicto = CASE
            WHEN EXISTS (
                SELECT 1 FROM dbo.Actividad
                WHERE Id_cancha = @Id_cancha AND Dia_Semana = @Dia_Semana AND Estado = 'Activa'
                  AND (@Id_actividad IS NULL OR Id_actividad <> @Id_actividad)
                  AND NOT (@Fecha_Fin < Fecha_Inicio OR @Fecha_Inicio > Fecha_Fin)
                  AND (@ReqStartMin - 15) < dbo.fn_MinutosOperativos(Hora_Fin, 1)
                  AND (@ReqEndMin + 15)   > dbo.fn_MinutosOperativos(Hora_Inicio, 0)
            ) THEN 'CANCHA'
            WHEN EXISTS (
                SELECT 1 FROM dbo.Disponibilidad d
                INNER JOIN dbo.Detalle_Reserva dr ON d.Id_disponibilidad = dr.Id_disponibilidad
                INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
                WHERE d.Id_cancha = @Id_cancha AND d.Dia_Semana = @Dia_Semana AND r.Estado <> 'Cancelada'
                  AND dr.Fecha_Reserva BETWEEN @Fecha_Inicio AND @Fecha_Fin
                  AND @ReqStartMin < dbo.fn_MinutosOperativos(d.Hora_Fin, 1)
                  AND @ReqEndMin   > dbo.fn_MinutosOperativos(d.Hora_Inicio, 0)
            ) THEN 'RESERVA'
            WHEN @Id_profesor IS NOT NULL AND EXISTS (
                SELECT 1 FROM dbo.Actividad
                WHERE Id_profesor = @Id_profesor AND Dia_Semana = @Dia_Semana AND Estado = 'Activa'
                  AND (@Id_actividad IS NULL OR Id_actividad <> @Id_actividad)
                  AND NOT (@Fecha_Fin < Fecha_Inicio OR @Fecha_Inicio > Fecha_Fin)
                  AND @ReqStartMin < dbo.fn_MinutosOperativos(Hora_Fin, 1)
                  AND @ReqEndMin   > dbo.fn_MinutosOperativos(Hora_Inicio, 0)
            ) THEN 'PROFESOR'
        END;
        SET @HaySolapamiento = CASE WHEN @TipoConflicto IS NOT NULL THEN 1 ELSE 0 END;

        IF @Operacion = 'V' RETURN;
        IF @HaySolapamiento = 1
        BEGIN
            DECLARE @MsgConf VARCHAR(200) = CASE @TipoConflicto
                WHEN 'CANCHA'   THEN 'Existe otra actividad en esa cancha dentro del horario o margen de 15 minutos.'
                WHEN 'RESERVA'  THEN 'Existen reservas activas en esa cancha para el rango de fechas y horario indicado.'
                WHEN 'PROFESOR' THEN 'El profesor ya tiene otra actividad asignada en ese mismo dia y horario.'
            END;
            RAISERROR(@MsgConf, 16, 1);
            RETURN;
        END
    END

    IF @Operacion = 'A'
    BEGIN
        INSERT INTO dbo.Actividad (Id_profesor, Id_cancha, Nombre, Descripcion, Dia_Semana, Hora_Inicio, Hora_Fin, Fecha_Inicio, Fecha_Fin, Estado)
        VALUES (@Id_profesor, @Id_cancha, @Nombre, @Descripcion, @Dia_Semana, @Hora_Inicio, @Hora_Fin, @Fecha_Inicio, @Fecha_Fin, ISNULL(@Estado, 'Activa'));
        SELECT SCOPE_IDENTITY() AS NuevoId;
    END
    ELSE IF @Operacion = 'M'
        UPDATE dbo.Actividad
        SET Id_profesor = @Id_profesor, Id_cancha = @Id_cancha, Nombre = @Nombre, Descripcion = @Descripcion,
            Dia_Semana = @Dia_Semana, Hora_Inicio = @Hora_Inicio, Hora_Fin = @Hora_Fin,
            Fecha_Inicio = @Fecha_Inicio, Fecha_Fin = @Fecha_Fin, Estado = @Estado
        WHERE Id_actividad = @Id_actividad;
END;
GO

-- ============================================================================
-- 9. dbo.sp_Dashboard
--    Modos: ADMIN / GERENTE (6 Result Sets), CANCHERO (Reservas hoy), PROFESOR (Proxima actividad)
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard
    @Modo VARCHAR(20) = 'ADMIN',
    @IdProfesor INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Modo = UPPER(@Modo);

    IF @Modo IN ('ADMIN', 'GERENTE')
    BEGIN
        DECLARE @Anio INT = YEAR(GETDATE()), @Mes INT = MONTH(GETDATE());

        -- RS1: Ganancias y total de reservas del mes
        SELECT ISNULL(SUM(dr.Precio), 0) AS GananciasMes, COUNT(DISTINCT r.Id_reserva) AS TotalReservasMes
        FROM dbo.Reserva r INNER JOIN dbo.Detalle_Reserva dr ON dr.Id_reserva = r.Id_reserva
        WHERE r.Estado IN ('Efectuada', 'Confirmada') AND YEAR(dr.Fecha_Reserva) = @Anio AND MONTH(dr.Fecha_Reserva) = @Mes;

        -- RS2: Cancha mas reservada del mes
        SELECT TOP 1 c.Nombre AS NombreCancha, td.Nombre AS TipoDeporte, COUNT(*) AS TotalReservas
        FROM dbo.Detalle_Reserva dr
        INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
        INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
        INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
        INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
        WHERE r.Estado IN ('Efectuada', 'Confirmada', 'Pendiente') AND YEAR(dr.Fecha_Reserva) = @Anio AND MONTH(dr.Fecha_Reserva) = @Mes
        GROUP BY c.Nombre, td.Nombre ORDER BY TotalReservas DESC;

        -- RS3: Franja horaria mas reservada del mes
        SELECT TOP 1 CONVERT(VARCHAR(5), d.Hora_Inicio, 108) + ' - ' + CONVERT(VARCHAR(5), d.Hora_Fin, 108) AS FranjaHoraria,
               COUNT(*) AS TotalReservas
        FROM dbo.Detalle_Reserva dr
        INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
        INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
        WHERE r.Estado IN ('Efectuada', 'Confirmada', 'Pendiente') AND YEAR(dr.Fecha_Reserva) = @Anio AND MONTH(dr.Fecha_Reserva) = @Mes
        GROUP BY d.Hora_Inicio, d.Hora_Fin ORDER BY TotalReservas DESC;

        -- RS4: Ganancias por deporte del mes
        SELECT td.Nombre AS Deporte, ISNULL(SUM(dr.Precio), 0) AS Total
        FROM dbo.Detalle_Reserva dr
        INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
        INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
        INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
        INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
        WHERE r.Estado IN ('Efectuada', 'Confirmada') AND YEAR(dr.Fecha_Reserva) = @Anio AND MONTH(dr.Fecha_Reserva) = @Mes
        GROUP BY td.Nombre ORDER BY Total DESC;

        -- RS5: Top 5 canchas mas reservadas del mes
        SELECT TOP 5 c.Nombre AS Cancha, COUNT(*) AS Total
        FROM dbo.Detalle_Reserva dr
        INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
        INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
        INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
        WHERE r.Estado IN ('Efectuada', 'Confirmada', 'Pendiente') AND YEAR(dr.Fecha_Reserva) = @Anio AND MONTH(dr.Fecha_Reserva) = @Mes
        GROUP BY c.Nombre ORDER BY Total DESC;

        -- RS6: Top 5 horas mas reservadas del mes
        SELECT TOP 5 CONVERT(VARCHAR(5), d.Hora_Inicio, 108) + '-' + CONVERT(VARCHAR(5), d.Hora_Fin, 108) AS Franja,
               COUNT(*) AS Total
        FROM dbo.Detalle_Reserva dr
        INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
        INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
        WHERE r.Estado IN ('Efectuada', 'Confirmada', 'Pendiente') AND YEAR(dr.Fecha_Reserva) = @Anio AND MONTH(dr.Fecha_Reserva) = @Mes
        GROUP BY d.Hora_Inicio, d.Hora_Fin ORDER BY Total DESC;
    END
    ELSE IF @Modo = 'CANCHERO'
    BEGIN
        SELECT r.Id_reserva, r.Nombre_Cliente AS NombreCliente, r.Telefono_Cliente,
               c.Nombre AS NombreCancha, td.Nombre AS TipoDeporte, d.Hora_Inicio, d.Hora_Fin, r.Estado
        FROM dbo.Reserva r
        INNER JOIN dbo.Detalle_Reserva dr ON dr.Id_reserva = r.Id_reserva
        INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
        INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
        INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
        WHERE CAST(dr.Fecha_Reserva AS DATE) = CAST(GETDATE() AS DATE)
          AND r.Estado IN ('Confirmada', 'Pendiente', 'Efectuada')
        ORDER BY dbo.fn_MinutosOperativos(d.Hora_Inicio, 0);
    END
    ELSE IF @Modo = 'PROFESOR'
    BEGIN
        SET DATEFIRST 7;
        SELECT TOP 1 a.Nombre, a.Descripcion, c.Nombre AS NombreCancha, td.Nombre AS TipoDeporte,
               a.Dia_Semana, a.Hora_Inicio, a.Hora_Fin, a.Fecha_Inicio, a.Fecha_Fin
        FROM dbo.Actividad a
        INNER JOIN dbo.Cancha c ON a.Id_cancha = c.Id_cancha
        INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
        WHERE a.Id_profesor = @IdProfesor AND a.Estado = 'Activa' AND a.Fecha_Fin >= CAST(GETDATE() AS DATE)
        ORDER BY (CASE a.Dia_Semana
            WHEN 'Domingo' THEN 1 WHEN 'Lunes' THEN 2 WHEN 'Martes' THEN 3 WHEN 'Miercoles' THEN 4
            WHEN 'Jueves' THEN 5 WHEN 'Viernes' THEN 6 WHEN 'Sabado' THEN 7 ELSE 8 END
            - DATEPART(WEEKDAY, GETDATE()) + 7) % 7 ASC, a.Hora_Inicio ASC;
    END
END;
GO

-- ============================================================================
-- 10. dbo.sp_Reportes
--     @Tipo: 1=Reservas Filtradas, 2=Estadistica por Estado,
--            3=Canchas Mas Reservadas, 4=Reservas por Cliente
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_Reportes
    @Tipo TINYINT,
    @FechaDesde DATE = NULL,
    @FechaHasta DATE = NULL,
    @Estado VARCHAR(20) = NULL,
    @Id_cancha INT = NULL,
    @Id_tipo_deporte INT = NULL,
    @Criterio VARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Estado   = NULLIF(LTRIM(RTRIM(@Estado)), '');
    SET @Criterio = NULLIF(LTRIM(RTRIM(@Criterio)), '');

    IF @Tipo = 1
        SELECT r.Id_reserva, r.Fecha_Creacion, r.Nombre_Cliente, r.Telefono_Cliente, r.Estado, r.Monto_Total,
               u.Nombre + ' ' + u.Apellido AS Creador_Reserva, c.Nombre AS Cancha, td.Nombre AS Deporte,
               dr.Fecha_Reserva, disp.Hora_Inicio, disp.Hora_Fin
        FROM dbo.Reserva r
        INNER JOIN dbo.Usuario u ON r.Id_usuario_creador = u.Id_usuario
        INNER JOIN dbo.Detalle_Reserva dr ON r.Id_reserva = dr.Id_reserva
        INNER JOIN dbo.Disponibilidad disp ON dr.Id_disponibilidad = disp.Id_disponibilidad
        INNER JOIN dbo.Cancha c ON disp.Id_cancha = c.Id_cancha
        INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
        WHERE (@FechaDesde IS NULL OR dr.Fecha_Reserva >= @FechaDesde)
          AND (@FechaHasta IS NULL OR dr.Fecha_Reserva <= @FechaHasta)
          AND (@Estado IS NULL OR @Estado = 'TODOS' OR r.Estado = @Estado)
          AND (ISNULL(@Id_cancha, 0) = 0 OR c.Id_cancha = @Id_cancha)
          AND (ISNULL(@Id_tipo_deporte, 0) = 0 OR td.Id_tipo_deporte = @Id_tipo_deporte)
          AND (@Criterio IS NULL OR r.Nombre_Cliente LIKE '%' + @Criterio + '%' OR r.Telefono_Cliente LIKE '%' + @Criterio + '%')
        ORDER BY dr.Fecha_Reserva DESC, disp.Hora_Inicio DESC;

    ELSE IF @Tipo = 2
        SELECT r.Estado, COUNT(DISTINCT r.Id_reserva) AS Cantidad_Reservas,
               ISNULL(SUM(r.Monto_Total), 0) AS Monto_Total_Facturado
        FROM dbo.Reserva r INNER JOIN dbo.Detalle_Reserva dr ON r.Id_reserva = dr.Id_reserva
        WHERE (@FechaDesde IS NULL OR dr.Fecha_Reserva >= @FechaDesde)
          AND (@FechaHasta IS NULL OR dr.Fecha_Reserva <= @FechaHasta)
        GROUP BY r.Estado ORDER BY Cantidad_Reservas DESC;

    ELSE IF @Tipo = 3
        SELECT c.Nombre AS Cancha, td.Nombre AS Deporte,
               COUNT(dr.Id_detalle_reserva) AS Total_Turnos_Reservados,
               ISNULL(SUM(dr.Precio), 0) AS Total_Recaudado
        FROM dbo.Cancha c
        INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
        LEFT JOIN dbo.Disponibilidad disp ON c.Id_cancha = disp.Id_cancha
        LEFT JOIN dbo.Detalle_Reserva dr ON disp.Id_disponibilidad = dr.Id_disponibilidad
        LEFT JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva AND r.Estado <> 'Cancelada'
        WHERE (@FechaDesde IS NULL OR dr.Fecha_Reserva >= @FechaDesde)
          AND (@FechaHasta IS NULL OR dr.Fecha_Reserva <= @FechaHasta)
        GROUP BY c.Nombre, td.Nombre ORDER BY Total_Turnos_Reservados DESC;

    ELSE IF @Tipo = 4
        SELECT r.Nombre_Cliente, r.Telefono_Cliente, COUNT(r.Id_reserva) AS Total_Reservas,
               SUM(CASE WHEN r.Estado IN ('Efectuada', 'Confirmada') THEN 1 ELSE 0 END) AS Reservas_Efectivas,
               SUM(CASE WHEN r.Estado = 'Cancelada' THEN 1 ELSE 0 END) AS Reservas_Canceladas,
               ISNULL(SUM(r.Monto_Total), 0) AS Total_Gastado
        FROM dbo.Reserva r
        WHERE (@Criterio IS NULL OR r.Nombre_Cliente LIKE '%' + @Criterio + '%' OR r.Telefono_Cliente LIKE '%' + @Criterio + '%')
        GROUP BY r.Nombre_Cliente, r.Telefono_Cliente ORDER BY Total_Reservas DESC;
END;
GO

-- ============================================================================
-- 11. dbo.sp_Historial_Backup (A: Registrar, L: Listar)
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_Historial_Backup
    @Operacion CHAR(1) = 'L',
    @Id_usuario INT = NULL,
    @Ruta_Archivo VARCHAR(500) = NULL,
    @Nombre_Archivo VARCHAR(255) = NULL,
    @Tamano_MB DECIMAL(10,2) = NULL,
    @Descripcion VARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Operacion = UPPER(@Operacion);

    IF @Operacion = 'A'
    BEGIN
        INSERT INTO dbo.Historial_Backup (Id_usuario, Fecha_Hora, Ruta_Archivo, Nombre_Archivo, Tamano_MB, Descripcion)
        VALUES (@Id_usuario, GETDATE(), @Ruta_Archivo, @Nombre_Archivo, @Tamano_MB, LTRIM(RTRIM(@Descripcion)));
        SELECT SCOPE_IDENTITY() AS IdBackup;
    END
    ELSE
        SELECT hb.Id_backup, hb.Fecha_Hora, hb.Nombre_Archivo, hb.Ruta_Archivo, hb.Tamano_MB,
               hb.Descripcion, u.Nombre + ' ' + u.Apellido AS UsuarioResponsable, u.Email AS EmailUsuario
        FROM dbo.Historial_Backup hb
        INNER JOIN dbo.Usuario u ON hb.Id_usuario = u.Id_usuario
        ORDER BY hb.Fecha_Hora DESC;
END;
GO
