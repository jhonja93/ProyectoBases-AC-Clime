using System;
using System.Data;
using Microsoft.Data.SqlClient;
using P = CapaDatos.Procedimiento;

namespace CapaDatos
{
    /// <summary>
    /// Facturas y cotizaciones. Se generan a partir de una orden de trabajo:
    /// el subtotal sale de sus repuestos y servicios (ver spgenerar_factura).
    /// </summary>
    public class DFactura
    {
        /// <summary>Genera la factura o cotización. Devuelve "OK" y deja el código en <paramref name="codigo"/>.</summary>
        public static string Generar(string idOrden, bool esCotizacion, double porcentajeIva, out string codigo)
        {
            SqlParameter salida = P.Salida("@codigo", SqlDbType.VarChar, 10);
            string rpta = P.Ejecutar("spgenerar_factura", salida,
                P.Entrada("@idorden", SqlDbType.VarChar, idOrden, 15),
                P.Entrada("@es_cotizacion", SqlDbType.Int, esCotizacion ? 1 : 0),
                P.Entrada("@porcentaje_iva", SqlDbType.Float, porcentajeIva));
            codigo = rpta == "OK" ? Convert.ToString(salida.Value) : null;
            return rpta;
        }

        public static string Eliminar(string codigo)
        {
            return P.Ejecutar("speliminar_factura", P.Entrada("@codigo", SqlDbType.VarChar, codigo, 10));
        }

        public static DataTable Mostrar()
        {
            return P.Consultar("spmostrar_factura");
        }

        public static DataTable BuscarCodigo(string codigo)
        {
            return P.Consultar("spbuscar_factura_codigo", P.Entrada("@textobuscar", SqlDbType.VarChar, codigo, 10));
        }

        public static DataTable BuscarCliente(string texto)
        {
            return P.Consultar("spbuscar_factura_cliente", P.Entrada("@textobuscar", SqlDbType.VarChar, texto, 50));
        }

        public static DataTable Detalle(string codigo)
        {
            return P.Consultar("spmostrar_factura_detalle", P.Entrada("@codigo", SqlDbType.VarChar, codigo, 10));
        }
    }
}
