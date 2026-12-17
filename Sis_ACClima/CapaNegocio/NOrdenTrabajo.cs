using System;
using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    /// <summary>Reglas de negocio de las órdenes de trabajo.</summary>
    public class NOrdenTrabajo
    {
        public static readonly string[] Estados = { "Pendiente", "En proceso", "Terminada", "Entregada" };

        private static string Validar(string placa, DateTime ingreso, DateTime entrega, decimal adelanto)
        {
            if (string.IsNullOrWhiteSpace(placa)) return "Seleccione el vehículo.";
            if (entrega.Date < ingreso.Date) return "La fecha de entrega no puede ser anterior a la de ingreso.";
            if (adelanto < 0) return "El adelanto no puede ser negativo.";
            return null;
        }

        /// <summary>Crea la orden. Devuelve "OK" y el código generado en <paramref name="idOrden"/>.</summary>
        public static string Insertar(string placa, DateTime ingreso, DateTime entrega,
                                      string descripcion, decimal adelanto, out string idOrden)
        {
            idOrden = null;
            string error = Validar(placa, ingreso, entrega, adelanto);
            if (error != null) return error;

            DOrdenTrabajo orden = new DOrdenTrabajo
            {
                Placa = placa.Trim(), FechaIngreso = ingreso.Date, FechaEntrega = entrega.Date,
                Descripcion = descripcion?.Trim(), Adelanto = adelanto
            };
            string rpta = orden.Insertar();
            idOrden = orden.IdOrden;
            return rpta;
        }

        public static string Editar(string idOrden, DateTime ingreso, DateTime entrega,
                                    string descripcion, decimal adelanto, decimal costo, string estado)
        {
            string error = Validar("-", ingreso, entrega, adelanto);
            if (error != null) return error;
            if (Array.IndexOf(Estados, estado) < 0) return "Estado no válido.";
            if (adelanto > costo && costo > 0) return "El adelanto no puede superar el costo de la orden.";

            return new DOrdenTrabajo
            {
                IdOrden = idOrden, FechaEntrega = entrega.Date, Descripcion = descripcion?.Trim(),
                Adelanto = adelanto, Estado = estado
            }.Editar();
        }

        public static string Eliminar(string idOrden) { return DOrdenTrabajo.Eliminar(idOrden); }
        public static DataTable Mostrar() { return DOrdenTrabajo.Mostrar(); }
        public static DataTable BuscarPlaca(string placa) { return DOrdenTrabajo.BuscarPlaca(placa); }
        public static DataTable BuscarEstado(string estado) { return DOrdenTrabajo.BuscarEstado(estado); }
        public static DataTable BuscarId(string idOrden) { return DOrdenTrabajo.BuscarId(idOrden); }

        public static DataTable MostrarRepuestos(string idOrden) { return DOrdenTrabajo.MostrarRepuestos(idOrden); }
        public static DataTable MostrarServicios(string idOrden) { return DOrdenTrabajo.MostrarServicios(idOrden); }

        public static string AgregarRepuesto(string idOrden, int idRepuesto, int cantidad)
        {
            if (cantidad <= 0) return "La cantidad debe ser mayor que cero.";
            return DOrdenTrabajo.AgregarRepuesto(idOrden, idRepuesto, cantidad);
        }

        public static string QuitarRepuesto(string idOrden, int idRepuesto)
        {
            return DOrdenTrabajo.QuitarRepuesto(idOrden, idRepuesto);
        }

        public static string AgregarServicio(string idOrden, int idServicio, DateTime fecha, int cantidad)
        {
            if (cantidad <= 0) return "La cantidad debe ser mayor que cero.";
            return DOrdenTrabajo.AgregarServicio(idOrden, idServicio, fecha.Date, cantidad);
        }

        public static string QuitarServicio(string idOrden, int idServicio)
        {
            return DOrdenTrabajo.QuitarServicio(idOrden, idServicio);
        }
    }
}
