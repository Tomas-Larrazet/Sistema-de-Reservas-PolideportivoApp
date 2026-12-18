# 🏟️ Sistema de Gestión de Polideportivo

**Materia:** Taller de Programación II  
**Carrera:** Licenciatura en Sistemas de Información  
**Lenguaje:** Visual Basic .NET (WinForms)  
**Plataforma:** .NET Framework 4.8  
**Base de Datos:** Microsoft SQL Server  
**Arquitectura:** 3 Capas (Presentación / Negocio / Datos)  
**Notación:** Notación Húngara (estándar de la cátedra)

---

## 📁 Estructura del Proyecto

```
PolideportivoApp/
│
├── PolideportivoApp.sln                  # Solución Visual Studio
│
├── Database/
│   └── script_creacion.sql              # Script SQL Server con Tablas, SPs (ABM y Reportes) y Datos de Prueba
│
├── PolideportivoApp.Datos/              # CAPA DE DATOS (Acceso a BD y Modelos)
│   ├── ConexionBD.vb                    # Gestión de SqlConnection con App.config
│   ├── Entidades/                       # Clases de dominio y DTOs de reportes
│   │   ├── Rol.vb
│   │   ├── Usuario.vb
│   │   └── ReporteReserva.vb
│   ├── RolRepository.vb                 # Consulta a sp_Listar_Roles
│   ├── UsuarioRepository.vb             # Ejecución de sp_ABM_Usuario, sp_Buscar_Usuarios, sp_Login_Usuario, etc.
│   └── ReporteRepository.vb             # Ejecución de SPs de reportes y estadísticas
│
├── PolideportivoApp.Negocio/            # CAPA DE NEGOCIO (Reglas, Validaciones y Servicios)
│   ├── Excepciones/
│   │   └── ValidacionException.vb       # Excepciones de reglas de negocio
│   └── Servicios/
│       ├── UsuarioService.vb            # Validaciones completas y reglas de usuario
│       ├── RolService.vb                # Lógica de roles
│       └── ReporteService.vb            # Validaciones de rangos y lógica de reportes
│
└── PolideportivoApp.Presentacion/       # CAPA DE PRESENTACION (WinForms)
    ├── App.config                       # Cadena de conexión a SQL Server
    ├── Program.vb                       # Punto de entrada de la aplicación
    ├── Helpers/
    │   └── SesionActual.vb              # Manejo en memoria del usuario autenticado y rol
    └── Forms/
        ├── frmLogin                     # Inicio de sesión con autenticación
        ├── frmPrincipal                 # Menú Principal MDI con control de accesos por rol
        ├── frmUsuariosLista             # Listado, búsqueda y control de usuarios (CRUD)
        ├── frmUsuarioAE                 # Formulario de Alta y Edición con validaciones visuales
        └── frmReportesReservas          # Módulo integral de Reportes y Listados de Reservas
```

---

## ⚙️ Puesta en Marcha

### 1. Base de Datos en SQL Server
1. Abrir **SQL Server Management Studio (SSMS)**.
2. Conectarse a la instancia local de SQL Server.
3. Abrir y ejecutar el archivo:
   `PolideportivoApp\Database\script_creacion.sql`
4. Este script creará la base de datos `PolideportivoDB`, todas las tablas, los stored procedures con el patrón ABM y los datos de prueba iniciales.

### 2. Cadena de Conexión
Si tu instancia de SQL Server tiene un nombre específico (ej: `.\SQLEXPRESS` o `localhost\SQLEXPRESS`), podés cambiarla en `PolideportivoApp.Presentacion\App.config`:

```xml
<connectionStrings>
    <add name="PolideportivoDB" 
         connectionString="Data Source=.;Initial Catalog=PolideportivoDB;Integrated Security=True;Encrypt=False" 
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

### 3. Credenciales de Acceso por Defecto
- **Usuario / Email:** `admin@polideportivo.com`
- **Contraseña:** `admin123`
- **Rol:** `ADMINISTRADOR`

---

## 🚀 Funcionalidades Implementadas

### 1. CRUD Completo de Usuarios (Prioridad 1)
- **Listado y Búsqueda:** Búsqueda en tiempo real por nombre, apellido, email, teléfono o rol. Filtro por usuarios activos e inactivos.
- **Alta de Usuario:**
  - Validación de campos obligatorios (Nombre, Apellido, Email, Rol, Pregunta y Respuesta de Seguridad).
  - Validación de formato de correo con expresión regular.
  - Validación de email único contra la base de datos.
  - Validación de contraseña mínima (6 caracteres) y confirmación coincidente.
  - Formato numérico de teléfono opcional (6 a 15 dígitos).
  - Mensajes de error contextuales y ErrorProvider visual.
- **Modificación:** Edición de datos personales, teléfono, rol y estado activo. Opción para cambiar contraseña solo si se desea.
- **Baja Lógica / Reactivación:** El sistema realiza baja lógica (`Activo = 0`) para preservar la integridad referencial de reservas históricas. Impide eliminar al único administrador del sistema. Permite reactivar usuarios dados de baja.

### 2. Módulo de Reportes y Listados de Reservas (Prioridad 2)
- **Filtros Avanzados:**
  - Filtrado por rango de fechas (Fecha Desde y Fecha Hasta con validación).
  - Filtrado por estado de la reserva (`TODOS`, `Pendiente`, `Confirmada`, `Efectuada`, `Cancelada`).
  - Búsqueda por cliente o teléfono.
- **4 Pestañas de Reportes Especializados:**
  1. **📋 Listado Detallado de Reservas:** Visualización completa de cada turno (Cancha, Deporte, Cliente, Teléfono, Horario, Estado, Monto y Empleado Creador).
  2. **📊 Resumen por Estado:** Cantidad de turnos y monto total agrupado por estado.
  3. **🏆 Ranking de Canchas:** Canchas más solicitadas y recaudación individual por cancha.
  4. **👤 Historial por Cliente:** Cantidad de reservas por cliente, efectividad y monto gastado.
- **Totales en Pantalla:** Cálculo dinámico de turnos totales y monto total facturado.
- **Exportación a CSV:** Permite exportar cualquier reporte visualizado a formato `.csv` compatible con Excel.
