-- ============================================================================
-- CODIGO FUENTE DE TODOS LOS PROCEDIMIENTOS ALMACENADOS (42 SPs)
-- Base de Datos: PolideportivoDB (.\SQLEXPRESS)
-- ============================================================================
USE PolideportivoDB;
GO

-- ----------------------------------------------------------------------------
-- 1. dbo.sp_ABM_Actividad
-- ----------------------------------------------------------------------------
-- ============ sp_ABM_Actividad ============
CREATE   PROCEDURE dbo.sp_ABM_Actividad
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
    @Estado VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Operacion = 'A'
    BEGIN
        INSERT INTO dbo.Actividad (Id_profesor, Id_cancha, Nombre, Descripcion, Dia_Semana, Hora_Inicio, Hora_Fin, Fecha_Inicio, Fecha_Fin, Estado)
        VALUES (@Id_profesor, @Id_cancha, @Nombre, @Descripcion, @Dia_Semana, @Hora_Inicio, @Hora_Fin, @Fecha_Inicio, @Fecha_Fin, ISNULL(@Estado,'Activa'));
        SELECT SCOPE_IDENTITY() AS NuevoId;
    END
    ELSE IF @Operacion = 'M'
    BEGIN
        UPDATE dbo.Actividad SET
            Id_profesor = @Id_profesor,
            Id_cancha = @Id_cancha,
            Nombre = @Nombre,
            Descripcion = @Descripcion,
            Dia_Semana = @Dia_Semana,
            Hora_Inicio = @Hora_Inicio,
            Hora_Fin = @Hora_Fin,
            Fecha_Inicio = @Fecha_Inicio,
            Fecha_Fin = @Fecha_Fin,
            Estado = @Estado
        WHERE Id_actividad = @Id_actividad;
    END
    ELSE IF @Operacion = 'B'
    BEGIN
        UPDATE dbo.Actividad SET Estado = 'Cancelada' WHERE Id_actividad = @Id_actividad;
    END
END
GO

-- ----------------------------------------------------------------------------
-- 2. dbo.sp_ABM_Cancha
-- ----------------------------------------------------------------------------
-- 4. sp_ABM_Cancha: bloquear desactivaciÃ³n si hay actividades activas o reservas futuras pendientes/confirmadas
CREATE   PROCEDURE dbo.sp_ABM_Cancha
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
    IF @Operacion = 'A'
    BEGIN
        INSERT INTO dbo.Cancha (Nombre, Descripcion, Precio_Hora, Ubicacion, Id_tipo_deporte, Estado, Fecha_Alta)
        VALUES (@Nombre, @Descripcion, @Precio_Hora, @Ubicacion, @Id_tipo_deporte, ISNULL(@Estado,'Activa'), GETDATE());
        SELECT SCOPE_IDENTITY() AS NuevoId;
    END
    ELSE IF @Operacion = 'M' OR @Operacion = 'B'
    BEGIN
        DECLARE @EstadoDestino VARCHAR(20) = CASE WHEN @Operacion = 'B' THEN 'Inactiva' ELSE @Estado END;

        IF @EstadoDestino = 'Inactiva'
        BEGIN
            IF EXISTS (
                SELECT 1 FROM dbo.Actividad
                WHERE Id_cancha = @Id_cancha
                  AND Estado = 'Activa'
                  AND Fecha_Fin >= CAST(GETDATE() AS DATE)
            )
            BEGIN
                RAISERROR('No se puede dar de baja la cancha porque posee actividades activas asignadas. Cancele las actividades primero.', 16, 1);
                RETURN;
            END

            IF EXISTS (
                SELECT 1
                FROM dbo.Detalle_Reserva dr
                INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
                INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
                WHERE d.Id_cancha = @Id_cancha
                  AND r.Estado IN ('Pendiente', 'Confirmada')
                  AND dr.Fecha_Reserva >= CAST(GETDATE() AS DATE)
            )
            BEGIN
                RAISERROR('No se puede dar de baja la cancha porque posee reservas futuras pendientes o confirmadas. Cancele las reservas primero.', 16, 1);
                RETURN;
            END
        END

        IF @Operacion = 'M'
        BEGIN
            UPDATE dbo.Cancha SET
                Nombre = @Nombre,
                Descripcion = @Descripcion,
                Precio_Hora = @Precio_Hora,
                Ubicacion = @Ubicacion,
                Id_tipo_deporte = @Id_tipo_deporte,
                Estado = @Estado
            WHERE Id_cancha = @Id_cancha;
        END
        ELSE
        BEGIN
            UPDATE dbo.Cancha SET Estado = 'Inactiva' WHERE Id_cancha = @Id_cancha;
        END
    END
END;
GO

-- ----------------------------------------------------------------------------
-- 3. dbo.sp_ABM_Disponibilidad
-- ----------------------------------------------------------------------------
-- ============ sp_ABM_Disponibilidad ============
CREATE   PROCEDURE dbo.sp_ABM_Disponibilidad
    @Operacion CHAR(1),
    @Id_disponibilidad INT = NULL,
    @Id_cancha INT = NULL,
    @Dia_Semana VARCHAR(20) = NULL,
    @Hora_Inicio TIME = NULL,
    @Hora_Fin TIME = NULL,
    @Disponible BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Operacion = 'A'
    BEGIN
        INSERT INTO dbo.Disponibilidad (Id_cancha, Dia_Semana, Hora_Inicio, Hora_Fin, Disponible)
        VALUES (@Id_cancha, @Dia_Semana, @Hora_Inicio, @Hora_Fin, ISNULL(@Disponible, 1));
        SELECT SCOPE_IDENTITY() AS NuevoId;
    END
    ELSE IF @Operacion = 'M'
    BEGIN
        UPDATE dbo.Disponibilidad SET
            Dia_Semana = @Dia_Semana,
            Hora_Inicio = @Hora_Inicio,
            Hora_Fin = @Hora_Fin,
            Disponible = @Disponible
        WHERE Id_disponibilidad = @Id_disponibilidad;
    END
    ELSE IF @Operacion = 'B'
    BEGIN
        UPDATE dbo.Disponibilidad SET Disponible = 0 WHERE Id_disponibilidad = @Id_disponibilidad;
    END
END
GO

-- ----------------------------------------------------------------------------
-- 4. dbo.sp_ABM_Reserva
-- ----------------------------------------------------------------------------
-- 5. sp_ABM_Reserva: control transaccional estricto contra reservas simultÃ¡neas / duplicadas mismo dÃ­a, hora y cancha
CREATE   PROCEDURE dbo.sp_ABM_Reserva
    @Operacion CHAR(1),
    @Id_reserva INT = NULL,
    @Nombre_Cliente VARCHAR(200) = NULL,
    @Telefono_Cliente VARCHAR(50) = NULL,
    @Id_disponibilidad INT = NULL,
    @Fecha_Reserva DATE = NULL,
    @Monto_Total DECIMAL(10,2) = NULL,
    @Estado VARCHAR(20) = NULL,
    @Id_usuario_creador INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Operacion = 'A'
    BEGIN
        DECLARE @IdCancha INT;
        DECLARE @DiaSemana VARCHAR(20);
        DECLARE @HoraInicio TIME(0);
        DECLARE @HoraFin TIME(0);
        DECLARE @DispActiva BIT;
        DECLARE @EstadoCancha VARCHAR(20);

        SELECT
            @IdCancha = d.Id_cancha,
            @DiaSemana = d.Dia_Semana,
            @HoraInicio = d.Hora_Inicio,
            @HoraFin = d.Hora_Fin,
            @DispActiva = d.Disponible,
            @EstadoCancha = c.Estado
        FROM dbo.Disponibilidad d
        INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
        WHERE d.Id_disponibilidad = @Id_disponibilidad;

        IF @HoraInicio IS NULL
        BEGIN
            RAISERROR('El horario/turno seleccionado no existe.', 16, 1);
            RETURN;
        END

        IF @EstadoCancha <> 'Activa'
        BEGIN
            RAISERROR('No es posible reservar en una cancha inactiva.', 16, 1);
            RETURN;
        END

        IF @DispActiva = 0
        BEGIN
            RAISERROR('El horario seleccionado no se encuentra habilitado.', 16, 1);
            RETURN;
        END

        -- Validar horario permitido (10:00 a 02:00 -> NO permitido 02:00 a 09:59)
        IF @HoraInicio >= '02:00' AND @HoraInicio < '10:00'
        BEGIN
            RAISERROR('Horario no permitido. El polideportivo opera de 10:00 a 02:00 hs.', 16, 1);
            RETURN;
        END

        -- Validar fecha pasada o momento ya transcurrido
        DECLARE @FechaHoraTurno DATETIME;
        IF @HoraInicio < '06:00'
            SET @FechaHoraTurno = DATEADD(DAY, 1, CAST(CAST(@Fecha_Reserva AS VARCHAR(10)) + ' ' + CAST(@HoraInicio AS VARCHAR(8)) AS DATETIME));
        ELSE
            SET @FechaHoraTurno = CAST(CAST(@Fecha_Reserva AS VARCHAR(10)) + ' ' + CAST(@HoraInicio AS VARCHAR(8)) AS DATETIME);

        IF @FechaHoraTurno <= GETDATE()
        BEGIN
            RAISERROR('No es posible reservar turnos en fechas u horarios pasados.', 16, 1);
            RETURN;
        END

        -- Validar anticipaciÃ³n mÃ¡xima (30 dÃ­as)
        IF @Fecha_Reserva > DATEADD(DAY, 30, CAST(GETDATE() AS DATE))
        BEGIN
            RAISERROR('No se pueden realizar reservas con mas de 30 dias de anticipacion.', 16, 1);
            RETURN;
        END

        -- Validar mÃ¡ximo de reservas por cliente (2 por dÃ­a, 4 por semana)
        DECLARE @CantDia INT, @CantSemana INT;
        EXEC dbo.sp_Contar_Reservas_Cliente @Telefono_Cliente, @Fecha_Reserva, @CantDia OUTPUT, @CantSemana OUTPUT;
        IF @CantDia >= 2
        BEGIN
            RAISERROR('El cliente ya posee 2 reservas activas para esta fecha (limite diario alcanzado).', 16, 1);
            RETURN;
        END
        IF @CantSemana >= 4
        BEGIN
            RAISERROR('El cliente ya posee 4 reservas activas en esta semana (limite semanal alcanzado).', 16, 1);
            RETURN;
        END

        -- Normalizar intervalo en minutos (manejo de cruce de medianoche 00:00-02:00)
        DECLARE @ReqStartMin INT = CASE WHEN @HoraInicio < '06:00' THEN DATEDIFF(MINUTE, '00:00', @HoraInicio) + 1440 ELSE DATEDIFF(MINUTE, '00:00', @HoraInicio) END;
        DECLARE @ReqEndMin INT = CASE WHEN @HoraFin <= '06:00' THEN DATEDIFF(MINUTE, '00:00', @HoraFin) + 1440 ELSE DATEDIFF(MINUTE, '00:00', @HoraFin) END;

        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRY
            BEGIN TRANSACTION;

            -- Bloquear posibles filas concurrentes para misma cancha, fecha y rango horario
            IF EXISTS (
                SELECT 1
                FROM dbo.Detalle_Reserva dr WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.Reserva r WITH (UPDLOCK, HOLDLOCK) ON dr.Id_reserva = r.Id_reserva
                INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
                WHERE d.Id_cancha = @IdCancha
                  AND dr.Fecha_Reserva = @Fecha_Reserva
                  AND r.Estado NOT IN ('Cancelada')
                  AND @ReqStartMin < (CASE WHEN d.Hora_Fin <= '06:00' THEN DATEDIFF(MINUTE, '00:00', d.Hora_Fin) + 1440 ELSE DATEDIFF(MINUTE, '00:00', d.Hora_Fin) END)
                  AND @ReqEndMin > (CASE WHEN d.Hora_Inicio < '06:00' THEN DATEDIFF(MINUTE, '00:00', d.Hora_Inicio) + 1440 ELSE DATEDIFF(MINUTE, '00:00', d.Hora_Inicio) END)
            )
            BEGIN
                ROLLBACK TRANSACTION;
                RAISERROR('La cancha ya posee una reserva activa para el mismo dÃ­a y horario.', 16, 1);
                RETURN;
            END

            -- Validar que no haya una actividad activa de profesor en esa cancha/dÃ­a/horario
            IF EXISTS (
                SELECT 1
                FROM dbo.Actividad a
                WHERE a.Id_cancha = @IdCancha
                  AND a.Dia_Semana = @DiaSemana
                  AND a.Estado = 'Activa'
                  AND @Fecha_Reserva BETWEEN a.Fecha_Inicio AND a.Fecha_Fin
                  AND @ReqStartMin < (CASE WHEN a.Hora_Fin <= '06:00' THEN DATEDIFF(MINUTE, '00:00', a.Hora_Fin) + 1440 ELSE DATEDIFF(MINUTE, '00:00', a.Hora_Fin) END)
                  AND @ReqEndMin > (CASE WHEN a.Hora_Inicio < '06:00' THEN DATEDIFF(MINUTE, '00:00', a.Hora_Inicio) + 1440 ELSE DATEDIFF(MINUTE, '00:00', a.Hora_Inicio) END)
            )
            BEGIN
                ROLLBACK TRANSACTION;
                RAISERROR('El horario seleccionado se encuentra ocupado por una actividad programada.', 16, 1);
                RETURN;
            END

            -- Si existÃ­a un detalle previo de una reserva cancelada, se elimina
            DELETE dr
            FROM dbo.Detalle_Reserva dr
            INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
            WHERE dr.Id_disponibilidad = @Id_disponibilidad
              AND dr.Fecha_Reserva = @Fecha_Reserva
              AND r.Estado = 'Cancelada';

            DECLARE @NuevoIdReserva INT;
            INSERT INTO dbo.Reserva (Nombre_Cliente, Telefono_Cliente, Id_usuario_creador, Estado, Monto_Total, Fecha_Creacion)
            VALUES (LTRIM(RTRIM(@Nombre_Cliente)), LTRIM(RTRIM(@Telefono_Cliente)), @Id_usuario_creador, 'Pendiente', ISNULL(@Monto_Total, 0), GETDATE());
            SET @NuevoIdReserva = SCOPE_IDENTITY();

            INSERT INTO dbo.Detalle_Reserva (Id_reserva, Id_disponibilidad, Fecha_Reserva, Precio)
            VALUES (@NuevoIdReserva, @Id_disponibilidad, @Fecha_Reserva, ISNULL(@Monto_Total, 0));

            COMMIT TRANSACTION;
            SELECT @NuevoIdReserva AS NuevoId;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0
                ROLLBACK TRANSACTION;
            THROW;
        END CATCH
    END
    ELSE IF @Operacion = 'M'
    BEGIN
        UPDATE dbo.Reserva SET Estado = @Estado WHERE Id_reserva = @Id_reserva;
    END
    ELSE IF @Operacion = 'B'
    BEGIN
        UPDATE dbo.Reserva SET Estado = 'Cancelada' WHERE Id_reserva = @Id_reserva;
    END
END;
GO

-- ----------------------------------------------------------------------------
-- 5. dbo.sp_ABM_Rol
-- ----------------------------------------------------------------------------
-- ============================================================================
-- 2. PROCEDIMIENTOS ALMACENADOS (ROLES Y USUARIOS)
-- ============================================================================

-- SP ABM Rol
CREATE   PROCEDURE dbo.sp_ABM_Rol
    @Operacion CHAR(1),
    @Id_rol INT = NULL,
    @Nombre_Rol VARCHAR(100) = NULL,
    @Descripcion VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Operacion = UPPER(@Operacion);

    -- ALTA
    IF @Operacion = 'A'
    BEGIN
        IF @Nombre_Rol IS NULL OR LTRIM(RTRIM(@Nombre_Rol)) = ''
        BEGIN
            RAISERROR('El nombre del rol es obligatorio.', 16, 1);
            RETURN;
        END

        INSERT INTO dbo.Rol (Nombre_Rol, Descripcion)
        VALUES (@Nombre_Rol, @Descripcion);

        SELECT SCOPE_IDENTITY() AS NuevoId_rol;
    END
    -- BAJA
    ELSE IF @Operacion = 'B'
    BEGIN
        IF @Id_rol IS NULL
        BEGIN
            RAISERROR('Debe especificar el Id_rol para dar de baja.', 16, 1);
            RETURN;
        END

        DELETE FROM dbo.Rol WHERE Id_rol = @Id_rol;
    END
    -- MODIFICACION
    ELSE IF @Operacion = 'M'
    BEGIN
        IF @Id_rol IS NULL OR @Nombre_Rol IS NULL OR LTRIM(RTRIM(@Nombre_Rol)) = ''
        BEGIN
            RAISERROR('Id_rol y Nombre_Rol son requeridos para modificar.', 16, 1);
            RETURN;
        END

        UPDATE dbo.Rol
        SET Nombre_Rol = @Nombre_Rol,
            Descripcion = @Descripcion
        WHERE Id_rol = @Id_rol;
    END
    ELSE
    BEGIN
        RAISERROR('OperaciÃ³n no vÃ¡lida. Use A, B o M.', 16, 1);
    END
END;
GO

-- ----------------------------------------------------------------------------
-- 6. dbo.sp_ABM_Usuario
-- ----------------------------------------------------------------------------
-- 2. Actualizar sp_ABM_Usuario para borrar actividades agendadas al dar de baja / desactivar un profesor
CREATE   PROCEDURE dbo.sp_ABM_Usuario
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
    @Activo BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET @Operacion = UPPER(@Operacion);

    IF @Operacion = 'A'
    BEGIN
        IF @Dni IS NULL OR LTRIM(RTRIM(@Dni)) = ''
        BEGIN
            RAISERROR('El DNI es obligatorio.', 16, 1);
            RETURN;
        END
        IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
        BEGIN
            RAISERROR('El nombre es obligatorio.', 16, 1);
            RETURN;
        END
        IF @Apellido IS NULL OR LTRIM(RTRIM(@Apellido)) = ''
        BEGIN
            RAISERROR('El apellido es obligatorio.', 16, 1);
            RETURN;
        END
        IF @Email IS NULL OR LTRIM(RTRIM(@Email)) = ''
        BEGIN
            RAISERROR('El correo electronico es obligatorio.', 16, 1);
            RETURN;
        END
        IF @Contrasena IS NULL OR LTRIM(RTRIM(@Contrasena)) = ''
        BEGIN
            RAISERROR('La contrasena es obligatoria.', 16, 1);
            RETURN;
        END
        IF @Pregunta_Seguridad IS NULL OR LTRIM(RTRIM(@Pregunta_Seguridad)) = ''
        BEGIN
            RAISERROR('La pregunta de seguridad es obligatoria.', 16, 1);
            RETURN;
        END
        IF @Respuesta_Seguridad IS NULL OR LTRIM(RTRIM(@Respuesta_Seguridad)) = ''
        BEGIN
            RAISERROR('La respuesta de seguridad es obligatoria.', 16, 1);
            RETURN;
        END
        IF @Id_rol IS NULL OR @Id_rol <= 0
        BEGIN
            RAISERROR('Debe seleccionar un rol valido.', 16, 1);
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Dni = LTRIM(RTRIM(@Dni)))
        BEGIN
            RAISERROR('El DNI ingresado ya se encuentra registrado por otro usuario.', 16, 1);
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Email = LTRIM(RTRIM(@Email)))
        BEGIN
            RAISERROR('El correo electronico ya se encuentra registrado por otro usuario.', 16, 1);
            RETURN;
        END

        INSERT INTO dbo.Usuario (
            Dni, Nombre, Apellido, Email, Contrasena, Telefono,
            Pregunta_Seguridad, Respuesta_Seguridad, Id_rol, Activo
        )
        VALUES (
            LTRIM(RTRIM(@Dni)),
            LTRIM(RTRIM(@Nombre)),
            LTRIM(RTRIM(@Apellido)),
            LTRIM(RTRIM(@Email)),
            @Contrasena,
            LTRIM(RTRIM(@Telefono)),
            LTRIM(RTRIM(@Pregunta_Seguridad)),
            LTRIM(RTRIM(@Respuesta_Seguridad)),
            @Id_rol,
            1
        );

        SELECT SCOPE_IDENTITY() AS NuevoId_usuario;
    END
    ELSE IF @Operacion = 'B'
    BEGIN
        IF @Id_usuario IS NULL
        BEGIN
            RAISERROR('Debe especificar el Id_usuario para dar de baja.', 16, 1);
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE Id_usuario = @Id_usuario)
        BEGIN
            RAISERROR('El usuario especificado no existe.', 16, 1);
            RETURN;
        END

        BEGIN TRY
            BEGIN TRANSACTION;

            UPDATE dbo.Usuario
            SET Activo = 0
            WHERE Id_usuario = @Id_usuario;

            -- Si se elimina/da de baja un profesor (o cualquier usuario con actividades asignadas), borrar sus actividades agendadas
            DELETE FROM dbo.Actividad
            WHERE Id_profesor = @Id_usuario;

            COMMIT TRANSACTION;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0
                ROLLBACK TRANSACTION;
            THROW;
        END CATCH
    END
    ELSE IF @Operacion = 'M'
    BEGIN
        IF @Id_usuario IS NULL
        BEGIN
            RAISERROR('Debe especificar el Id_usuario a modificar.', 16, 1);
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE Id_usuario = @Id_usuario)
        BEGIN
            RAISERROR('El usuario especificado no existe.', 16, 1);
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Dni = LTRIM(RTRIM(@Dni)) AND Id_usuario <> @Id_usuario)
        BEGIN
            RAISERROR('El DNI ingresado ya pertenece a otro usuario.', 16, 1);
            RETURN;
        END

        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Email = LTRIM(RTRIM(@Email)) AND Id_usuario <> @Id_usuario)
        BEGIN
            RAISERROR('El correo electronico ya pertenece a otro usuario.', 16, 1);
            RETURN;
        END

        BEGIN TRY
            BEGIN TRANSACTION;

            UPDATE dbo.Usuario
            SET Dni = LTRIM(RTRIM(@Dni)),
                Nombre = LTRIM(RTRIM(@Nombre)),
                Apellido = LTRIM(RTRIM(@Apellido)),
                Email = LTRIM(RTRIM(@Email)),
                Telefono = LTRIM(RTRIM(@Telefono)),
                Pregunta_Seguridad = LTRIM(RTRIM(@Pregunta_Seguridad)),
                Respuesta_Seguridad = LTRIM(RTRIM(@Respuesta_Seguridad)),
                Id_rol = @Id_rol,
                Activo = @Activo,
                Contrasena = CASE WHEN @Contrasena IS NOT NULL AND LTRIM(RTRIM(@Contrasena)) <> '' 
                                  THEN @Contrasena ELSE Contrasena END
            WHERE Id_usuario = @Id_usuario;

            IF @Activo = 0
            BEGIN
                DELETE FROM dbo.Actividad
                WHERE Id_profesor = @Id_usuario;
            END

            COMMIT TRANSACTION;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0
                ROLLBACK TRANSACTION;
            THROW;
        END CATCH
    END
    ELSE
    BEGIN
        RAISERROR('Operacion no valida. Use A (Alta), B (Baja) o M (Modificacion).', 16, 1);
    END
END;
GO

-- ----------------------------------------------------------------------------
-- 7. dbo.sp_AutoEfectuarReservasVencidas
-- ----------------------------------------------------------------------------
-- 1. Procedimiento para pasar reservas confirmadas/pendientes a 'Efectuada' pasada 1 hora de inicio
CREATE   PROCEDURE dbo.sp_AutoEfectuarReservasVencidas
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Actualizar las reservas que ya cumplieron 1 hora desde su inicio
    UPDATE r
    SET r.Estado = 'Efectuada'
    FROM dbo.Reserva r
    INNER JOIN dbo.Detalle_Reserva dr ON dr.Id_reserva = r.Id_reserva
    INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
    WHERE r.Estado IN ('Pendiente', 'Confirmada')
      AND DATEADD(HOUR, 1, 
            CASE 
                WHEN d.Hora_Inicio < '06:00' 
                THEN DATEADD(DAY, 1, CAST(CAST(dr.Fecha_Reserva AS VARCHAR(10)) + ' ' + CAST(d.Hora_Inicio AS VARCHAR(8)) AS DATETIME))
                ELSE CAST(CAST(dr.Fecha_Reserva AS VARCHAR(10)) + ' ' + CAST(d.Hora_Inicio AS VARCHAR(8)) AS DATETIME)
            END
          ) <= GETDATE();

    SELECT @@ROWCOUNT AS ReservasActualizadas;
END;
GO

-- ----------------------------------------------------------------------------
-- 8. dbo.sp_AutoFinalizarActividadesVencidas
-- ----------------------------------------------------------------------------
-- 7. sp_AutoFinalizarActividadesVencidas
CREATE   PROCEDURE dbo.sp_AutoFinalizarActividadesVencidas
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Actividad
    SET Estado = 'Finalizada'
    WHERE Estado = 'Activa'
      AND Fecha_Fin < CAST(GETDATE() AS DATE);

    SELECT @@ROWCOUNT AS ActividadesFinalizadas;
END;
GO

-- ----------------------------------------------------------------------------
-- 9. dbo.sp_Buscar_Usuarios
-- ----------------------------------------------------------------------------
CREATE   PROCEDURE dbo.sp_Buscar_Usuarios
    @Criterio VARCHAR(150) = NULL,
    @SoloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET @Criterio = NULLIF(LTRIM(RTRIM(@Criterio)), '');

    SELECT 
        u.Id_usuario,
        u.Dni,
        u.Nombre,
        u.Apellido,
        u.Email,
        u.Telefono,
        u.Pregunta_Seguridad,
        u.Respuesta_Seguridad,
        u.Fecha_Registro,
        u.Id_rol,
        r.Nombre_Rol,
        u.Activo
    FROM dbo.Usuario u
    INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
    WHERE (@SoloActivos = 0 OR u.Activo = 1)
      AND (
            @Criterio IS NULL 
            OR u.Dni LIKE '%' + @Criterio + '%'
            OR u.Nombre LIKE '%' + @Criterio + '%'
            OR u.Apellido LIKE '%' + @Criterio + '%'
            OR u.Email LIKE '%' + @Criterio + '%'
            OR r.Nombre_Rol LIKE '%' + @Criterio + '%'
            OR u.Telefono LIKE '%' + @Criterio + '%'
          )
    ORDER BY u.Apellido ASC, u.Nombre ASC;
END;
GO

-- ----------------------------------------------------------------------------
-- 10. dbo.sp_Contar_Reservas_Cliente
-- ----------------------------------------------------------------------------
-- 2. Procedimiento para contar reservas activas por tel├®fono en un rango de fechas
CREATE   PROCEDURE dbo.sp_Contar_Reservas_Cliente
    @Telefono VARCHAR(50),
    @Fecha DATE,
    @CantDia INT OUTPUT,
    @CantSemana INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Limpieza de telefono
    SET @Telefono = LTRIM(RTRIM(@Telefono));
    
    -- Contar reservas activas en el dia
    SELECT @CantDia = COUNT(*)
    FROM dbo.Reserva r
    INNER JOIN dbo.Detalle_Reserva dr ON dr.Id_reserva = r.Id_reserva
    WHERE r.Telefono_Cliente = @Telefono
      AND dr.Fecha_Reserva = @Fecha
      AND r.Estado IN ('Pendiente', 'Confirmada');

    -- Contar reservas activas en la semana (lunes a domingo de la fecha dada)
    DECLARE @InicioSemana DATE = DATEADD(DAY, 1 - DATEPART(WEEKDAY, @Fecha), @Fecha);
    DECLARE @FinSemana DATE = DATEADD(DAY, 7 - DATEPART(WEEKDAY, @Fecha), @Fecha);

    SELECT @CantSemana = COUNT(*)
    FROM dbo.Reserva r
    INNER JOIN dbo.Detalle_Reserva dr ON dr.Id_reserva = r.Id_reserva
    WHERE r.Telefono_Cliente = @Telefono
      AND dr.Fecha_Reserva BETWEEN @InicioSemana AND @FinSemana
      AND r.Estado IN ('Pendiente', 'Confirmada');
END;
GO

-- ----------------------------------------------------------------------------
-- 11. dbo.sp_Dashboard_CanchaMasReservada
-- ----------------------------------------------------------------------------
-- SP Admin: Cancha mÃ¡s reservada (del mes actual)
CREATE   PROCEDURE dbo.sp_Dashboard_CanchaMasReservada
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1
        c.Nombre   AS NombreCancha,
        td.Nombre  AS TipoDeporte,
        COUNT(*)   AS TotalReservas
    FROM dbo.Detalle_Reserva dr
    INNER JOIN dbo.Disponibilidad d  ON dr.Id_disponibilidad = d.Id_disponibilidad
    INNER JOIN dbo.Cancha c          ON d.Id_cancha = c.Id_cancha
    INNER JOIN dbo.Tipo_Deporte td   ON c.Id_tipo_deporte = td.Id_tipo_deporte
    INNER JOIN dbo.Reserva r         ON dr.Id_reserva = r.Id_reserva
    WHERE r.Estado IN ('Efectuada','Confirmada','Pendiente')
      AND YEAR(dr.Fecha_Reserva)  = YEAR(GETDATE())
      AND MONTH(dr.Fecha_Reserva) = MONTH(GETDATE())
    GROUP BY c.Nombre, td.Nombre
    ORDER BY TotalReservas DESC;
END
GO

-- ----------------------------------------------------------------------------
-- 12. dbo.sp_Dashboard_GananciasMes
-- ----------------------------------------------------------------------------
-- SP Admin: Ganancias del mes actual
CREATE   PROCEDURE dbo.sp_Dashboard_GananciasMes
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        ISNULL(SUM(dr.Precio), 0)    AS GananciasMes,
        COUNT(DISTINCT r.Id_reserva) AS TotalReservasMes
    FROM dbo.Reserva r
    INNER JOIN dbo.Detalle_Reserva dr ON dr.Id_reserva = r.Id_reserva
    WHERE r.Estado IN ('Efectuada','Confirmada')
      AND YEAR(dr.Fecha_Reserva)  = YEAR(GETDATE())
      AND MONTH(dr.Fecha_Reserva) = MONTH(GETDATE());
END
GO

-- ----------------------------------------------------------------------------
-- 13. dbo.sp_Dashboard_GananciasPorDeporte
-- ----------------------------------------------------------------------------
-- SP: Ganancias por deporte en el mes actual
CREATE   PROCEDURE dbo.sp_Dashboard_GananciasPorDeporte
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        td.Nombre AS Deporte,
        ISNULL(SUM(dr.Precio), 0) AS Total
    FROM dbo.Detalle_Reserva dr
    INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
    INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
    INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
    INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
    WHERE r.Estado IN ('Efectuada','Confirmada')
      AND YEAR(dr.Fecha_Reserva) = YEAR(GETDATE()) AND MONTH(dr.Fecha_Reserva) = MONTH(GETDATE())
    GROUP BY td.Nombre
    ORDER BY Total DESC;
END;
GO

-- ----------------------------------------------------------------------------
-- 14. dbo.sp_Dashboard_HoraMasReservada
-- ----------------------------------------------------------------------------
-- SP Admin: Hora mÃ¡s reservada (del mes actual)
CREATE   PROCEDURE dbo.sp_Dashboard_HoraMasReservada
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1
        CONVERT(VARCHAR(5), d.Hora_Inicio, 108) + ' - ' +
        CONVERT(VARCHAR(5), d.Hora_Fin,    108) AS FranjaHoraria,
        COUNT(*) AS TotalReservas
    FROM dbo.Detalle_Reserva dr
    INNER JOIN dbo.Disponibilidad d  ON dr.Id_disponibilidad = d.Id_disponibilidad
    INNER JOIN dbo.Reserva r         ON dr.Id_reserva = r.Id_reserva
    WHERE r.Estado IN ('Efectuada','Confirmada','Pendiente')
      AND YEAR(dr.Fecha_Reserva)  = YEAR(GETDATE())
      AND MONTH(dr.Fecha_Reserva) = MONTH(GETDATE())
    GROUP BY d.Hora_Inicio, d.Hora_Fin
    ORDER BY TotalReservas DESC;
END
GO

-- ----------------------------------------------------------------------------
-- 15. dbo.sp_Dashboard_ProximaActividad
-- ----------------------------------------------------------------------------
-- SP Profesor: PrÃ³xima actividad del profesor logueado
CREATE   PROCEDURE dbo.sp_Dashboard_ProximaActividad
    @IdProfesor INT
AS
BEGIN
    SET NOCOUNT ON;
    SET DATEFIRST 7;

    SELECT TOP 1
        a.Nombre,
        a.Descripcion,
        c.Nombre        AS NombreCancha,
        td.Nombre       AS TipoDeporte,
        a.Dia_Semana,
        a.Hora_Inicio,
        a.Hora_Fin,
        a.Fecha_Inicio,
        a.Fecha_Fin
    FROM dbo.Actividad a
    INNER JOIN dbo.Cancha c        ON a.Id_cancha = c.Id_cancha
    INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
    WHERE a.Id_profesor = @IdProfesor
      AND a.Estado = 'Activa'
      AND a.Fecha_Fin >= CAST(GETDATE() AS DATE)
    ORDER BY
        CASE a.Dia_Semana
            WHEN 'Domingo'   THEN (1  - DATEPART(WEEKDAY,GETDATE()) + 7) % 7
            WHEN 'Lunes'     THEN (2  - DATEPART(WEEKDAY,GETDATE()) + 7) % 7
            WHEN 'Martes'    THEN (3  - DATEPART(WEEKDAY,GETDATE()) + 7) % 7
            WHEN 'Miercoles' THEN (4  - DATEPART(WEEKDAY,GETDATE()) + 7) % 7
            WHEN 'Jueves'    THEN (5  - DATEPART(WEEKDAY,GETDATE()) + 7) % 7
            WHEN 'Viernes'   THEN (6  - DATEPART(WEEKDAY,GETDATE()) + 7) % 7
            WHEN 'Sabado'    THEN (7  - DATEPART(WEEKDAY,GETDATE()) + 7) % 7
            ELSE 7
        END ASC,
        a.Hora_Inicio ASC;
END
GO

-- ----------------------------------------------------------------------------
-- 16. dbo.sp_Dashboard_ReservasHoy
-- ----------------------------------------------------------------------------
-- SP Canchero: Reservas del dÃ­a de hoy
CREATE   PROCEDURE dbo.sp_Dashboard_ReservasHoy
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        r.Id_reserva,
        r.Nombre_Cliente AS NombreCliente,
        r.Telefono_Cliente,
        c.Nombre         AS NombreCancha,
        td.Nombre        AS TipoDeporte,
        d.Hora_Inicio,
        d.Hora_Fin,
        r.Estado
    FROM dbo.Reserva r
    INNER JOIN dbo.Detalle_Reserva dr ON dr.Id_reserva = r.Id_reserva
    INNER JOIN dbo.Disponibilidad d   ON dr.Id_disponibilidad = d.Id_disponibilidad
    INNER JOIN dbo.Cancha c           ON d.Id_cancha = c.Id_cancha
    INNER JOIN dbo.Tipo_Deporte td    ON c.Id_tipo_deporte = td.Id_tipo_deporte
    WHERE CAST(dr.Fecha_Reserva AS DATE) = CAST(GETDATE() AS DATE)
      AND r.Estado IN ('Confirmada','Pendiente','Efectuada')
    ORDER BY CASE WHEN d.Hora_Inicio < '10:00' THEN 1 ELSE 0 END, d.Hora_Inicio;
END
GO

-- ----------------------------------------------------------------------------
-- 17. dbo.sp_Dashboard_TopCanchasMes
-- ----------------------------------------------------------------------------
-- SP: Top 5 canchas mas reservadas en el mes actual
CREATE   PROCEDURE dbo.sp_Dashboard_TopCanchasMes
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 5
        c.Nombre AS Cancha,
        COUNT(*) AS Total
    FROM dbo.Detalle_Reserva dr
    INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
    INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
    INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
    WHERE r.Estado IN ('Efectuada','Confirmada','Pendiente')
      AND YEAR(dr.Fecha_Reserva) = YEAR(GETDATE()) AND MONTH(dr.Fecha_Reserva) = MONTH(GETDATE())
    GROUP BY c.Nombre
    ORDER BY Total DESC;
END;
GO

-- ----------------------------------------------------------------------------
-- 18. dbo.sp_Dashboard_TopHorasMes
-- ----------------------------------------------------------------------------
-- SP: Top 5 horas mas reservadas en el mes actual
CREATE   PROCEDURE dbo.sp_Dashboard_TopHorasMes
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 5
        CONVERT(VARCHAR(5), d.Hora_Inicio, 108) + '-' + CONVERT(VARCHAR(5), d.Hora_Fin, 108) AS Franja,
        COUNT(*) AS Total
    FROM dbo.Detalle_Reserva dr
    INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
    INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
    WHERE r.Estado IN ('Efectuada','Confirmada','Pendiente')
      AND YEAR(dr.Fecha_Reserva) = YEAR(GETDATE()) AND MONTH(dr.Fecha_Reserva) = MONTH(GETDATE())
    GROUP BY d.Hora_Inicio, d.Hora_Fin
    ORDER BY Total DESC;
END;
GO

-- ----------------------------------------------------------------------------
-- 19. dbo.sp_Historial_Reservas
-- ----------------------------------------------------------------------------
CREATE   PROCEDURE dbo.sp_Historial_Reservas
    @FiltroEstado VARCHAR(20) = NULL,
    @FechaDesde DATE = NULL,
    @FechaHasta DATE = NULL,
    @FiltroCancha INT = NULL,
    @FiltroCliente VARCHAR(150) = NULL,
    @FiltroDeporte INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        r.Id_reserva,
        r.Nombre_Cliente,
        r.Telefono_Cliente,
        c.Nombre AS NombreCancha,
        td.Nombre AS TipoDeporte,
        dr.Fecha_Reserva,
        dr.Id_disponibilidad,
        d.Hora_Inicio,
        d.Hora_Fin,
        r.Estado,
        r.Monto_Total,
        r.Fecha_Creacion,
        u.Nombre + ' ' + u.Apellido AS UsuarioRegistro
    FROM dbo.Reserva r
    INNER JOIN dbo.Detalle_Reserva dr ON r.Id_reserva = dr.Id_reserva
    INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
    INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
    INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
    LEFT JOIN dbo.Usuario u ON r.Id_usuario_creador = u.Id_usuario
    WHERE (@FiltroEstado IS NULL OR r.Estado = @FiltroEstado)
      AND (@FechaDesde IS NULL OR dr.Fecha_Reserva >= @FechaDesde)
      AND (@FechaHasta IS NULL OR dr.Fecha_Reserva <= @FechaHasta)
      AND (@FiltroCancha IS NULL OR c.Id_cancha = @FiltroCancha)
      AND (@FiltroDeporte IS NULL OR c.Id_tipo_deporte = @FiltroDeporte)
      AND (@FiltroCliente IS NULL OR r.Nombre_Cliente LIKE '%' + @FiltroCliente + '%')
    ORDER BY dr.Fecha_Reserva DESC, d.Hora_Inicio;
END;
GO

-- ----------------------------------------------------------------------------
-- 20. dbo.sp_Listar_Actividades
-- ----------------------------------------------------------------------------
CREATE   PROCEDURE dbo.sp_Listar_Actividades
    @FiltroEstado VARCHAR(20) = NULL,
    @FiltroProfesor INT = NULL,
    @FiltroCancha INT = NULL,
    @FiltroDeporte INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        a.Id_actividad,
        a.Nombre,
        a.Descripcion,
        a.Id_cancha,
        c.Nombre AS NombreCancha,
        td.Nombre AS NombreDeporte,
        a.Dia_Semana,
        a.Hora_Inicio,
        a.Hora_Fin,
        a.Fecha_Inicio,
        a.Fecha_Fin,
        a.Id_profesor,
        u.Nombre + ' ' + u.Apellido AS NombreProfesor,
        a.Estado
    FROM dbo.Actividad a
    INNER JOIN dbo.Cancha c ON a.Id_cancha = c.Id_cancha
    INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
    LEFT JOIN dbo.Usuario u ON a.Id_profesor = u.Id_usuario
    WHERE (@FiltroEstado IS NULL OR a.Estado = @FiltroEstado)
      AND (@FiltroProfesor IS NULL OR a.Id_profesor = @FiltroProfesor)
      AND (@FiltroCancha IS NULL OR a.Id_cancha = @FiltroCancha)
      AND (@FiltroDeporte IS NULL OR c.Id_tipo_deporte = @FiltroDeporte)
    ORDER BY CASE a.Dia_Semana
        WHEN 'Lunes' THEN 1 WHEN 'Martes' THEN 2 WHEN 'Miercoles' THEN 3
        WHEN 'Jueves' THEN 4 WHEN 'Viernes' THEN 5 WHEN 'Sabado' THEN 6
        WHEN 'Domingo' THEN 7 ELSE 8 END, a.Hora_Inicio;
END;
GO

-- ----------------------------------------------------------------------------
-- 21. dbo.sp_Listar_Canchas
-- ----------------------------------------------------------------------------
-- ============ sp_Listar_Canchas ============
CREATE   PROCEDURE dbo.sp_Listar_Canchas
    @FiltroNombre VARCHAR(100) = NULL,
    @FiltroEstado VARCHAR(20) = NULL,
    @FiltroTipoDeporte INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.Id_cancha, c.Nombre, c.Descripcion, c.Precio_Hora, c.Ubicacion, 
           c.Id_tipo_deporte, td.Nombre AS NombreDeporte, c.Estado, c.Fecha_Alta
    FROM dbo.Cancha c
    INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
    WHERE (@FiltroNombre IS NULL OR c.Nombre LIKE '%' + @FiltroNombre + '%')
      AND (@FiltroEstado IS NULL OR c.Estado = @FiltroEstado)
      AND (@FiltroTipoDeporte IS NULL OR c.Id_tipo_deporte = @FiltroTipoDeporte)
    ORDER BY c.Nombre;
END
GO

-- ----------------------------------------------------------------------------
-- 22. dbo.sp_Listar_Disponibilidad_PorCancha
-- ----------------------------------------------------------------------------
-- ============ sp_Listar_Disponibilidad_PorCancha ============
CREATE   PROCEDURE dbo.sp_Listar_Disponibilidad_PorCancha
    @Id_cancha INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id_disponibilidad, Id_cancha, Dia_Semana, Hora_Inicio, Hora_Fin, Disponible
    FROM dbo.Disponibilidad
    WHERE Id_cancha = @Id_cancha
    ORDER BY CASE Dia_Semana
        WHEN 'Lunes' THEN 1 WHEN 'Martes' THEN 2 WHEN 'Miercoles' THEN 3
        WHEN 'Jueves' THEN 4 WHEN 'Viernes' THEN 5 WHEN 'Sabado' THEN 6
        WHEN 'Domingo' THEN 7 ELSE 8 END, Hora_Inicio;
END
GO

-- ----------------------------------------------------------------------------
-- 23. dbo.sp_Listar_Historial_Backup
-- ----------------------------------------------------------------------------
CREATE   PROCEDURE dbo.sp_Listar_Historial_Backup
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        hb.Id_backup,
        hb.Fecha_Hora,
        hb.Nombre_Archivo,
        hb.Ruta_Archivo,
        hb.Tamano_MB,
        hb.Descripcion,
        u.Nombre + ' ' + u.Apellido AS UsuarioResponsable,
        u.Email AS EmailUsuario
    FROM dbo.Historial_Backup hb
    INNER JOIN dbo.Usuario u ON hb.Id_usuario = u.Id_usuario
    ORDER BY hb.Fecha_Hora DESC;
END;
GO

-- ----------------------------------------------------------------------------
-- 24. dbo.sp_Listar_Roles
-- ----------------------------------------------------------------------------
-- SP Listar Roles
CREATE   PROCEDURE dbo.sp_Listar_Roles
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id_rol, Nombre_Rol, ISNULL(Descripcion, '') AS Descripcion
    FROM dbo.Rol
    ORDER BY Nombre_Rol ASC;
END;
GO

-- ----------------------------------------------------------------------------
-- 25. dbo.sp_Listar_TiposDeporte
-- ----------------------------------------------------------------------------
-- ============ sp_Listar_TiposDeporte ============
CREATE   PROCEDURE dbo.sp_Listar_TiposDeporte
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id_tipo_deporte, Nombre, Descripcion 
    FROM dbo.Tipo_Deporte 
    ORDER BY Nombre;
END
GO

-- ----------------------------------------------------------------------------
-- 26. dbo.sp_Login_Usuario
-- ----------------------------------------------------------------------------
-- 3. sp_Login_Usuario con bloqueo por 5 intentos fallidos (15 minutos)
CREATE   PROCEDURE dbo.sp_Login_Usuario
    @Email VARCHAR(150),
    @Contrasena VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IdUsuario INT;
    DECLARE @ContrasenaDB VARCHAR(255);
    DECLARE @Intentos INT;
    DECLARE @BloqueadoHasta DATETIME;

    SELECT
        @IdUsuario = u.Id_usuario,
        @ContrasenaDB = u.Contrasena,
        @Intentos = u.Intentos_Fallidos,
        @BloqueadoHasta = u.Bloqueado_Hasta
    FROM dbo.Usuario u
    WHERE (u.Email = LTRIM(RTRIM(@Email)) OR u.Dni = LTRIM(RTRIM(@Email)))
      AND u.Activo = 1;

    IF @IdUsuario IS NULL
    BEGIN
        RETURN;
    END

    IF @BloqueadoHasta IS NOT NULL AND @BloqueadoHasta > GETDATE()
    BEGIN
        DECLARE @MinRestantes INT = DATEDIFF(MINUTE, GETDATE(), @BloqueadoHasta) + 1;
        RAISERROR('La cuenta se encuentra bloqueada temporalmente por mÃºltiples intentos fallidos. Intente nuevamente en %d minuto(s).', 16, 1, @MinRestantes);
        RETURN;
    END

    IF @ContrasenaDB = @Contrasena
    BEGIN
        UPDATE dbo.Usuario
        SET Intentos_Fallidos = 0,
            Bloqueado_Hasta = NULL
        WHERE Id_usuario = @IdUsuario;

        SELECT
            u.Id_usuario,
            u.Dni,
            u.Nombre,
            u.Apellido,
            u.Email,
            u.Telefono,
            u.Id_rol,
            r.Nombre_Rol,
            u.Activo
        FROM dbo.Usuario u
        INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
        WHERE u.Id_usuario = @IdUsuario;
    END
    ELSE
    BEGIN
        SET @Intentos = ISNULL(@Intentos, 0) + 1;

        IF @Intentos >= 5
        BEGIN
            UPDATE dbo.Usuario
            SET Intentos_Fallidos = 0,
                Bloqueado_Hasta = DATEADD(MINUTE, 15, GETDATE())
            WHERE Id_usuario = @IdUsuario;

            RAISERROR('Cuenta bloqueada por 15 minutos tras superar los 5 intentos fallidos de inicio de sesiÃ³n.', 16, 1);
            RETURN;
        END
        ELSE
        BEGIN
            UPDATE dbo.Usuario
            SET Intentos_Fallidos = @Intentos,
                Bloqueado_Hasta = NULL
            WHERE Id_usuario = @IdUsuario;
        END
    END
END;
GO

-- ----------------------------------------------------------------------------
-- 27. dbo.sp_Obtener_Cancha_PorId
-- ----------------------------------------------------------------------------
-- ============ sp_Obtener_Cancha_PorId ============
CREATE   PROCEDURE dbo.sp_Obtener_Cancha_PorId
    @Id_cancha INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.Id_cancha, c.Nombre, c.Descripcion, c.Precio_Hora, c.Ubicacion, 
           c.Id_tipo_deporte, td.Nombre AS NombreDeporte, c.Estado, c.Fecha_Alta
    FROM dbo.Cancha c
    INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
    WHERE c.Id_cancha = @Id_cancha;
END
GO

-- ----------------------------------------------------------------------------
-- 28. dbo.sp_Obtener_Reserva_PorId
-- ----------------------------------------------------------------------------
CREATE   PROCEDURE dbo.sp_Obtener_Reserva_PorId
    @Id_reserva INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        r.Id_reserva,
        r.Nombre_Cliente,
        r.Telefono_Cliente,
        c.Nombre AS NombreCancha,
        td.Nombre AS TipoDeporte,
        dr.Fecha_Reserva,
        dr.Id_disponibilidad,
        d.Hora_Inicio,
        d.Hora_Fin,
        r.Estado,
        r.Monto_Total,
        r.Fecha_Creacion,
        u.Nombre + ' ' + u.Apellido AS UsuarioRegistro
    FROM dbo.Reserva r
    INNER JOIN dbo.Detalle_Reserva dr ON r.Id_reserva = dr.Id_reserva
    INNER JOIN dbo.Disponibilidad d ON dr.Id_disponibilidad = d.Id_disponibilidad
    INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
    INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
    LEFT JOIN dbo.Usuario u ON r.Id_usuario_creador = u.Id_usuario
    WHERE r.Id_reserva = @Id_reserva;
END;
GO

-- ----------------------------------------------------------------------------
-- 29. dbo.sp_Obtener_Usuario_PorId
-- ----------------------------------------------------------------------------
CREATE   PROCEDURE dbo.sp_Obtener_Usuario_PorId
    @Id_usuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        u.Id_usuario,
        u.Dni,
        u.Nombre,
        u.Apellido,
        u.Email,
        u.Telefono,
        u.Pregunta_Seguridad,
        u.Respuesta_Seguridad,
        u.Fecha_Registro,
        u.Id_rol,
        r.Nombre_Rol,
        u.Activo
    FROM dbo.Usuario u
    INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
    WHERE u.Id_usuario = @Id_usuario;
END;
GO

-- ----------------------------------------------------------------------------
-- 30. dbo.sp_Recuperar_Clave
-- ----------------------------------------------------------------------------
-- =============================================
-- SPs NUEVOS: RecuperarClave, Canchas, TiposDeporte, Disponibilidad, Reservas, Actividades
-- =============================================

-- ============ sp_Recuperar_Clave ============
CREATE   PROCEDURE dbo.sp_Recuperar_Clave
    @Email VARCHAR(150),
    @PreguntaSeguridad VARCHAR(255) OUTPUT,
    @IdUsuario INT OUTPUT,
    @Nombre VARCHAR(100) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT @IdUsuario = Id_usuario,
           @PreguntaSeguridad = Pregunta_Seguridad,
           @Nombre = Nombre + ' ' + Apellido
    FROM dbo.Usuario
    WHERE Email = @Email AND Activo = 1;
END
GO

-- ----------------------------------------------------------------------------
-- 31. dbo.sp_Registrar_Historial_Backup
-- ----------------------------------------------------------------------------
CREATE   PROCEDURE dbo.sp_Registrar_Historial_Backup
    @Id_usuario INT,
    @Ruta_Archivo VARCHAR(500),
    @Nombre_Archivo VARCHAR(255),
    @Tamano_MB DECIMAL(10,2),
    @Descripcion VARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Historial_Backup (Id_usuario, Fecha_Hora, Ruta_Archivo, Nombre_Archivo, Tamano_MB, Descripcion)
    VALUES (@Id_usuario, GETDATE(), @Ruta_Archivo, @Nombre_Archivo, @Tamano_MB, LTRIM(RTRIM(@Descripcion)));

    SELECT SCOPE_IDENTITY() AS IdBackup;
END;
GO

-- ----------------------------------------------------------------------------
-- 32. dbo.sp_Reporte_Canchas_Mas_Reservadas
-- ----------------------------------------------------------------------------
-- SP Reporte 3: Ranking de canchas mÃ¡s reservadas
CREATE   PROCEDURE dbo.sp_Reporte_Canchas_Mas_Reservadas
    @FechaDesde DATE = NULL,
    @FechaHasta DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        c.Nombre AS Cancha,
        td.Nombre AS Deporte,
        COUNT(dr.Id_detalle_reserva) AS Total_Turnos_Reservados,
        ISNULL(SUM(dr.Precio), 0) AS Total_Recaudado
    FROM dbo.Cancha c
    INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
    LEFT JOIN dbo.Disponibilidad disp ON c.Id_cancha = disp.Id_cancha
    LEFT JOIN dbo.Detalle_Reserva dr ON disp.Id_disponibilidad = dr.Id_disponibilidad
    LEFT JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva AND r.Estado <> 'Cancelada'
    WHERE (@FechaDesde IS NULL OR dr.Fecha_Reserva >= @FechaDesde)
      AND (@FechaHasta IS NULL OR dr.Fecha_Reserva <= @FechaHasta)
    GROUP BY c.Nombre, td.Nombre
    ORDER BY Total_Turnos_Reservados DESC;
END;
GO

-- ----------------------------------------------------------------------------
-- 33. dbo.sp_Reporte_Estadistica_Reservas_Por_Estado
-- ----------------------------------------------------------------------------
-- SP Reporte 2: Resumen estadÃ­stico de reservas por Estado
CREATE   PROCEDURE dbo.sp_Reporte_Estadistica_Reservas_Por_Estado
    @FechaDesde DATE = NULL,
    @FechaHasta DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        r.Estado,
        COUNT(DISTINCT r.Id_reserva) AS Cantidad_Reservas,
        ISNULL(SUM(r.Monto_Total), 0) AS Monto_Total_Facturado
    FROM dbo.Reserva r
    INNER JOIN dbo.Detalle_Reserva dr ON r.Id_reserva = dr.Id_reserva
    WHERE (@FechaDesde IS NULL OR dr.Fecha_Reserva >= @FechaDesde)
      AND (@FechaHasta IS NULL OR dr.Fecha_Reserva <= @FechaHasta)
    GROUP BY r.Estado
    ORDER BY Cantidad_Reservas DESC;
END;
GO

-- ----------------------------------------------------------------------------
-- 34. dbo.sp_Reporte_Reservas_Filtradas
-- ----------------------------------------------------------------------------
-- ============================================================================
-- 3. PROCEDIMIENTOS ALMACENADOS PARA REPORTES Y LISTADOS DE RESERVAS
-- ============================================================================

-- SP Reporte 1: Listado general de reservas con filtros mÃºltiples
CREATE   PROCEDURE dbo.sp_Reporte_Reservas_Filtradas
    @FechaDesde DATE = NULL,
    @FechaHasta DATE = NULL,
    @Estado VARCHAR(20) = NULL,
    @Id_cancha INT = NULL,
    @Id_tipo_deporte INT = NULL,
    @CriterioCliente VARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Estado = NULLIF(LTRIM(RTRIM(@Estado)), '');
    SET @CriterioCliente = NULLIF(LTRIM(RTRIM(@CriterioCliente)), '');

    SELECT 
        r.Id_reserva,
        r.Fecha_Creacion,
        r.Nombre_Cliente,
        r.Telefono_Cliente,
        r.Estado,
        r.Monto_Total,
        u.Nombre + ' ' + u.Apellido AS Creador_Reserva,
        c.Nombre AS Cancha,
        td.Nombre AS Deporte,
        dr.Fecha_Reserva,
        disp.Hora_Inicio,
        disp.Hora_Fin
    FROM dbo.Reserva r
    INNER JOIN dbo.Usuario u ON r.Id_usuario_creador = u.Id_usuario
    INNER JOIN dbo.Detalle_Reserva dr ON r.Id_reserva = dr.Id_reserva
    INNER JOIN dbo.Disponibilidad disp ON dr.Id_disponibilidad = disp.Id_disponibilidad
    INNER JOIN dbo.Cancha c ON disp.Id_cancha = c.Id_cancha
    INNER JOIN dbo.Tipo_Deporte td ON c.Id_tipo_deporte = td.Id_tipo_deporte
    WHERE (@FechaDesde IS NULL OR dr.Fecha_Reserva >= @FechaDesde)
      AND (@FechaHasta IS NULL OR dr.Fecha_Reserva <= @FechaHasta)
      AND (@Estado IS NULL OR @Estado = 'TODOS' OR r.Estado = @Estado)
      AND (@Id_cancha IS NULL OR @Id_cancha = 0 OR c.Id_cancha = @Id_cancha)
      AND (@Id_tipo_deporte IS NULL OR @Id_tipo_deporte = 0 OR td.Id_tipo_deporte = @Id_tipo_deporte)
      AND (@CriterioCliente IS NULL OR r.Nombre_Cliente LIKE '%' + @CriterioCliente + '%' OR r.Telefono_Cliente LIKE '%' + @CriterioCliente + '%')
    ORDER BY dr.Fecha_Reserva DESC, disp.Hora_Inicio DESC;
END;
GO

-- ----------------------------------------------------------------------------
-- 35. dbo.sp_Reporte_Reservas_Por_Cliente
-- ----------------------------------------------------------------------------
-- SP Reporte 4: Reservas por Cliente
CREATE   PROCEDURE dbo.sp_Reporte_Reservas_Por_Cliente
    @Criterio VARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        r.Nombre_Cliente,
        r.Telefono_Cliente,
        COUNT(r.Id_reserva) AS Total_Reservas,
        SUM(CASE WHEN r.Estado = 'Efectuada' OR r.Estado = 'Confirmada' THEN 1 ELSE 0 END) AS Reservas_Efectivas,
        SUM(CASE WHEN r.Estado = 'Cancelada' THEN 1 ELSE 0 END) AS Reservas_Canceladas,
        ISNULL(SUM(r.Monto_Total), 0) AS Total_Gastado
    FROM dbo.Reserva r
    WHERE (@Criterio IS NULL OR r.Nombre_Cliente LIKE '%' + @Criterio + '%' OR r.Telefono_Cliente LIKE '%' + @Criterio + '%')
    GROUP BY r.Nombre_Cliente, r.Telefono_Cliente
    ORDER BY Total_Reservas DESC;
END;
GO

-- ----------------------------------------------------------------------------
-- 36. dbo.sp_Slots_Disponibles
-- ----------------------------------------------------------------------------
CREATE   PROCEDURE dbo.sp_Slots_Disponibles
    @Id_cancha INT,
    @Fecha DATE
AS
BEGIN
    SET NOCOUNT ON;
    SET DATEFIRST 7;
    DECLARE @DiaSemana VARCHAR(20);
    SET @DiaSemana = CASE DATEPART(WEEKDAY, @Fecha)
        WHEN 1 THEN 'Domingo' WHEN 2 THEN 'Lunes' WHEN 3 THEN 'Martes'
        WHEN 4 THEN 'Miercoles' WHEN 5 THEN 'Jueves' WHEN 6 THEN 'Viernes'
        WHEN 7 THEN 'Sabado' END;

    -- Si la fecha es pasada o mayor a 30 d├¡as, retornar vac├¡o
    IF @Fecha < CAST(GETDATE() AS DATE) OR @Fecha > DATEADD(DAY, 30, CAST(GETDATE() AS DATE))
    BEGIN
        SELECT TOP 0 d.Id_disponibilidad, d.Dia_Semana, d.Hora_Inicio, d.Hora_Fin, c.Precio_Hora
        FROM dbo.Disponibilidad d INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha;
        RETURN;
    END

    SELECT d.Id_disponibilidad, d.Dia_Semana, d.Hora_Inicio, d.Hora_Fin, c.Precio_Hora
    FROM dbo.Disponibilidad d
    INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
    WHERE d.Id_cancha = @Id_cancha
      AND d.Dia_Semana = @DiaSemana
      AND d.Disponible = 1
      -- Bloquear turnos fuera del horario permitido (02:00 a 09:59)
      AND NOT (d.Hora_Inicio >= '02:00' AND d.Hora_Inicio < '10:00')
      -- No permitir turnos en el pasado
      AND (
          CASE
              WHEN d.Hora_Inicio >= '10:00' THEN DATEADD(MINUTE, DATEDIFF(MINUTE, '00:00', d.Hora_Inicio), CAST(@Fecha AS DATETIME))
              ELSE DATEADD(DAY, 1, DATEADD(MINUTE, DATEDIFF(MINUTE, '00:00', d.Hora_Inicio), CAST(@Fecha AS DATETIME)))
          END > GETDATE()
      )
      -- No permitir turnos ya reservados
      AND NOT EXISTS (
          SELECT 1 FROM dbo.Detalle_Reserva dr
          INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
          WHERE dr.Id_disponibilidad = d.Id_disponibilidad
            AND dr.Fecha_Reserva = @Fecha
            AND r.Estado NOT IN ('Cancelada')
      )
      -- No permitir turnos con actividades de profesores
      AND NOT EXISTS (
          SELECT 1 FROM dbo.Actividad a
          WHERE a.Id_cancha = @Id_cancha
            AND a.Dia_Semana = @DiaSemana
            AND a.Estado = 'Activa'
            AND @Fecha BETWEEN a.Fecha_Inicio AND a.Fecha_Fin
            AND d.Hora_Inicio < a.Hora_Fin
            AND d.Hora_Fin > a.Hora_Inicio
      )
    ORDER BY CASE WHEN d.Hora_Inicio < '10:00' THEN 1 ELSE 0 END, d.Hora_Inicio;
END;
GO

-- ----------------------------------------------------------------------------
-- 37. dbo.sp_Validar_Clave_Admin
-- ----------------------------------------------------------------------------
CREATE   PROCEDURE dbo.sp_Validar_Clave_Admin
    @Id_usuario INT,
    @Contrasena VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 
        FROM dbo.Usuario u
        INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
        WHERE u.Id_usuario = @Id_usuario
          AND u.Contrasena = @Contrasena
          AND u.Activo = 1
          AND r.Nombre_Rol = 'ADMINISTRADOR'
    )
        SELECT 1 AS EsValido;
    ELSE
        SELECT 0 AS EsValido;
END;
GO

-- ----------------------------------------------------------------------------
-- 38. dbo.sp_Validar_Clave_Gerente
-- ----------------------------------------------------------------------------
CREATE   PROCEDURE dbo.sp_Validar_Clave_Gerente
    @Contrasena VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM dbo.Usuario u
        INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
        WHERE u.Contrasena = @Contrasena
          AND u.Activo = 1
          AND r.Nombre_Rol = 'GERENTE'
    )
        SELECT 1 AS EsValido;
    ELSE
        SELECT 0 AS EsValido;
END
GO

-- ----------------------------------------------------------------------------
-- 39. dbo.sp_Validar_Solapamiento_Actividad
-- ----------------------------------------------------------------------------
-- 6. sp_Validar_Solapamiento_Actividad: cancha (con 15 min de limpieza), reservas y profesor
CREATE   PROCEDURE dbo.sp_Validar_Solapamiento_Actividad
    @Id_cancha INT,
    @Dia_Semana VARCHAR(20),
    @Hora_Inicio TIME,
    @Hora_Fin TIME,
    @Fecha_Inicio DATE,
    @Fecha_Fin DATE,
    @Id_actividad INT = NULL,
    @HaySolapamiento BIT OUTPUT,
    @Id_profesor INT = NULL,
    @TipoConflicto VARCHAR(50) = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @HaySolapamiento = 0;
    SET @TipoConflicto = NULL;

    DECLARE @ReqStartMin INT = CASE WHEN @Hora_Inicio < '06:00' THEN DATEDIFF(MINUTE, '00:00', @Hora_Inicio) + 1440 ELSE DATEDIFF(MINUTE, '00:00', @Hora_Inicio) END;
    DECLARE @ReqEndMin INT = CASE WHEN @Hora_Fin <= '06:00' THEN DATEDIFF(MINUTE, '00:00', @Hora_Fin) + 1440 ELSE DATEDIFF(MINUTE, '00:00', @Hora_Fin) END;

    -- 1. Solapamiento con otra actividad en la misma cancha y dÃ­a (incluye margen mÃ­nimo de 15 minutos)
    IF EXISTS (
        SELECT 1 FROM dbo.Actividad
        WHERE Id_cancha = @Id_cancha
          AND Dia_Semana = @Dia_Semana
          AND Estado = 'Activa'
          AND (@Id_actividad IS NULL OR Id_actividad <> @Id_actividad)
          AND NOT (@Fecha_Fin < Fecha_Inicio OR @Fecha_Inicio > Fecha_Fin)
          AND (@ReqStartMin - 15) < (CASE WHEN Hora_Fin <= '06:00' THEN DATEDIFF(MINUTE, '00:00', Hora_Fin) + 1440 ELSE DATEDIFF(MINUTE, '00:00', Hora_Fin) END)
          AND (@ReqEndMin + 15) > (CASE WHEN Hora_Inicio < '06:00' THEN DATEDIFF(MINUTE, '00:00', Hora_Inicio) + 1440 ELSE DATEDIFF(MINUTE, '00:00', Hora_Inicio) END)
    )
    BEGIN
        SET @HaySolapamiento = 1;
        SET @TipoConflicto = 'CANCHA';
        RETURN;
    END

    -- 2. Solapamiento con reservas existentes confirmadas/pendientes/efectuadas
    IF EXISTS (
        SELECT 1 FROM dbo.Disponibilidad d
        INNER JOIN dbo.Detalle_Reserva dr ON d.Id_disponibilidad = dr.Id_disponibilidad
        INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
        WHERE d.Id_cancha = @Id_cancha
          AND d.Dia_Semana = @Dia_Semana
          AND r.Estado NOT IN ('Cancelada')
          AND dr.Fecha_Reserva BETWEEN @Fecha_Inicio AND @Fecha_Fin
          AND @ReqStartMin < (CASE WHEN d.Hora_Fin <= '06:00' THEN DATEDIFF(MINUTE, '00:00', d.Hora_Fin) + 1440 ELSE DATEDIFF(MINUTE, '00:00', d.Hora_Fin) END)
          AND @ReqEndMin > (CASE WHEN d.Hora_Inicio < '06:00' THEN DATEDIFF(MINUTE, '00:00', d.Hora_Inicio) + 1440 ELSE DATEDIFF(MINUTE, '00:00', d.Hora_Inicio) END)
    )
    BEGIN
        SET @HaySolapamiento = 1;
        SET @TipoConflicto = 'RESERVA';
        RETURN;
    END

    -- 3. Conflicto de horario del mismo profesor en cualquier cancha
    IF @Id_profesor IS NOT NULL AND EXISTS (
        SELECT 1 FROM dbo.Actividad
        WHERE Id_profesor = @Id_profesor
          AND Dia_Semana = @Dia_Semana
          AND Estado = 'Activa'
          AND (@Id_actividad IS NULL OR Id_actividad <> @Id_actividad)
          AND NOT (@Fecha_Fin < Fecha_Inicio OR @Fecha_Inicio > Fecha_Fin)
          AND @ReqStartMin < (CASE WHEN Hora_Fin <= '06:00' THEN DATEDIFF(MINUTE, '00:00', Hora_Fin) + 1440 ELSE DATEDIFF(MINUTE, '00:00', Hora_Fin) END)
          AND @ReqEndMin > (CASE WHEN Hora_Inicio < '06:00' THEN DATEDIFF(MINUTE, '00:00', Hora_Inicio) + 1440 ELSE DATEDIFF(MINUTE, '00:00', Hora_Inicio) END)
    )
    BEGIN
        SET @HaySolapamiento = 1;
        SET @TipoConflicto = 'PROFESOR';
        RETURN;
    END
END;
GO

-- ----------------------------------------------------------------------------
-- 40. dbo.sp_Verificar_Dni_Existe
-- ----------------------------------------------------------------------------
CREATE   PROCEDURE dbo.sp_Verificar_Dni_Existe
    @Dni VARCHAR(20),
    @Id_usuario INT = 0
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM dbo.Usuario
        WHERE Dni = LTRIM(RTRIM(@Dni))
          AND (@Id_usuario = 0 OR Id_usuario <> @Id_usuario)
    )
        SELECT 1 AS Existe;
    ELSE
        SELECT 0 AS Existe;
END;
GO

-- ----------------------------------------------------------------------------
-- 41. dbo.sp_Verificar_Email_Existe
-- ----------------------------------------------------------------------------
-- SP Verificar Email Existente
CREATE   PROCEDURE dbo.sp_Verificar_Email_Existe
    @Email VARCHAR(150),
    @Id_usuario INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Email = LTRIM(RTRIM(@Email)) AND (@Id_usuario = 0 OR Id_usuario <> @Id_usuario))
        SELECT 1 AS Existe;
    ELSE
        SELECT 0 AS Existe;
END;
GO

-- ----------------------------------------------------------------------------
-- 42. dbo.sp_Verificar_Respuesta_Seguridad
-- ----------------------------------------------------------------------------
-- ============ sp_Verificar_Respuesta_Seguridad ============
CREATE   PROCEDURE dbo.sp_Verificar_Respuesta_Seguridad
    @IdUsuario INT,
    @RespuestaHash VARCHAR(255),
    @PasswordHash VARCHAR(255),
    @Exito BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @RespuestaDB VARCHAR(255);
    SELECT @RespuestaDB = Respuesta_Seguridad FROM dbo.Usuario WHERE Id_usuario = @IdUsuario AND Activo = 1;
    IF @RespuestaDB = @RespuestaHash
    BEGIN
        UPDATE dbo.Usuario SET Contrasena = @PasswordHash WHERE Id_usuario = @IdUsuario;
        SET @Exito = 1;
    END
    ELSE
    BEGIN
        SET @Exito = 0;
    END
END
GO

