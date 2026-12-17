using System;
using System.Data;
using P = CapaDatos.Procedimiento;

namespace CapaDatos
{
    /// <summary>Consultas de los reportes gerenciales.</summary>
    public static class DReporte
    {
        public static DataTable OrdenesPorEstado()
        {
            return P.Consultar("spreporte_ordenes_por_estado");
        }

        public static DataTable StockBajo(int minimo)
        {
            return P.Consultar("spreporte_stock_bajo", P.Entrada("@minimo", SqlDbType.Int, minimo));
        }

        public static DataTable IngresosPorMes(DateTime desde, DateTime hasta)
        {
            return P.Consultar("spreporte_ingresos_por_mes",
                P.Entrada("@desde", SqlDbType.Date, desde), P.Entrada("@hasta", SqlDbType.Date, hasta));
        }

        public static DataTable ServiciosMasSolicitados(DateTime desde, DateTime hasta)
        {
            return P.Consultar("spreporte_servicios_mas_solicitados",
                P.Entrada("@desde", SqlDbType.Date, desde), P.Entrada("@hasta", SqlDbType.Date, hasta));
        }

        public static DataTable ClientesFrecuentes(DateTime desde, DateTime hasta)
        {
            return P.Consultar("spreporte_clientes_frecuentes",
                P.Entrada("@desde", SqlDbType.Date, desde), P.Entrada("@hasta", SqlDbType.Date, hasta));
        }
    }
}
