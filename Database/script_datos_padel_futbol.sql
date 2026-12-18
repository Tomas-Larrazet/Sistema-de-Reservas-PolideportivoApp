-- ============================================================================
-- SCRIPT DE DATOS: PADEL Y FUTBOL 5 - MES COMPLETO DE NOVIEMBRE
-- Horario del polideportivo: 10:00 AM a 02:00 AM (16 slots por día)
-- Canchas: 3 Fútbol 5 + 3 Pádel
-- ============================================================================
USE PolideportivoDB;
GO

SET NOCOUNT ON;
SET DATEFIRST 7; -- Domingo = 1

-- ============================================================================
-- 1. LIMPIEZA
-- ============================================================================
DELETE FROM dbo.Detalle_Reserva;
DELETE FROM dbo.Reserva;
DELETE FROM dbo.Actividad;
DELETE FROM dbo.Disponibilidad;
DELETE FROM dbo.Cancha;
DELETE FROM dbo.Tipo_Deporte;

-- Mantener solo admin
DELETE FROM dbo.Usuario WHERE Email <> 'admin@polideportivo.com';

DBCC CHECKIDENT ('dbo.Tipo_Deporte',   RESEED, 0);
DBCC CHECKIDENT ('dbo.Cancha',         RESEED, 0);
DBCC CHECKIDENT ('dbo.Disponibilidad', RESEED, 0);
DBCC CHECKIDENT ('dbo.Actividad',      RESEED, 0);
DBCC CHECKIDENT ('dbo.Reserva',        RESEED, 0);
DBCC CHECKIDENT ('dbo.Detalle_Reserva',RESEED, 0);
GO

-- ============================================================================
-- 2. TIPOS DE DEPORTE (Fútbol 5 y Pádel)
-- ============================================================================
INSERT INTO dbo.Tipo_Deporte (Nombre, Descripcion) VALUES
    ('Futbol 5', 'Cancha de futbol reducida para 5 jugadores por equipo'),
    ('Padel',    'Cancha cerrada de padel con paredes de cristal o cemento');
GO

-- ============================================================================
-- 3. CANCHAS (3 Fútbol 5 + 3 Pádel)
-- ============================================================================
INSERT INTO dbo.Cancha (Nombre, Descripcion, Precio_Hora, Ubicacion, Id_tipo_deporte, Estado) VALUES
    ('Cancha F5-A',   'Cancha de futbol 5 principal, pasto sintetico de ultima generacion', 3500.00, 'Sector Norte - Nave A', 1, 'Activa'),
    ('Cancha F5-B',   'Cancha de futbol 5 con iluminacion LED, apta para noche',            3500.00, 'Sector Norte - Nave B', 1, 'Activa'),
    ('Cancha F5-C',   'Cancha de futbol 5 cubierta, disponible con lluvia',                 4000.00, 'Sector Norte - Nave C', 1, 'Activa'),
    ('Padel Norte',   'Cancha de padel cristal panoramico, exterior techada',               4500.00, 'Sector Sur - Cancha 1', 2, 'Activa'),
    ('Padel Sur',     'Cancha de padel interior climatizada',                               4500.00, 'Sector Sur - Cancha 2', 2, 'Activa'),
    ('Padel Central', 'Cancha de padel central, tribuna para espectadores',                 5000.00, 'Sector Central',        2, 'Activa');
GO

-- ============================================================================
-- 4. USUARIOS (Canchero + 3 Profesores)
-- ============================================================================
DECLARE @IdRolCanchero INT = (SELECT Id_rol FROM dbo.Rol WHERE Nombre_Rol = 'CANCHERO');
DECLARE @IdRolProfesor INT = (SELECT Id_rol FROM dbo.Rol WHERE Nombre_Rol = 'PROFESOR');

INSERT INTO dbo.Usuario (Nombre, Apellido, Email, Contrasena, Telefono, Pregunta_Seguridad, Respuesta_Seguridad, Id_rol, Activo) VALUES
    ('Roberto', 'Fernandez', 'canchero@polideportivo.com',      'canchero123',
        '1155550001', '¿Nombre de tu primera mascota?', 'rex',      @IdRolCanchero, 1),
    ('Carlos',  'Gomez',     'carlos.gomez@polideportivo.com',  'profe123',
        '1155550002', '¿Ciudad donde naciste?',          'rosario',  @IdRolProfesor, 1),
    ('Laura',   'Torres',    'laura.torres@polideportivo.com',  'profe123',
        '1155550003', '¿Nombre de tu primera mascota?', 'mia',      @IdRolProfesor, 1),
    ('Maria',   'Rios',      'maria.rios@polideportivo.com',    'profe123',
        '1155550004', '¿Ciudad donde naciste?',          'cordoba',  @IdRolProfesor, 1);
GO

-- ============================================================================
-- 5. DISPONIBILIDAD (10:00 AM a 02:00 AM todos los días)
-- Slots de 1 hora:
-- 10-11, 11-12, 12-13, 13-14, 14-15, 15-16, 16-17, 17-18,
-- 18-19, 19-20, 20-21, 21-22, 22-23, 23-00, 00-01, 01-02
-- (16 turnos x 7 días x 6 canchas = 672 slots)
-- ============================================================================
DECLARE @IdCancha INT;
DECLARE @Dia VARCHAR(20);
DECLARE @HoraIni TIME;
DECLARE @HoraFin TIME;

DECLARE curCanchas CURSOR FOR SELECT Id_cancha FROM dbo.Cancha;
OPEN curCanchas;
FETCH NEXT FROM curCanchas INTO @IdCancha;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE curDias CURSOR FOR
        SELECT d FROM (VALUES
            ('Lunes'), ('Martes'), ('Miercoles'), ('Jueves'),
            ('Viernes'), ('Sabado'), ('Domingo')
        ) AS T(d);
    OPEN curDias;
    FETCH NEXT FROM curDias INTO @Dia;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Turnos diurnos y vespertinos (10:00 a 23:00)
        DECLARE curHoras CURSOR FOR
            SELECT hi, hf FROM (VALUES
                (CAST('10:00' AS TIME), CAST('11:00' AS TIME)),
                (CAST('11:00' AS TIME), CAST('12:00' AS TIME)),
                (CAST('12:00' AS TIME), CAST('13:00' AS TIME)),
                (CAST('13:00' AS TIME), CAST('14:00' AS TIME)),
                (CAST('14:00' AS TIME), CAST('15:00' AS TIME)),
                (CAST('15:00' AS TIME), CAST('16:00' AS TIME)),
                (CAST('16:00' AS TIME), CAST('17:00' AS TIME)),
                (CAST('17:00' AS TIME), CAST('18:00' AS TIME)),
                (CAST('18:00' AS TIME), CAST('19:00' AS TIME)),
                (CAST('19:00' AS TIME), CAST('20:00' AS TIME)),
                (CAST('20:00' AS TIME), CAST('21:00' AS TIME)),
                (CAST('21:00' AS TIME), CAST('22:00' AS TIME)),
                (CAST('22:00' AS TIME), CAST('23:00' AS TIME)),
                (CAST('23:00' AS TIME), CAST('00:00' AS TIME)),
                (CAST('00:00' AS TIME), CAST('01:00' AS TIME)),
                (CAST('01:00' AS TIME), CAST('02:00' AS TIME))
            ) AS H(hi, hf);

        OPEN curHoras;
        FETCH NEXT FROM curHoras INTO @HoraIni, @HoraFin;
        WHILE @@FETCH_STATUS = 0
        BEGIN
            INSERT INTO dbo.Disponibilidad (Id_cancha, Dia_Semana, Hora_Inicio, Hora_Fin, Disponible)
            VALUES (@IdCancha, @Dia, @HoraIni, @HoraFin, 1);
            FETCH NEXT FROM curHoras INTO @HoraIni, @HoraFin;
        END
        CLOSE curHoras;
        DEALLOCATE curHoras;

        FETCH NEXT FROM curDias INTO @Dia;
    END
    CLOSE curDias;
    DEALLOCATE curDias;

    FETCH NEXT FROM curCanchas INTO @IdCancha;
END
CLOSE curCanchas;
DEALLOCATE curCanchas;
GO

-- ============================================================================
-- 6. ACTIVIDADES DE PROFESORES (Horarios entre 10:00 y 02:00)
-- ============================================================================
DECLARE @IdCarlos INT = (SELECT Id_usuario FROM dbo.Usuario WHERE Email = 'carlos.gomez@polideportivo.com');
DECLARE @IdLaura  INT = (SELECT Id_usuario FROM dbo.Usuario WHERE Email = 'laura.torres@polideportivo.com');
DECLARE @IdMaria  INT = (SELECT Id_usuario FROM dbo.Usuario WHERE Email = 'maria.rios@polideportivo.com');

DECLARE @IdF5A INT = (SELECT Id_cancha FROM dbo.Cancha WHERE Nombre = 'Cancha F5-A');
DECLARE @IdF5B INT = (SELECT Id_cancha FROM dbo.Cancha WHERE Nombre = 'Cancha F5-B');
DECLARE @IdF5C INT = (SELECT Id_cancha FROM dbo.Cancha WHERE Nombre = 'Cancha F5-C');
DECLARE @IdPN  INT = (SELECT Id_cancha FROM dbo.Cancha WHERE Nombre = 'Padel Norte');
DECLARE @IdPS  INT = (SELECT Id_cancha FROM dbo.Cancha WHERE Nombre = 'Padel Sur');
DECLARE @IdPC  INT = (SELECT Id_cancha FROM dbo.Cancha WHERE Nombre = 'Padel Central');

DECLARE @NovInicio DATE = '2026-11-01';
DECLARE @NovFin    DATE = '2026-12-31';

-- Carlos (Fútbol 5)
INSERT INTO dbo.Actividad (Nombre, Descripcion, Id_cancha, Id_profesor, Dia_Semana, Hora_Inicio, Hora_Fin, Fecha_Inicio, Fecha_Fin, Estado) VALUES
    ('Entrenamiento Futbol Infantil',  'Entrenamiento para jovenes de 8 a 12 anos',   @IdF5A, @IdCarlos, 'Lunes',     '10:00', '11:00', @NovInicio, @NovFin, 'Activa'),
    ('Entrenamiento Futbol Infantil',  'Entrenamiento para jovenes de 8 a 12 anos',   @IdF5A, @IdCarlos, 'Miercoles', '10:00', '11:00', @NovInicio, @NovFin, 'Activa'),
    ('Futbol Avanzado - Adultos',      'Clase tecnica para jugadores adultos',         @IdF5B, @IdCarlos, 'Martes',    '18:00', '19:00', @NovInicio, @NovFin, 'Activa'),
    ('Futbol Avanzado - Adultos',      'Clase tecnica para jugadores adultos',         @IdF5B, @IdCarlos, 'Jueves',    '18:00', '19:00', @NovInicio, @NovFin, 'Activa'),
    ('Futbol Libre Sabado',            'Espacio abierto de futbol recreativo',         @IdF5C, @IdCarlos, 'Sabado',    '11:00', '12:00', @NovInicio, @NovFin, 'Activa');

-- Laura (Pádel)
INSERT INTO dbo.Actividad (Nombre, Descripcion, Id_cancha, Id_profesor, Dia_Semana, Hora_Inicio, Hora_Fin, Fecha_Inicio, Fecha_Fin, Estado) VALUES
    ('Padel Iniciacion',               'Clase para principiantes de padel',            @IdPN,  @IdLaura, 'Lunes',     '11:00', '12:00', @NovInicio, @NovFin, 'Activa'),
    ('Padel Iniciacion',               'Clase para principiantes de padel',            @IdPN,  @IdLaura, 'Miercoles', '11:00', '12:00', @NovInicio, @NovFin, 'Activa'),
    ('Padel Intermedio',               'Tecnica y tactica para nivel intermedio',      @IdPS,  @IdLaura, 'Martes',    '17:00', '18:00', @NovInicio, @NovFin, 'Activa'),
    ('Padel Intermedio',               'Tecnica y tactica para nivel intermedio',      @IdPS,  @IdLaura, 'Viernes',   '17:00', '18:00', @NovInicio, @NovFin, 'Activa');

-- Maria (Pádel)
INSERT INTO dbo.Actividad (Nombre, Descripcion, Id_cancha, Id_profesor, Dia_Semana, Hora_Inicio, Hora_Fin, Fecha_Inicio, Fecha_Fin, Estado) VALUES
    ('Padel Avanzado',                 'Clase de alto rendimiento en padel',           @IdPC,  @IdMaria, 'Jueves',    '19:00', '20:00', @NovInicio, @NovFin, 'Activa'),
    ('Padel Avanzado',                 'Clase de alto rendimiento en padel',           @IdPC,  @IdMaria, 'Sabado',    '16:00', '17:00', @NovInicio, @NovFin, 'Activa'),
    ('Clinica de Padel - Fin de Semana','Clinica intensiva dominical',                 @IdPC,  @IdMaria, 'Domingo',   '11:00', '12:00', @NovInicio, @NovFin, 'Activa');
GO

-- ============================================================================
-- 7. GENERACIÓN DE RESERVAS PARA TODO EL MES DE NOVIEMBRE 2026 (1 al 30)
-- Ambos deportes (Fútbol 5 y Pádel), 10am a 2am, días pasados y futuros.
-- ============================================================================
DECLARE @IdAdmin INT = (SELECT Id_usuario FROM dbo.Usuario WHERE Email = 'admin@polideportivo.com');
DECLARE @IdCanchero INT = (SELECT Id_usuario FROM dbo.Usuario WHERE Email = 'canchero@polideportivo.com');

-- Tabla de clientes de prueba
DECLARE @Clientes TABLE (
    Id INT IDENTITY(1,1),
    Nombre VARCHAR(200),
    Telefono VARCHAR(50)
);

INSERT INTO @Clientes (Nombre, Telefono) VALUES
    ('Gonzalo Acuna',      '1145217890'),
    ('Matias Fernandez',   '1132659874'),
    ('Agustin Rossi',      '1165412389'),
    ('Federico Lopez',     '1123984512'),
    ('Joaquin Romero',     '1178451236'),
    ('Santiago Benitez',   '1196325874'),
    ('Nicolas Alvarez',    '1141258963'),
    ('Facundo Morales',    '1152369874'),
    ('Ignacio Gutierrez',  '1185214796'),
    ('Tomas Medina',       '1174125896'),
    ('Esteban Castro',     '1136985214'),
    ('Lucas Herrera',      '1125896314'),
    ('Rodrigo Dominguez',  '1163258741'),
    ('Julian Diaz',        '1189632541'),
    ('Emiliano Martinez',  '1178965412'),
    ('Valentin Silva',     '1147852369'),
    ('Franco Perez',       '1156987412'),
    ('Bautista Gomez',     '1132145698'),
    ('Carolina Sanchez',   '1125413698'),
    ('Luciana Fernandez',  '1198745213'),
    ('Florencia Rios',     '1185236941'),
    ('Camila Torres',      '1174563218'),
    ('Martina Vazquez',    '1163214587'),
    ('Sofia Ortiz',        '1152147896'),
    ('Valentina Cruz',     '1141236589'),
    ('Mariana Benitez',    '1132569874'),
    ('Lucia Gomez',        '1121458796'),
    ('Pablo Gimenez',      '1198765432'),
    ('Diego Martinez',     '1178963214'),
    ('Gustavo Ramos',      '1165478932');

DECLARE @TotalClientes INT = (SELECT COUNT(*) FROM @Clientes);

-- Bucle día por día del 1 al 30 de Noviembre de 2026
DECLARE @DiaMes INT = 1;
DECLARE @FechaActual DATE;
DECLARE @DiaSemana VARCHAR(20);
DECLARE @Hoy DATE = CAST(GETDATE() AS DATE);
DECLARE @ClienteIdx INT = 1;

WHILE @DiaMes <= 30
BEGIN
    SET @FechaActual = DATEFROMPARTS(2026, 11, @DiaMes);
    SET @DiaSemana = CASE DATEPART(WEEKDAY, @FechaActual)
        WHEN 1 THEN 'Domingo' WHEN 2 THEN 'Lunes' WHEN 3 THEN 'Martes'
        WHEN 4 THEN 'Miercoles' WHEN 5 THEN 'Jueves' WHEN 6 THEN 'Viernes'
        WHEN 7 THEN 'Sabado' END;

    -- Seleccionar turnos para este día:
    -- Cada día generamos turnos para las 6 canchas en diversos horarios:
    -- En días de semana: turnos pico (19, 20, 21, 22, 23) + tarde (14, 16)
    -- En viernes y sábados: además trasnoche (23, 00, 01)
    -- En domingos: mañana (10, 11, 12) + tarde (17, 18, 19, 20)

    DECLARE curSlots CURSOR LOCAL FAST_FORWARD FOR
        SELECT d.Id_disponibilidad, c.Precio_Hora, d.Hora_Inicio
        FROM dbo.Disponibilidad d
        INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
        WHERE d.Dia_Semana = @DiaSemana
          -- Seleccionar franjas horarias realistas según día
          AND (
               -- Horarios pico nocturnos (todos los días para varias canchas)
               (d.Hora_Inicio IN ('19:00', '20:00', '21:00') AND c.Id_cancha IN (1, 2, 4, 5, 6))
               -- Tarde (días pares)
               OR (d.Hora_Inicio IN ('14:00', '16:00', '18:00') AND (@DiaMes % 2 = 0) AND c.Id_cancha IN (1, 3, 4))
               -- Noche avanzada (22:00, 23:00)
               OR (d.Hora_Inicio IN ('22:00', '23:00') AND c.Id_cancha IN (1, 2, 4, 5))
               -- Trasnoche (23:00, 00:00, 01:00 en fin de semana y hoy para demo)
               OR (d.Hora_Inicio IN ('00:00', '01:00') AND (@DiaSemana IN ('Viernes', 'Sabado') OR @DiaMes = 9) AND c.Id_cancha IN (1, 4))
               -- Fin de semana mañana
               OR (d.Hora_Inicio IN ('10:00', '12:00', '15:00') AND @DiaSemana IN ('Sabado', 'Domingo') AND c.Id_cancha IN (2, 3, 5, 6))
          )
          -- Evitar solapamiento con actividades de profesores
          AND NOT EXISTS (
              SELECT 1 FROM dbo.Actividad a
              WHERE a.Id_cancha = d.Id_cancha
                AND a.Dia_Semana = @DiaSemana
                AND a.Estado = 'Activa'
                AND @FechaActual BETWEEN a.Fecha_Inicio AND a.Fecha_Fin
                AND d.Hora_Inicio < a.Hora_Fin
                AND d.Hora_Fin > a.Hora_Inicio
          )
          -- Evitar reservas duplicadas
          AND NOT EXISTS (
              SELECT 1 FROM dbo.Detalle_Reserva dr
              WHERE dr.Id_disponibilidad = d.Id_disponibilidad
                AND dr.Fecha_Reserva = @FechaActual
          );

    DECLARE @SlotId INT;
    DECLARE @Precio DECIMAL(10,2);
    DECLARE @HoraSlot TIME;

    OPEN curSlots;
    FETCH NEXT FROM curSlots INTO @SlotId, @Precio, @HoraSlot;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Determinar cliente
        DECLARE @NomCli VARCHAR(200);
        DECLARE @TelCli VARCHAR(50);
        SELECT @NomCli = Nombre, @TelCli = Telefono FROM @Clientes WHERE Id = @ClienteIdx;
        SET @ClienteIdx = (@ClienteIdx % @TotalClientes) + 1;

        -- Determinar Estado de la reserva según la fecha:
        -- Pasado (< Hoy): Mayoría Efectuada, pocas Canceladas
        -- Hoy (= Hoy): Confirmadas y Pendientes
        -- Futuro (> Hoy): Mayoría Confirmada, algunas Pendientes
        DECLARE @Estado VARCHAR(20);
        IF @FechaActual < @Hoy
        BEGIN
            -- 88% Efectuada, 12% Cancelada
            IF (@DiaMes + @SlotId) % 8 = 0
                SET @Estado = 'Cancelada';
            ELSE
                SET @Estado = 'Efectuada';
        END
        ELSE IF @FechaActual = @Hoy
        BEGIN
            IF @HoraSlot < CAST(GETDATE() AS TIME)
                SET @Estado = 'Efectuada';
            ELSE IF (@SlotId % 2 = 0)
                SET @Estado = 'Confirmada';
            ELSE
                SET @Estado = 'Pendiente';
        END
        ELSE
        BEGIN
            -- Futuras: 75% Confirmadas, 25% Pendientes
            IF (@DiaMes + @SlotId) % 4 = 0
                SET @Estado = 'Pendiente';
            ELSE
                SET @Estado = 'Confirmada';
        END

        -- Creador alternado entre Admin y Canchero
        DECLARE @IdCreador INT = CASE WHEN @SlotId % 2 = 0 THEN @IdCanchero ELSE @IdAdmin END;

        INSERT INTO dbo.Reserva (Nombre_Cliente, Telefono_Cliente, Id_usuario_creador, Estado, Monto_Total)
        VALUES (@NomCli, @TelCli, @IdCreador, @Estado, @Precio);

        DECLARE @NuevaReservaId INT = SCOPE_IDENTITY();

        INSERT INTO dbo.Detalle_Reserva (Id_reserva, Id_disponibilidad, Fecha_Reserva, Precio)
        VALUES (@NuevaReservaId, @SlotId, @FechaActual, @Precio);

        FETCH NEXT FROM curSlots INTO @SlotId, @Precio, @HoraSlot;
    END

    CLOSE curSlots;
    DEALLOCATE curSlots;

    SET @DiaMes = @DiaMes + 1;
END
GO

PRINT '✓ Base de datos poblada exitosamente para todo el mes de Noviembre de 2026.';
GO

-- ============================================================================
-- 8. STORED PROCEDURES DE DASHBOARD Y SLOTS ACTUALIZADOS
-- ============================================================================

-- sp_Slots_Disponibles con orden natural de 10:00 a 02:00
CREATE OR ALTER PROCEDURE dbo.sp_Slots_Disponibles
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

    SELECT d.Id_disponibilidad, d.Dia_Semana, d.Hora_Inicio, d.Hora_Fin, c.Precio_Hora
    FROM dbo.Disponibilidad d
    INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
    WHERE d.Id_cancha = @Id_cancha
      AND d.Dia_Semana = @DiaSemana
      AND d.Disponible = 1
      AND (
          CASE
              WHEN d.Hora_Inicio >= '10:00' THEN DATEADD(MINUTE, DATEDIFF(MINUTE, '00:00', d.Hora_Inicio), CAST(@Fecha AS DATETIME))
              ELSE DATEADD(DAY, 1, DATEADD(MINUTE, DATEDIFF(MINUTE, '00:00', d.Hora_Inicio), CAST(@Fecha AS DATETIME)))
          END > GETDATE()
      )
      AND NOT EXISTS (
          SELECT 1 FROM dbo.Detalle_Reserva dr
          INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
          WHERE dr.Id_disponibilidad = d.Id_disponibilidad
            AND dr.Fecha_Reserva = @Fecha
            AND r.Estado NOT IN ('Cancelada')
      )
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
END
GO

-- SP Admin: Ganancias del mes actual
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_GananciasMes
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

-- SP Admin: Hora más reservada (del mes actual)
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_HoraMasReservada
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

-- SP Admin: Cancha más reservada (del mes actual)
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_CanchaMasReservada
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

-- SP Canchero: Reservas del día de hoy
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_ReservasHoy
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

-- SP Profesor: Próxima actividad del profesor logueado
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_ProximaActividad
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
