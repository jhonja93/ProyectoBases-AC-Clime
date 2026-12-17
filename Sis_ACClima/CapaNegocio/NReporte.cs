using System;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    /// <summary>Reportes gerenciales disponibles en el formulario Reportes.</summary>
    public static class NReporte
    {
        public static readonly string[] Disponibles =
        {
            "Órdenes por estado",
            "Repuestos con stock bajo",
            "Ingresos por mes",
            "Servicios más solicitados",
            "Clientes frecuentes"
        };

        /// <summary>¿El reporte usa el rango de fechas?</summary>
        public static bool UsaFechas(string reporte)
        {
            return reporte == "Ingresos por mes" || reporte == "Servicios más solicitados"
                || reporte == "Clientes frecuentes";
        }

        public static DataTable Generar(string reporte, DateTime desde, DateTime hasta, int stockMinimo)
        {
            if (hasta.Date < desde.Date) throw new ArgumentException("La fecha final es anterior a la inicial.");
            switch (reporte)
            {
                case "Órdenes por estado": return DReporte.OrdenesPorEstado();
                case "Repuestos con stock bajo": return DReporte.StockBajo(stockMinimo);
                case "Ingresos por mes": return DReporte.IngresosPorMes(desde.Date, hasta.Date);
                case "Servicios más solicitados": return DReporte.ServiciosMasSolicitados(desde.Date, hasta.Date);
                case "Clientes frecuentes": return DReporte.ClientesFrecuentes(desde.Date, hasta.Date);
                default: throw new ArgumentException("Reporte desconocido: " + reporte);
            }
        }
    }
}
