using System.Data;
using CapaDatos;

namespace CapaNegocio
{
    /// <summary>Reglas de negocio del catálogo de servicios.</summary>
    public class NServicio
    {
        private static string Validar(string descripcion, decimal costo, string cedulaTecnico)
        {
            if (string.IsNullOrWhiteSpace(descripcion)) return "Ingrese la descripción del servicio.";
            if (costo <= 0) return "El costo debe ser mayor que cero.";
            if (string.IsNullOrWhiteSpace(cedulaTecnico)) return "Seleccione el técnico responsable.";
            return null;
        }

        public static string Insertar(string descripcion, decimal costo, string cedulaTecnico)
        {
            return Validar(descripcion, costo, cedulaTecnico)
                ?? new DServicio { Descripcion = descripcion.Trim(), Costo = costo, CedulaTecnico = cedulaTecnico }.Insertar();
        }

        public static string Editar(int idServicio, string descripcion, decimal costo, string cedulaTecnico)
        {
            return Validar(descripcion, costo, cedulaTecnico)
                ?? new DServicio { IdServicio = idServicio, Descripcion = descripcion.Trim(), Costo = costo,
                                   CedulaTecnico = cedulaTecnico }.Editar();
        }

        public static string Eliminar(int idServicio) { return DServicio.Eliminar(idServicio); }
        public static DataTable Mostrar() { return DServicio.Mostrar(); }
        public static DataTable BuscarDescripcion(string texto) { return DServicio.BuscarDescripcion(texto); }
    }
}
