-- ============================================================================
-- SCRIPT DE CREACION DE BASE DE DATOS Y OBJETOS
-- SISTEMA DE GESTION DE POLIDEPORTIVO
-- Materia: Taller de Programacion II
-- ============================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'PolideportivoDB')
BEGIN
    CREATE DATABASE PolideportivoDB;
END
GO

USE PolideportivoDB;
GO

-- ============================================================================
-- 1. CREACION DE TABLAS
-- ============================================================================

-- Tabla: Rol
IF OBJECT_ID('dbo.Rol', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Rol (
        Id_rol INT IDENTITY(1,1) NOT NULL,
        Nombre_Rol VARCHAR(100) NOT NULL,
        Descripcion VARCHAR(255) NULL,
        CONSTRAINT PK_Rol PRIMARY KEY CLUSTERED (Id_rol)
    );
END
GO

-- Tabla: Usuario
IF OBJECT_ID('dbo.Usuario', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuario (
        Id_usuario INT IDENTITY(1,1) NOT NULL,
        Dni VARCHAR(20) NOT NULL,
        Nombre VARCHAR(100) NOT NULL,
        Apellido VARCHAR(100) NOT NULL,
        Email VARCHAR(150) NOT NULL,
        Contrasena VARCHAR(255) NOT NULL,
        Telefono VARCHAR(50) NULL,
        Pregunta_Seguridad VARCHAR(255) NOT NULL,
        Respuesta_Seguridad VARCHAR(255) NOT NULL,
        Fecha_Registro DATETIME NOT NULL DEFAULT GETDATE(),
        Id_rol INT NOT NULL,
        Activo BIT NOT NULL DEFAULT 1,
        Intentos_Fallidos INT NOT NULL DEFAULT 0,
        Bloqueado_Hasta DATETIME NULL,
        CONSTRAINT PK_Usuario PRIMARY KEY CLUSTERED (Id_usuario),
        CONSTRAINT FK_Usuario_Rol FOREIGN KEY (Id_rol) REFERENCES dbo.Rol(Id_rol),
        CONSTRAINT UQ_Usuario_Email UNIQUE (Email),
        CONSTRAINT UQ_Usuario_Dni UNIQUE (Dni)
    );
END
GO

-- Tabla: Tipo_Deporte
IF OBJECT_ID('dbo.Tipo_Deporte', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tipo_Deporte (
        Id_tipo_deporte INT IDENTITY(1,1) NOT NULL,
        Nombre VARCHAR(100) NOT NULL,
        Descripcion VARCHAR(255) NULL,
        CONSTRAINT PK_Tipo_Deporte PRIMARY KEY CLUSTERED (Id_tipo_deporte)
    );
END
GO

-- Tabla: Cancha
IF OBJECT_ID('dbo.Cancha', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Cancha (
        Id_cancha INT IDENTITY(1,1) NOT NULL,
        Nombre VARCHAR(100) NOT NULL,
        Descripcion VARCHAR(255) NULL,
        Precio_Hora DECIMAL(10,2) NOT NULL,
        Ubicacion VARCHAR(200) NULL,
        Id_tipo_deporte INT NOT NULL,
        Estado VARCHAR(20) NOT NULL DEFAULT 'Activa',
        Fecha_Alta DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT PK_Cancha PRIMARY KEY CLUSTERED (Id_cancha),
        CONSTRAINT FK_Cancha_TipoDeporte FOREIGN KEY (Id_tipo_deporte) REFERENCES dbo.Tipo_Deporte(Id_tipo_deporte)
    );
END
GO

-- Tabla: Disponibilidad (Horarios habituales de cancha)
IF OBJECT_ID('dbo.Disponibilidad', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Disponibilidad (
        Id_disponibilidad INT IDENTITY(1,1) NOT NULL,
        Id_cancha INT NOT NULL,
        Dia_Semana VARCHAR(20) NOT NULL, -- Lunes, Martes, etc.
        Hora_Inicio TIME NOT NULL,
        Hora_Fin TIME NOT NULL,
        Disponible BIT NOT NULL DEFAULT 1,
        CONSTRAINT PK_Disponibilidad PRIMARY KEY CLUSTERED (Id_disponibilidad),
        CONSTRAINT FK_Disponibilidad_Cancha FOREIGN KEY (Id_cancha) REFERENCES dbo.Cancha(Id_cancha)
    );
END
GO

-- Tabla: Reserva (Cabecera)
IF OBJECT_ID('dbo.Reserva', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Reserva (
        Id_reserva INT IDENTITY(1,1) NOT NULL,
        Nombre_Cliente VARCHAR(200) NOT NULL,
        Telefono_Cliente VARCHAR(50) NOT NULL,
        Id_usuario_creador INT NOT NULL,
        Estado VARCHAR(20) NOT NULL DEFAULT 'Pendiente', -- Pendiente, Confirmada, Cancelada, Efectuada
        Monto_Total DECIMAL(10,2) NOT NULL DEFAULT 0.00,
        Fecha_Creacion DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT PK_Reserva PRIMARY KEY CLUSTERED (Id_reserva),
        CONSTRAINT FK_Reserva_UsuarioCreador FOREIGN KEY (Id_usuario_creador) REFERENCES dbo.Usuario(Id_usuario)
    );
END
GO

-- Tabla: Detalle_Reserva
IF OBJECT_ID('dbo.Detalle_Reserva', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Detalle_Reserva (
        Id_detalle_reserva INT IDENTITY(1,1) NOT NULL,
        Id_reserva INT NOT NULL,
        Id_disponibilidad INT NOT NULL,
        Fecha_Reserva DATE NOT NULL,
        Precio DECIMAL(10,2) NOT NULL DEFAULT 0.00,
        CONSTRAINT PK_Detalle_Reserva PRIMARY KEY CLUSTERED (Id_detalle_reserva),
        CONSTRAINT FK_Detalle_Reserva FOREIGN KEY (Id_reserva) REFERENCES dbo.Reserva(Id_reserva),
        CONSTRAINT FK_Detalle_Disponibilidad FOREIGN KEY (Id_disponibilidad) REFERENCES dbo.Disponibilidad(Id_disponibilidad),
        CONSTRAINT UQ_Detalle_Disponibilidad_Fecha UNIQUE (Id_disponibilidad, Fecha_Reserva)
    );
END
GO

-- Tabla: Actividad (Coordinada por profesor)
IF OBJECT_ID('dbo.Actividad', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Actividad (
        Id_actividad INT IDENTITY(1,1) NOT NULL,
        Id_profesor INT NOT NULL,
        Id_cancha INT NOT NULL,
        Nombre VARCHAR(100) NOT NULL,
        Descripcion VARCHAR(255) NULL,
        Dia_Semana VARCHAR(20) NOT NULL,
        Hora_Inicio TIME NOT NULL,
        Hora_Fin TIME NOT NULL,
        Fecha_Inicio DATE NOT NULL,
        Fecha_Fin DATE NOT NULL,
        Estado VARCHAR(20) NOT NULL DEFAULT 'Activa',
        CONSTRAINT PK_Actividad PRIMARY KEY CLUSTERED (Id_actividad),
        CONSTRAINT FK_Actividad_Profesor FOREIGN KEY (Id_profesor) REFERENCES dbo.Usuario(Id_usuario) ON DELETE CASCADE,
        CONSTRAINT FK_Actividad_Cancha FOREIGN KEY (Id_cancha) REFERENCES dbo.Cancha(Id_cancha)
    );
END
GO


-- ============================================================================
-- 2. PROCEDIMIENTOS ALMACENADOS (ROLES Y USUARIOS)
-- ============================================================================

-- SP ABM Rol
CREATE OR ALTER PROCEDURE dbo.sp_ABM_Rol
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
        RAISERROR('Operación no válida. Use A, B o M.', 16, 1);
    END
END;
GO

-- SP Listar Roles
CREATE OR ALTER PROCEDURE dbo.sp_Listar_Roles
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id_rol, Nombre_Rol, ISNULL(Descripcion, '') AS Descripcion
    FROM dbo.Rol
    ORDER BY Nombre_Rol ASC;
END;
GO

-- SP ABM Usuario (Alta, Baja logica, Modificacion)
CREATE OR ALTER PROCEDURE dbo.sp_ABM_Usuario
    @Operacion CHAR(1),
    @Id_usuario INT = NULL,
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

    ------------------------------------------------------------------
    -- ALTA ('A')
    ------------------------------------------------------------------
    IF @Operacion = 'A'
    BEGIN
        -- Validaciones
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
            RAISERROR('El correo electrónico es obligatorio.', 16, 1);
            RETURN;
        END
        IF @Contrasena IS NULL OR LTRIM(RTRIM(@Contrasena)) = ''
        BEGIN
            RAISERROR('La contraseña es obligatoria.', 16, 1);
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
            RAISERROR('Debe seleccionar un rol válido.', 16, 1);
            RETURN;
        END

        -- Verificar email unico
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Email = LTRIM(RTRIM(@Email)))
        BEGIN
            RAISERROR('El correo electrónico ya se encuentra registrado por otro usuario.', 16, 1);
            RETURN;
        END

        INSERT INTO dbo.Usuario (
            Nombre, Apellido, Email, Contrasena, Telefono,
            Pregunta_Seguridad, Respuesta_Seguridad, Id_rol, Activo
        )
        VALUES (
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

    ------------------------------------------------------------------
    -- BAJA ('B') - Baja Logica
    ------------------------------------------------------------------
    ELSE IF @Operacion = 'B'
    BEGIN
        IF @Id_usuario IS NULL
        BEGIN
            RAISERROR('Debe especificar el Id_usuario para dar de baja.', 16, 1);
            RETURN;
        END

        UPDATE dbo.Usuario
        SET Activo = 0
        WHERE Id_usuario = @Id_usuario;

        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('El usuario especificado no existe.', 16, 1);
        END
    END

    ------------------------------------------------------------------
    -- MODIFICACION ('M')
    ------------------------------------------------------------------
    ELSE IF @Operacion = 'M'
    BEGIN
        IF @Id_usuario IS NULL
        BEGIN
            RAISERROR('Debe especificar el Id_usuario a modificar.', 16, 1);
            RETURN;
        END

        -- Validar email único excluyendo al usuario actual
        IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Email = LTRIM(RTRIM(@Email)) AND Id_usuario <> @Id_usuario)
        BEGIN
            RAISERROR('El correo electrónico ya pertenece a otro usuario.', 16, 1);
            RETURN;
        END

        UPDATE dbo.Usuario
        SET Nombre = LTRIM(RTRIM(@Nombre)),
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

        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('El usuario especificado no existe.', 16, 1);
        END
    END
    ELSE
    BEGIN
        RAISERROR('Operación no válida. Use A (Alta), B (Baja) o M (Modificación).', 16, 1);
    END
END;
GO

-- SP Buscar Usuarios (por criterio: nombre, apellido, email, rol)
CREATE OR ALTER PROCEDURE dbo.sp_Buscar_Usuarios
    @Criterio VARCHAR(150) = NULL,
    @SoloActivos BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET @Criterio = NULLIF(LTRIM(RTRIM(@Criterio)), '');

    SELECT 
        u.Id_usuario,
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
            OR u.Nombre LIKE '%' + @Criterio + '%'
            OR u.Apellido LIKE '%' + @Criterio + '%'
            OR u.Email LIKE '%' + @Criterio + '%'
            OR r.Nombre_Rol LIKE '%' + @Criterio + '%'
            OR u.Telefono LIKE '%' + @Criterio + '%'
          )
    ORDER BY u.Apellido ASC, u.Nombre ASC;
END;
GO

-- SP Obtener Usuario por ID
CREATE OR ALTER PROCEDURE dbo.sp_Obtener_Usuario_PorId
    @Id_usuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        u.Id_usuario,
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

-- SP Login de Usuario
CREATE OR ALTER PROCEDURE dbo.sp_Login_Usuario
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

    IF @IdUsuario IS NULL RETURN;

    IF @BloqueadoHasta IS NOT NULL AND @BloqueadoHasta > GETDATE()
    BEGIN
        DECLARE @MinRestantes INT = DATEDIFF(MINUTE, GETDATE(), @BloqueadoHasta) + 1;
        RAISERROR('La cuenta se encuentra bloqueada temporalmente por múltiples intentos fallidos. Intente nuevamente en %d minuto(s).', 16, 1, @MinRestantes);
        RETURN;
    END

    IF @ContrasenaDB = @Contrasena
    BEGIN
        UPDATE dbo.Usuario SET Intentos_Fallidos = 0, Bloqueado_Hasta = NULL WHERE Id_usuario = @IdUsuario;
        SELECT u.Id_usuario, u.Dni, u.Nombre, u.Apellido, u.Email, u.Telefono, u.Id_rol, r.Nombre_Rol, u.Activo
        FROM dbo.Usuario u INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
        WHERE u.Id_usuario = @IdUsuario;
    END
    ELSE
    BEGIN
        SET @Intentos = ISNULL(@Intentos, 0) + 1;
        IF @Intentos >= 5
        BEGIN
            UPDATE dbo.Usuario SET Intentos_Fallidos = 0, Bloqueado_Hasta = DATEADD(MINUTE, 15, GETDATE()) WHERE Id_usuario = @IdUsuario;
            RAISERROR('Cuenta bloqueada por 15 minutos tras superar los 5 intentos fallidos de inicio de sesión.', 16, 1);
            RETURN;
        END
        ELSE
        BEGIN
            UPDATE dbo.Usuario SET Intentos_Fallidos = @Intentos, Bloqueado_Hasta = NULL WHERE Id_usuario = @IdUsuario;
        END
    END
END;
GO

-- SP Verificar Email Existente
CREATE OR ALTER PROCEDURE dbo.sp_Verificar_Email_Existe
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

-- ============================================================================
-- 3. PROCEDIMIENTOS ALMACENADOS PARA REPORTES Y LISTADOS DE RESERVAS
-- ============================================================================

-- SP Reporte 1: Listado general de reservas con filtros múltiples
CREATE OR ALTER PROCEDURE dbo.sp_Reporte_Reservas_Filtradas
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

-- SP Reporte 2: Resumen estadístico de reservas por Estado
CREATE OR ALTER PROCEDURE dbo.sp_Reporte_Estadistica_Reservas_Por_Estado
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

-- SP Reporte 3: Ranking de canchas más reservadas
CREATE OR ALTER PROCEDURE dbo.sp_Reporte_Canchas_Mas_Reservadas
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

-- SP Reporte 4: Reservas por Cliente
CREATE OR ALTER PROCEDURE dbo.sp_Reporte_Reservas_Por_Cliente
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


-- ============================================================================
-- 4. CARGA DE DATOS INICIALES
-- ============================================================================

-- Roles
IF NOT EXISTS (SELECT 1 FROM dbo.Rol WHERE Nombre_Rol = 'ADMINISTRADOR')
    INSERT INTO dbo.Rol (Nombre_Rol, Descripcion) VALUES ('ADMINISTRADOR', 'Acceso total al sistema');

IF NOT EXISTS (SELECT 1 FROM dbo.Rol WHERE Nombre_Rol = 'CANCHERO')
    INSERT INTO dbo.Rol (Nombre_Rol, Descripcion) VALUES ('CANCHERO', 'Gestion de reservas y canchas');

IF NOT EXISTS (SELECT 1 FROM dbo.Rol WHERE Nombre_Rol = 'PROFESOR')
    INSERT INTO dbo.Rol (Nombre_Rol, Descripcion) VALUES ('PROFESOR', 'Coordinacion de actividades');
GO

-- Tipos de Deporte
IF NOT EXISTS (SELECT 1 FROM dbo.Tipo_Deporte WHERE Nombre = 'Fútbol')
    INSERT INTO dbo.Tipo_Deporte (Nombre, Descripcion) VALUES ('Fútbol', 'Canchas de Fútbol 5, 7 y 11');

IF NOT EXISTS (SELECT 1 FROM dbo.Tipo_Deporte WHERE Nombre = 'Básquet')
    INSERT INTO dbo.Tipo_Deporte (Nombre, Descripcion) VALUES ('Básquet', 'Cancha con piso de parquet');

IF NOT EXISTS (SELECT 1 FROM dbo.Tipo_Deporte WHERE Nombre = 'Tenis')
    INSERT INTO dbo.Tipo_Deporte (Nombre, Descripcion) VALUES ('Tenis', 'Canchas de polvo de ladrillo');

IF NOT EXISTS (SELECT 1 FROM dbo.Tipo_Deporte WHERE Nombre = 'Pádel')
    INSERT INTO dbo.Tipo_Deporte (Nombre, Descripcion) VALUES ('Pádel', 'Canchas de cristal y césped sintético');

IF NOT EXISTS (SELECT 1 FROM dbo.Tipo_Deporte WHERE Nombre = 'Vóley')
    INSERT INTO dbo.Tipo_Deporte (Nombre, Descripcion) VALUES ('Vóley', 'Cancha techada');
GO

-- Usuario Administrador por defecto
DECLARE @IdAdminRol INT = (SELECT Id_rol FROM dbo.Rol WHERE Nombre_Rol = 'ADMINISTRADOR');

IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE Email = 'admin@polideportivo.com')
BEGIN
    INSERT INTO dbo.Usuario (
        Dni, Nombre, Apellido, Email, Contrasena, Telefono,
        Pregunta_Seguridad, Respuesta_Seguridad, Id_rol, Activo
    )
    VALUES (
        '10000001',
        'Admin',
        'Sistema',
        'admin@polideportivo.com',
        LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2)),
        '3794123456',
        '¿Cuál es el nombre de tu primera mascota?',
        'tomi',
        @IdAdminRol,
        1
    );
END
GO

-- Canchas de prueba
DECLARE @IdFutbol INT = (SELECT Id_tipo_deporte FROM dbo.Tipo_Deporte WHERE Nombre = 'Fútbol');
DECLARE @IdPadel INT = (SELECT Id_tipo_deporte FROM dbo.Tipo_Deporte WHERE Nombre = 'Pádel');
DECLARE @IdTenis INT = (SELECT Id_tipo_deporte FROM dbo.Tipo_Deporte WHERE Nombre = 'Tenis');

IF NOT EXISTS (SELECT 1 FROM dbo.Cancha WHERE Nombre = 'Cancha Fútbol 5 - A')
    INSERT INTO dbo.Cancha (Nombre, Descripcion, Precio_Hora, Ubicacion, Id_tipo_deporte, Estado)
    VALUES ('Cancha Fútbol 5 - A', 'Césped sintético con iluminación LED', 25000.00, 'Sector Norte', @IdFutbol, 'Activa');

IF NOT EXISTS (SELECT 1 FROM dbo.Cancha WHERE Nombre = 'Cancha Pádel Cristal 1')
    INSERT INTO dbo.Cancha (Nombre, Descripcion, Precio_Hora, Ubicacion, Id_tipo_deporte, Estado)
    VALUES ('Cancha Pádel Cristal 1', 'Vidrio panorámico con césped azul', 18000.00, 'Sector Este', @IdPadel, 'Activa');

IF NOT EXISTS (SELECT 1 FROM dbo.Cancha WHERE Nombre = 'Cancha Tenis 1')
    INSERT INTO dbo.Cancha (Nombre, Descripcion, Precio_Hora, Ubicacion, Id_tipo_deporte, Estado)
    VALUES ('Cancha Tenis 1', 'Polvo de ladrillo', 20000.00, 'Sector Sur', @IdTenis, 'Activa');
GO

-- Disponibilidad horaria de prueba para las canchas
DECLARE @IdCanchaF5 INT = (SELECT TOP 1 Id_cancha FROM dbo.Cancha WHERE Nombre = 'Cancha Fútbol 5 - A');
DECLARE @IdCanchaPadel INT = (SELECT TOP 1 Id_cancha FROM dbo.Cancha WHERE Nombre = 'Cancha Pádel Cristal 1');

IF @IdCanchaF5 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Disponibilidad WHERE Id_cancha = @IdCanchaF5)
BEGIN
    INSERT INTO dbo.Disponibilidad (Id_cancha, Dia_Semana, Hora_Inicio, Hora_Fin, Disponible) VALUES
    (@IdCanchaF5, 'Lunes', '18:00', '19:00', 1),
    (@IdCanchaF5, 'Lunes', '19:00', '20:00', 1),
    (@IdCanchaF5, 'Lunes', '20:00', '21:00', 1),
    (@IdCanchaF5, 'Lunes', '21:00', '22:00', 1),
    (@IdCanchaF5, 'Martes', '18:00', '19:00', 1),
    (@IdCanchaF5, 'Martes', '19:00', '20:00', 1),
    (@IdCanchaF5, 'Martes', '20:00', '21:00', 1),
    (@IdCanchaF5, 'Martes', '21:00', '22:00', 1);
END

IF @IdCanchaPadel IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Disponibilidad WHERE Id_cancha = @IdCanchaPadel)
BEGIN
    INSERT INTO dbo.Disponibilidad (Id_cancha, Dia_Semana, Hora_Inicio, Hora_Fin, Disponible) VALUES
    (@IdCanchaPadel, 'Lunes', '18:00', '19:30', 1),
    (@IdCanchaPadel, 'Lunes', '19:30', '21:00', 1),
    (@IdCanchaPadel, 'Lunes', '21:00', '22:30', 1);
END
GO

-- Reservas de prueba para los reportes
DECLARE @IdAdmin INT = (SELECT TOP 1 Id_usuario FROM dbo.Usuario WHERE Email = 'admin@polideportivo.com');
DECLARE @IdDisp1 INT = (SELECT TOP 1 Id_disponibilidad FROM dbo.Disponibilidad WHERE Dia_Semana = 'Lunes' AND Hora_Inicio = '18:00');
DECLARE @IdDisp2 INT = (SELECT TOP 1 Id_disponibilidad FROM dbo.Disponibilidad WHERE Dia_Semana = 'Lunes' AND Hora_Inicio = '19:00');

IF @IdAdmin IS NOT NULL AND @IdDisp1 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Reserva WHERE Nombre_Cliente = 'Juan Pérez')
BEGIN
    -- Reserva 1 (Confirmada)
    INSERT INTO dbo.Reserva (Nombre_Cliente, Telefono_Cliente, Id_usuario_creador, Estado, Monto_Total, Fecha_Creacion)
    VALUES ('Juan Pérez', '3794998877', @IdAdmin, 'Confirmada', 25000.00, DATEADD(DAY, -2, GETDATE()));
    
    DECLARE @IdRes1 INT = SCOPE_IDENTITY();
    INSERT INTO dbo.Detalle_Reserva (Id_reserva, Id_disponibilidad, Fecha_Reserva, Precio)
    VALUES (@IdRes1, @IdDisp1, CAST(GETDATE() AS DATE), 25000.00);

    -- Reserva 2 (Cancelada)
    INSERT INTO dbo.Reserva (Nombre_Cliente, Telefono_Cliente, Id_usuario_creador, Estado, Monto_Total, Fecha_Creacion)
    VALUES ('Carlos Rodríguez', '3794112233', @IdAdmin, 'Cancelada', 25000.00, DATEADD(DAY, -5, GETDATE()));

    DECLARE @IdRes2 INT = SCOPE_IDENTITY();
    IF @IdDisp2 IS NOT NULL
    BEGIN
        INSERT INTO dbo.Detalle_Reserva (Id_reserva, Id_disponibilidad, Fecha_Reserva, Precio)
        VALUES (@IdRes2, @IdDisp2, CAST(DATEADD(DAY, 1, GETDATE()) AS DATE), 25000.00);
    END
END
GO

-- =============================================
-- PROCEDIMIENTOS ALMACENADOS ADICIONALES
-- =============================================
USE PolideportivoDB;
GO

-- =============================================
-- SPs NUEVOS: RecuperarClave, Canchas, TiposDeporte, Disponibilidad, Reservas, Actividades
-- =============================================

-- ============ sp_Recuperar_Clave ============
CREATE OR ALTER PROCEDURE dbo.sp_Recuperar_Clave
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

-- ============ sp_Verificar_Respuesta_Seguridad ============
CREATE OR ALTER PROCEDURE dbo.sp_Verificar_Respuesta_Seguridad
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

-- ============ sp_Listar_TiposDeporte ============
CREATE OR ALTER PROCEDURE dbo.sp_Listar_TiposDeporte
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id_tipo_deporte, Nombre, Descripcion 
    FROM dbo.Tipo_Deporte 
    ORDER BY Nombre;
END
GO

-- ============ sp_ABM_Cancha ============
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
                WHERE Id_cancha = @Id_cancha AND Estado = 'Activa' AND Fecha_Fin >= CAST(GETDATE() AS DATE)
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
                WHERE d.Id_cancha = @Id_cancha AND r.Estado IN ('Pendiente', 'Confirmada') AND dr.Fecha_Reserva >= CAST(GETDATE() AS DATE)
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
END
GO

-- ============ sp_Listar_Canchas ============
CREATE OR ALTER PROCEDURE dbo.sp_Listar_Canchas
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

-- ============ sp_Obtener_Cancha_PorId ============
CREATE OR ALTER PROCEDURE dbo.sp_Obtener_Cancha_PorId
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

-- ============ sp_ABM_Disponibilidad ============
CREATE OR ALTER PROCEDURE dbo.sp_ABM_Disponibilidad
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

-- ============ sp_Listar_Disponibilidad_PorCancha ============
CREATE OR ALTER PROCEDURE dbo.sp_Listar_Disponibilidad_PorCancha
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

-- ============ sp_Slots_Disponibles ============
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
    ORDER BY d.Hora_Inicio;
END
GO

-- ============ sp_ABM_Reserva ============
CREATE OR ALTER PROCEDURE dbo.sp_ABM_Reserva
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
        IF NOT EXISTS (
            SELECT 1 FROM dbo.Usuario u INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
            WHERE u.Id_usuario = @Id_usuario_creador AND u.Activo = 1 AND UPPER(r.Nombre_Rol) = 'CANCHERO'
        )
        BEGIN
            RAISERROR('Solo los usuarios con rol Canchero están autorizados para registrar nuevas reservas.', 16, 1);
            RETURN;
        END

        DECLARE @IdCancha INT, @DiaSemana VARCHAR(20), @HoraInicio TIME(0), @HoraFin TIME(0), @DispActiva BIT, @EstadoCancha VARCHAR(20);
        SELECT @IdCancha = d.Id_cancha, @DiaSemana = d.Dia_Semana, @HoraInicio = d.Hora_Inicio, @HoraFin = d.Hora_Fin, @DispActiva = d.Disponible, @EstadoCancha = c.Estado
        FROM dbo.Disponibilidad d INNER JOIN dbo.Cancha c ON d.Id_cancha = c.Id_cancha
        WHERE d.Id_disponibilidad = @Id_disponibilidad;

        IF @HoraInicio IS NULL BEGIN RAISERROR('El horario/turno seleccionado no existe.', 16, 1); RETURN; END
        IF @EstadoCancha <> 'Activa' BEGIN RAISERROR('No es posible reservar en una cancha inactiva.', 16, 1); RETURN; END
        IF @DispActiva = 0 BEGIN RAISERROR('El horario seleccionado no se encuentra habilitado.', 16, 1); RETURN; END

        DECLARE @ReqStartMin INT = CASE WHEN @HoraInicio < '06:00' THEN DATEDIFF(MINUTE, '00:00', @HoraInicio) + 1440 ELSE DATEDIFF(MINUTE, '00:00', @HoraInicio) END;
        DECLARE @ReqEndMin INT = CASE WHEN @HoraFin <= '06:00' THEN DATEDIFF(MINUTE, '00:00', @HoraFin) + 1440 ELSE DATEDIFF(MINUTE, '00:00', @HoraFin) END;

        SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
        BEGIN TRY
            BEGIN TRANSACTION;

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
                RAISERROR('La cancha ya posee una reserva activa para el mismo día y horario.', 16, 1);
                RETURN;
            END

            DELETE dr FROM dbo.Detalle_Reserva dr
            INNER JOIN dbo.Reserva r ON dr.Id_reserva = r.Id_reserva
            WHERE dr.Id_disponibilidad = @Id_disponibilidad AND dr.Fecha_Reserva = @Fecha_Reserva AND r.Estado = 'Cancelada';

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
            IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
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
END
GO

-- ============ sp_Historial_Reservas ============
CREATE OR ALTER PROCEDURE dbo.sp_Historial_Reservas
    @FiltroEstado VARCHAR(20) = NULL,
    @FechaDesde DATE = NULL,
    @FechaHasta DATE = NULL,
    @FiltroCancha INT = NULL,
    @FiltroCliente VARCHAR(150) = NULL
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
      AND (@FiltroCliente IS NULL OR r.Nombre_Cliente LIKE '%' + @FiltroCliente + '%')
    ORDER BY dr.Fecha_Reserva DESC, d.Hora_Inicio;
END
GO

-- ============ sp_ABM_Actividad ============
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
    @Id_usuario_ejecutor INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Operacion = 'A'
    BEGIN
        IF NOT EXISTS (
            SELECT 1 FROM dbo.Usuario u INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
            WHERE u.Id_usuario = @Id_usuario_ejecutor AND u.Activo = 1 AND UPPER(r.Nombre_Rol) = 'PROFESOR'
        )
        BEGIN
            RAISERROR('Solo los usuarios con rol Profesor están autorizados para crear nuevas actividades.', 16, 1);
            RETURN;
        END

        IF NOT EXISTS (
            SELECT 1 FROM dbo.Usuario u INNER JOIN dbo.Rol r ON u.Id_rol = r.Id_rol
            WHERE u.Id_usuario = @Id_profesor AND u.Activo = 1 AND UPPER(r.Nombre_Rol) = 'PROFESOR'
        )
        BEGIN
            RAISERROR('La actividad debe estar asignada a un usuario activo con rol Profesor.', 16, 1);
            RETURN;
        END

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

-- ============ sp_Listar_Actividades ============
CREATE OR ALTER PROCEDURE dbo.sp_Listar_Actividades
    @FiltroEstado VARCHAR(20) = NULL,
    @FiltroProfesor INT = NULL,
    @FiltroCancha INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        a.Id_actividad,
        a.Nombre,
        a.Descripcion,
        a.Id_cancha,
        c.Nombre AS NombreCancha,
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
    LEFT JOIN dbo.Usuario u ON a.Id_profesor = u.Id_usuario
    WHERE (@FiltroEstado IS NULL OR a.Estado = @FiltroEstado)
      AND (@FiltroProfesor IS NULL OR a.Id_profesor = @FiltroProfesor)
      AND (@FiltroCancha IS NULL OR a.Id_cancha = @FiltroCancha)
    ORDER BY CASE a.Dia_Semana
        WHEN 'Lunes' THEN 1 WHEN 'Martes' THEN 2 WHEN 'Miercoles' THEN 3
        WHEN 'Jueves' THEN 4 WHEN 'Viernes' THEN 5 WHEN 'Sabado' THEN 6
        WHEN 'Domingo' THEN 7 ELSE 8 END, a.Hora_Inicio;
END
GO

-- ============ sp_Validar_Solapamiento_Actividad ============
CREATE OR ALTER PROCEDURE dbo.sp_Validar_Solapamiento_Actividad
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

    -- 1. Solapamiento con otra actividad en la misma cancha y dia (incluye margen de 15 min)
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
END
GO

-- ============ sp_AutoFinalizarActividadesVencidas ============
CREATE OR ALTER PROCEDURE dbo.sp_AutoFinalizarActividadesVencidas
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Actividad
    SET Estado = 'Finalizada'
    WHERE Estado = 'Activa'
      AND Fecha_Fin < CAST(GETDATE() AS DATE);
    SELECT @@ROWCOUNT AS ActividadesFinalizadas;
END
GO

