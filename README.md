# AC-Clima

Sistema de escritorio para un taller de reparación de **aire acondicionado automotriz**: clientes y sus vehículos, órdenes de trabajo con los repuestos y servicios aplicados, inventario, facturación y reportes.

Proyecto de la materia de Bases de Datos (2015), hecho por Daniel Izquierdo, rockerlp y Jhon Barreiro. En 2026 se terminó y se migró a .NET 8.

## Funciones

| Módulo | Qué hace |
|---|---|
| **Clientes** | Alta, edición, búsqueda y baja. Desde el cliente se registran sus vehículos. |
| **Vehículos** | Catálogo con su dueño; desde un vehículo se abre una orden de trabajo nueva. |
| **Órdenes de trabajo** | Código automático (`OT-00001`), estados *Pendiente → En proceso → Terminada → Entregada*, adelanto y saldo. Se agregan repuestos (descuentan stock) y servicios; el costo se recalcula solo. |
| **Repuestos** | Inventario con stock inicial y actual. No deja vender más de lo que hay. |
| **Servicios** | Catálogo de servicios con su costo y técnico responsable. |
| **Proveedores / Empleados** | Catálogos. |
| **Facturas** | Factura (`F-00001`) o cotización (`C-00001`) generada desde una orden, con IVA del 15 %. Se ve e imprime. Una orden solo tiene una factura. |
| **Reportes** | Órdenes por estado, repuestos con stock bajo, ingresos por mes, servicios más solicitados y clientes frecuentes. Se exportan a CSV (Excel). |

## Requisitos

- Windows
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (Express alcanza) y [sqlcmd](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility)

Con winget:

```powershell
winget install Microsoft.DotNet.SDK.8
winget install Microsoft.SQLServer.2022.Express
winget install Microsoft.Sqlcmd
```

## Instalación

1. **Crear la base de datos** (con datos de ejemplo opcionales):

   ```powershell
   .\database\crear_base.ps1 -ConDatosEjemplo
   ```

   Por defecto usa `localhost\SQLEXPRESS` con autenticación de Windows. Para otro servidor: `-Servidor "(localdb)\MSSQLLocalDB"`. El script se puede volver a ejecutar: solo crea lo que falta y actualiza los procedimientos.

2. **Ejecutar la aplicación**:

   ```powershell
   dotnet run --project Sis_ACClima\Sis_ACClima
   ```

3. **Pruebas** (contra la base de ejemplo; cada prueba deshace lo que crea):

   ```powershell
   dotnet test Sis_ACClima\Pruebas
   ```

### Cadena de conexión

Se toma, en este orden, de:

1. la variable de entorno `AC_CLIMA_CONEXION`,
2. `appsettings.local.json` (no se sube a git; útil para configuraciones personales),
3. `appsettings.json`:

```json
{ "ConnectionStrings": { "acClimaDB": "Server=localhost\\SQLEXPRESS;Database=acClimaDB;Integrated Security=true;TrustServerCertificate=true" } }
```

## Estructura

```
database/
  01_esquema.sql          13 tablas con claves, restricciones y valores por defecto
  02_procedimientos.sql   procedimientos almacenados y vistas (toda la lógica de datos)
  03_datos_ejemplo.sql    datos ficticios para probar
  crear_base.ps1          ejecuta los scripts en orden
Sis_ACClima/
  CapaDatos/              acceso a datos: llama a los procedimientos (Microsoft.Data.SqlClient)
  CapaNegocio/            validaciones y reglas de negocio
  CapaPresentacion/       formularios Windows Forms
  Sis_ACClima/            ejecutable y menú principal
  Pruebas/                pruebas de integración (xUnit)
```

Arquitectura en tres capas, como en el original: los formularios llaman a la capa de negocio, que valida y llama a la capa de datos, que solo ejecuta procedimientos almacenados. Las operaciones que tocan varias tablas (agregar un repuesto a una orden, generar una factura, borrar una orden) se hacen dentro de una transacción en el procedimiento, así que el stock y los totales siempre quedan consistentes.

## Qué cambió respecto de 2015

- **.NET Framework 4.5.1 → .NET 8**, proyectos en formato SDK, `System.Data.SqlClient` → `Microsoft.Data.SqlClient`. El ReportViewer (que no existe en .NET 8) se reemplazó por reportes basados en procedimientos con exportación a CSV.
- **Se completaron** órdenes de trabajo, servicios, facturas, proveedores y reportes, que en 2015 eran solo diseño de formularios o tablas sin código.
- **Se restauraron los scripts SQL**, que el último commit de 2015 había borrado, y se unificaron en tres scripts que se pueden volver a ejecutar.
- **Errores corregidos**, entre otros: el alta de empleados no guardaba la cédula (clave primaria); varios `spinsertar_*` no devolvían el id; `spinsertar_detalle_orden` insertaba 4 columnas con 3 valores; la edición y el alta de proveedores enviaban el teléfono en el campo del responsable; la búsqueda de proveedores por nombre buscaba por responsable; faltaban `spbuscar_cliente` y la eliminación de empleados.
- **Cambios al esquema**: `ordenTrabajo` tiene `estado` y `adelanto`; `detalle_orden` guarda el precio al momento de la venta; los detalles tienen clave primaria y se borran en cascada con su orden; `servicio.id_servicio` es identity; el teléfono del empleado es texto (para no perder el 0 inicial).
- Se quitaron los archivos compilados (`bin/`, `obj/`) del repositorio y los formularios duplicados o sin terminar.
