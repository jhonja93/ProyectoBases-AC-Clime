using System.Data;
using CapaDatos;
using CapaNegocio;

namespace Pruebas;

/// <summary>
/// Pruebas de integración contra la base acClimaDB creada con
/// database/crear_base.ps1 -ConDatosEjemplo. Cada prueba deshace lo que
/// crea, así que se pueden ejecutar sobre la base de ejemplo.
///
/// Conexión: la misma de la aplicación (appsettings.json), o la variable
/// de entorno AC_CLIMA_CONEXION.
/// </summary>
[Collection("BaseDeDatos")]   // no en paralelo: comparten la base
public class PruebasIntegracion
{
    private const string PlacaEjemplo = "GBA-1234";

    private static int IdRepuesto(string nombre) =>
        Convert.ToInt32(NRepuesto.BuscarNombre(nombre).Rows[0]["id_repuesto"]);

    private static int Stock(int idRepuesto) =>
        Convert.ToInt32(NRepuesto.Mostrar().Select($"id_repuesto = {idRepuesto}")[0]["stock_actual"]);

    private static DataRow Orden(string id) => NOrdenTrabajo.BuscarId(id).Rows[0];

    private static string CrearOrden()
    {
        string rpta = NOrdenTrabajo.Insertar(PlacaEjemplo, DateTime.Today, DateTime.Today.AddDays(2),
                                             "Prueba automática", 10m, out string id);
        Assert.Equal("OK", rpta);
        Assert.Matches(@"^OT-\d{5}$", id);
        return id;
    }

    [Fact]
    public void LaConexionDeLaAplicacionFunciona()
    {
        Assert.Equal("", new Conexion().ProbarConexion());
    }

    [Fact]
    public void LosListadosOriginalesDevuelvenLosDatosDeEjemplo()
    {
        Assert.True(NCliente.Mostrar().Rows.Count >= 3);
        Assert.True(NVehiculo.Mostrar().Rows.Count >= 4);
        Assert.True(NEmpleado.Mostrar().Rows.Count >= 3);
        Assert.True(NProveedor.Mostrar().Rows.Count >= 2);
        Assert.True(NRepuesto.Mostrar().Rows.Count >= 6);
        Assert.Single(NCliente.BuscarNumeroDocumento("0911111111").Rows);
    }

    [Fact]
    public void UnaOrdenDescuentaStockYCalculaElCosto()
    {
        int gas = IdRepuesto("Gas R134a");
        int stockAntes = Stock(gas);
        string id = CrearOrden();
        try
        {
            Assert.Equal("Pendiente", Orden(id)["estado"]);

            Assert.Equal("OK", NOrdenTrabajo.AgregarRepuesto(id, gas, 3));
            Assert.Equal("OK", NOrdenTrabajo.AgregarRepuesto(id, gas, 1));   // se suma a la línea
            Assert.Equal(stockAntes - 4, Stock(gas));
            Assert.Single(NOrdenTrabajo.MostrarRepuestos(id).Rows);

            DataRow recarga = NServicio.BuscarDescripcion("Recarga").Rows[0];
            Assert.Equal("OK", NOrdenTrabajo.AgregarServicio(id, (int)recarga["id_servicio"], DateTime.Today, 1));

            // 4 lb × 12.50 + recarga 35.00 = 85.00; saldo = 85 − 10 de adelanto
            Assert.Equal(85.00m, (decimal)Orden(id)["costo"]);
            Assert.Equal(75.00m, (decimal)Orden(id)["saldo"]);

            Assert.Equal("OK", NOrdenTrabajo.QuitarRepuesto(id, gas));
            Assert.Equal(stockAntes, Stock(gas));
            Assert.Equal(35.00m, (decimal)Orden(id)["costo"]);
        }
        finally
        {
            Assert.Equal("OK", NOrdenTrabajo.Eliminar(id));
        }
        Assert.Equal(stockAntes, Stock(gas));
    }

    [Fact]
    public void NoSeVendeMasDelStockDisponible()
    {
        int electro = IdRepuesto("Electroventilador");
        int stock = Stock(electro);
        string id = CrearOrden();
        try
        {
            string rpta = NOrdenTrabajo.AgregarRepuesto(id, electro, stock + 1);
            Assert.Contains("Stock insuficiente", rpta);
            Assert.Equal(stock, Stock(electro));
            Assert.Equal("La cantidad debe ser mayor que cero.", NOrdenTrabajo.AgregarRepuesto(id, electro, 0));
        }
        finally
        {
            NOrdenTrabajo.Eliminar(id);
        }
    }

    [Fact]
    public void LaFacturaCalculaElIvaYNoSeDuplica()
    {
        string id = CrearOrden();
        try
        {
            Assert.Contains("no tiene repuestos ni servicios", NFactura.Generar(id, false, out _));

            Assert.Equal("OK", NOrdenTrabajo.AgregarRepuesto(id, IdRepuesto("Filtro de cabina"), 2));  // 36.00
            Assert.Equal("OK", NFactura.Generar(id, false, out string codigo));
            Assert.Matches(@"^F-\d{5}$", codigo);

            DataRow f = NFactura.BuscarCodigo(codigo).Rows[0];
            Assert.Equal(36.00m, (decimal)f["subtotal"]);
            Assert.Equal(5.40m, (decimal)f["iva"]);          // 15 %
            Assert.Equal(41.40m, (decimal)f["total"]);
            Assert.Equal("Factura", f["tipo"]);
            Assert.Single(NFactura.Detalle(codigo).Rows);

            Assert.Contains("ya tiene una factura", NFactura.Generar(id, false, out _));
            Assert.Equal("OK", NFactura.Generar(id, true, out string cotizacion));   // cotizaciones sí
            Assert.StartsWith("C-", cotizacion);
        }
        finally
        {
            NOrdenTrabajo.Eliminar(id);   // borra también sus facturas
        }
    }

    [Fact]
    public void LasReglasDeLaOrdenSeValidan()
    {
        Assert.Equal("La fecha de entrega no puede ser anterior a la de ingreso.",
            NOrdenTrabajo.Insertar(PlacaEjemplo, DateTime.Today, DateTime.Today.AddDays(-1), "", 0, out _));

        string id = CrearOrden();
        try
        {
            Assert.Equal("Estado no válido.",
                NOrdenTrabajo.Editar(id, DateTime.Today, DateTime.Today, "", 0, 0, "Perdida"));
            Assert.Equal("OK",
                NOrdenTrabajo.Editar(id, DateTime.Today, DateTime.Today.AddDays(1), "Lista", 0, 0, "Entregada"));
            Assert.Equal("Entregada", Orden(id)["estado"]);
            Assert.Single(NOrdenTrabajo.BuscarEstado("Entregada").Select($"id_ordenTrabajo = '{id}'"));
        }
        finally
        {
            NOrdenTrabajo.Eliminar(id);
        }
    }

    [Fact]
    public void ServicioAltaEdicionYBaja()
    {
        Assert.Equal("El costo debe ser mayor que cero.", NServicio.Insertar("X", 0, "0912345678"));

        string descripcion = "Servicio de prueba " + Guid.NewGuid().ToString("N")[..8];
        Assert.Equal("OK", NServicio.Insertar(descripcion, 25m, "0912345678"));
        int id = (int)NServicio.BuscarDescripcion(descripcion).Rows[0]["id_servicio"];
        Assert.Equal("OK", NServicio.Editar(id, descripcion, 30m, "0923456789"));
        DataRow s = NServicio.BuscarDescripcion(descripcion).Rows[0];
        Assert.Equal(30m, (decimal)s["costo_serv"]);
        Assert.Equal("Lucía Paredes", s["tecnico"]);
        Assert.Equal("OK", NServicio.Eliminar(id));
        Assert.Empty(NServicio.BuscarDescripcion(descripcion).Rows);
    }

    [Fact]
    public void EmpleadoSeGuardaConSuCedula()
    {
        const string cedula = "0999999990";
        NEmpleado.Eliminar(cedula);   // por si quedó de una ejecución anterior
        Assert.Equal("OK", NEmpleado.Insertar(cedula, "Prueba", "Automática", "0990000000", "Calle 1"));
        try
        {
            Assert.Equal("OK", NEmpleado.Editar(cedula, "Prueba", "Editada", "0990000001", "Calle 2"));
            DataRow e = NEmpleado.BuscarCedula(cedula).Rows[0];
            Assert.Equal("Editada", e["apellido_empl"]);
        }
        finally
        {
            Assert.Equal("OK", NEmpleado.Eliminar(cedula));
        }
        Assert.Empty(NEmpleado.BuscarCedula(cedula).Rows);
    }

    [Fact]
    public void ProveedorSeEditaCorrectamente()
    {
        string nombre = "Prov" + Guid.NewGuid().ToString("N")[..6];
        Assert.Equal("OK", NProveedor.Insertar(nombre, "Responsable", "Dirección 1", "042000001"));
        int id = (int)NProveedor.BuscarNombre(nombre).Rows[0]["id_proveedor"];
        try
        {
            Assert.Equal("OK", NProveedor.Editar(id, nombre, "Nuevo Responsable", "Dirección 2", "042000002"));
            DataRow p = NProveedor.BuscarNombre(nombre).Rows[0];
            Assert.Equal("Nuevo Responsable", p["responsable"]);
            Assert.Equal("042000002", p["telefono_prov"]);
            Assert.Equal("Dirección 2", p["direccion_prov"]);
        }
        finally
        {
            NProveedor.Eliminar(id);
        }
    }

    [Fact]
    public void LosReportesDevuelvenDatos()
    {
        DateTime desde = new DateTime(2026, 1, 1), hasta = new DateTime(2026, 12, 31);
        foreach (string reporte in NReporte.Disponibles)
            Assert.NotNull(NReporte.Generar(reporte, desde, hasta, 5));

        Assert.True(NReporte.Generar("Órdenes por estado", desde, hasta, 0).Rows.Count >= 3);
        Assert.Contains(NReporte.Generar("Repuestos con stock bajo", desde, hasta, 5).AsEnumerable(),
                        r => (string)r["nombre"] == "Electroventilador");
        Assert.Throws<ArgumentException>(() => NReporte.Generar("Ingresos por mes", hasta, desde, 0));
    }
}
