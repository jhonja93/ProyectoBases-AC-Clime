using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    /// <summary>Reglas de negocio de facturas y cotizaciones.</summary>
    public class NFactura
    {
        /// <summary>
        /// Porcentaje de IVA vigente en Ecuador (15 % desde abril de 2024; en
        /// 2015, cuando se hizo el proyecto, era 12 %).
        /// </summary>
        public const double PorcentajeIva = 15;

        public static string Generar(string idOrden, bool esCotizacion, out string codigo)
        {
            codigo = null;
            if (string.IsNullOrWhiteSpace(idOrden)) return "Seleccione una orden de trabajo.";
            return DFactura.Generar(idOrden, esCotizacion, PorcentajeIva, out codigo);
        }

        public static string Eliminar(string codigo) { return DFactura.Eliminar(codigo); }
        public static DataTable Mostrar() { return DFactura.Mostrar(); }
        public static DataTable BuscarCodigo(string codigo) { return DFactura.BuscarCodigo(codigo); }
        public static DataTable BuscarCliente(string texto) { return DFactura.BuscarCliente(texto); }
        public static DataTable Detalle(string codigo) { return DFactura.Detalle(codigo); }
    }
}
