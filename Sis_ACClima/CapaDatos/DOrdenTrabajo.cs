using System;
using System.Data;
using Microsoft.Data.SqlClient;
using P = CapaDatos.Procedimiento;

namespace CapaDatos
{
    /// <summary>Órdenes de trabajo y sus detalles (repuestos y servicios).</summary>
    public class DOrdenTrabajo
    {
        public string IdOrden { get; set; }
        public string Placa { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaEntrega { get; set; }
        public string Descripcion { get; set; }
        public decimal Adelanto { get; set; }
        public string Estado { get; set; }

        /// <summary>Crea la orden. Si sale bien, IdOrden queda con el código generado.</summary>
        public string Insertar()
        {
            SqlParameter id = P.Salida("@idorden", SqlDbType.VarChar, 15);
            string rpta = P.Ejecutar("spinsertar_orden_trabajo", id,
                P.Entrada("@placa", SqlDbType.VarChar, this.Placa, 8),
                P.Entrada("@fecha_in", SqlDbType.Date, this.FechaIngreso),
                P.Entrada("@fecha_out", SqlDbType.Date, this.FechaEntrega),
                P.Entrada("@descripcion", SqlDbType.VarChar, this.Descripcion, 256),
                P.Entrada("@adelanto", SqlDbType.Money, this.Adelanto));
            if (rpta == "OK") this.IdOrden = Convert.ToString(id.Value);
            return rpta;
        }

        public string Editar()
        {
            return P.Ejecutar("speditar_orden_trabajo",
                P.Entrada("@idorden", SqlDbType.VarChar, this.IdOrden, 15),
                P.Entrada("@fecha_out", SqlDbType.Date, this.FechaEntrega),
                P.Entrada("@descripcion", SqlDbType.VarChar, this.Descripcion, 256),
                P.Entrada("@adelanto", SqlDbType.Money, this.Adelanto),
                P.Entrada("@estado", SqlDbType.VarChar, this.Estado, 15));
        }

        public static string Eliminar(string idOrden)
        {
            return P.Ejecutar("speliminar_orden_trabajo",
                P.Entrada("@idorden", SqlDbType.VarChar, idOrden, 15));
        }

        public static DataTable Mostrar()
        {
            return P.Consultar("spmostrar_orden_trabajo");
        }

        public static DataTable BuscarPlaca(string placa)
        {
            return P.Consultar("spbuscar_orden_trabajo_placa",
                P.Entrada("@textobuscar", SqlDbType.VarChar, placa, 8));
        }

        public static DataTable BuscarEstado(string estado)
        {
            return P.Consultar("spbuscar_orden_trabajo_estado",
                P.Entrada("@estado", SqlDbType.VarChar, estado, 15));
        }

        public static DataTable BuscarId(string idOrden)
        {
            return P.Consultar("spbuscar_orden_trabajo_id",
                P.Entrada("@idorden", SqlDbType.VarChar, idOrden, 15));
        }

        // --- Repuestos de la orden ---------------------------------------

        public static DataTable MostrarRepuestos(string idOrden)
        {
            return P.Consultar("spmostrar_detalle_orden",
                P.Entrada("@idorden", SqlDbType.VarChar, idOrden, 15));
        }

        public static string AgregarRepuesto(string idOrden, int idRepuesto, int cantidad)
        {
            return P.Ejecutar("spinsertar_detalle_orden",
                P.Entrada("@idorden_trabajo", SqlDbType.VarChar, idOrden, 15),
                P.Entrada("@idrepuesto", SqlDbType.Int, idRepuesto),
                P.Entrada("@cantidad", SqlDbType.Int, cantidad));
        }

        public static string QuitarRepuesto(string idOrden, int idRepuesto)
        {
            return P.Ejecutar("speliminar_detalle_orden",
                P.Entrada("@idorden_trabajo", SqlDbType.VarChar, idOrden, 15),
                P.Entrada("@idrepuesto", SqlDbType.Int, idRepuesto));
        }

        // --- Servicios de la orden ---------------------------------------

        public static DataTable MostrarServicios(string idOrden)
        {
            return P.Consultar("spmostrar_detalle_servicio",
                P.Entrada("@idorden", SqlDbType.VarChar, idOrden, 15));
        }

        public static string AgregarServicio(string idOrden, int idServicio, DateTime fecha, int cantidad)
        {
            return P.Ejecutar("spinsertar_detalle_servicio",
                P.Entrada("@idorden_trabajo", SqlDbType.VarChar, idOrden, 15),
                P.Entrada("@idservicio", SqlDbType.Int, idServicio),
                P.Entrada("@fecha", SqlDbType.Date, fecha),
                P.Entrada("@cantidad", SqlDbType.Int, cantidad));
        }

        public static string QuitarServicio(string idOrden, int idServicio)
        {
            return P.Ejecutar("speliminar_detalle_servicio",
                P.Entrada("@idorden_trabajo", SqlDbType.VarChar, idOrden, 15),
                P.Entrada("@idservicio", SqlDbType.Int, idServicio));
        }
    }
}
