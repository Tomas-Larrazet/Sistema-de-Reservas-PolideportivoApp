# PolideportivoApp - Sistema de Gestión de Polideportivo

Aplicación de escritorio para la administración integral de un complejo polideportivo, desarrollada en **Visual Basic .NET (Windows Forms)** sobre **.NET Framework 4.8** con arquitectura en **3 capas** y base de datos **Microsoft SQL Server**.

**Asignatura:** Taller de Programación II — Licenciatura en Sistemas de Información (FaCENA – UNNE)  
**Año:** 2026

---

## Características principales

- **Autenticación y seguridad:**
  - Inicio de sesión por Email o DNI con contraseñas cifradas en **SHA-256**.
  - Bloqueo temporal de cuenta (15 minutos) tras 5 intentos fallidos consecutivos.
  - Recuperación de contraseña mediante pregunta y respuesta de seguridad.
- **Control de acceso por roles:** `ADMINISTRADOR`, `GERENTE`, `CANCHERO` y `PROFESOR`, con menús y acciones restringidas según perfil.
- **Dashboard y buscador:**
  - Panel de inicio adaptado al rol (métricas y 3 gráficos estadísticos para Administrador y Gerente; resumen operativo y próxima actividad para Canchero y Profesor).
  - Buscador rápido de opciones habilitadas en la barra superior.
- **Gestión de Usuarios:** ABM con validaciones (DNI, email único, teléfono), baja lógica y eliminación en cascada de actividades agendadas si se da de baja a un profesor.
- **Gestión de Canchas y Disponibilidad:** ABM con validación de nombre único, generación automática de grilla semanal (`10:00` a `02:00` hs) y bloqueo de baja si la cancha tiene actividades activas o reservas futuras.
- **Reservas de Turnos:**
  - Listado de horarios libres en tiempo real (oculta turnos pasados, reservados u ocupados por actividades).
  - Control transaccional (`SERIALIZABLE` + `UPDLOCK, HOLDLOCK`) para impedir reservas simultáneas en la misma cancha, fecha y horario.
  - Límite de hasta 2 reservas por día y 4 por semana por cliente, anticipación máxima de 30 días, auto-efectuación pasada 1 hora y cancelación menor a 2 horas restringida al Administrador.
- **Agenda de Actividades:** programación semanal de clases con validación de solapamientos (cancha con margen mínimo de 15 minutos, reservas activas y agenda del profesor), auto-finalización por vencimiento y reactivación de canceladas.
- **Reportes y Estadísticas:** 4 vistas filtrables (listado detallado, resumen por estado, ranking de canchas e historial por cliente) con totales en pantalla y exportación a **CSV**.
- **Copia de Seguridad y Restauración:** generación y restauración de respaldos `.bak` exclusiva para Administrador y Gerente con **doble autorización** (clave de ambos) e historial auditable.

---

## Arquitectura y estructura del proyecto

El proyecto sigue una arquitectura en 3 capas utilizando procedimientos almacenados y Notación Húngara en controles de interfaz:

```text
PolideportivoApp/
├── PolideportivoApp.sln
├── Database/
│   ├── script_creacion.sql              # Tablas, restricciones, datos iniciales y SPs base
│   ├── procedimientos_almacenados.sql   # Código fuente de los 42 procedimientos almacenados
│   └── script_datos_padel_futbol.sql    # Datos de prueba adicionales
├── PolideportivoApp.Datos/              # Capa de Datos (Conexión, Entidades y Repositorios)
├── PolideportivoApp.Negocio/            # Capa de Negocio (Servicios, Validaciones y SHA-256)
├── PolideportivoApp.Presentacion/       # Capa de Presentación (Formularios WinForms y App.config)
├── DER_PolideportivoDB.pdf              # Diagrama Entidad-Relación
├── ERS_PolideportivoApp.pdf             # Especificación de Requisitos de Software (IEEE 830)
└── Manual_de_Usuario_Actualizado.pdf    # Manual de Usuario
```

---

## Requisitos previos

- Windows 10 / 11
- Visual Studio 2019 / 2022 (con soporte para .NET Framework 4.8 y VB.NET)
- Microsoft SQL Server / SQL Server Express (`.\SQLEXPRESS`)

---

## Instalación y puesta en marcha

1. **Base de datos:**
   - Abrir SQL Server Management Studio (SSMS) y conectarse a la instancia local (ej. `.\SQLEXPRESS`).
   - Ejecutar `Database/script_creacion.sql`.
   - Ejecutar `Database/procedimientos_almacenados.sql` para asegurar los 42 procedimientos almacenados actualizados.
   - *(Opcional)* Ejecutar `Database/script_datos_padel_futbol.sql` para cargar datos de ejemplo.

2. **Cadena de conexión:**
   - Verificar `PolideportivoApp.Presentacion/App.config` y ajustar `Data Source` según tu instancia de SQL Server:
   ```xml
   <connectionStrings>
       <add name="PolideportivoDB"
            connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=PolideportivoDB;Integrated Security=True;Encrypt=False"
            providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```

3. **Ejecución:**
   - Abrir `PolideportivoApp.sln` en Visual Studio, establecer `PolideportivoApp.Presentacion` como proyecto de inicio y presionar `F5`.

---

## Credenciales de prueba

| Rol | Email | Contraseña |
|---|---|---|
| ADMINISTRADOR | `admin@polideportivo.com` | `admin123` |
| GERENTE | `gerente@polideportivo.com` | `Gerente123` |
| CANCHERO | `canchero@polideportivo.com` | `canchero123` |
| PROFESOR | `carlos.gomez@polideportivo.com` | `profe123` |

> En la base de datos todas las contraseñas se almacenan cifradas con SHA-256.
