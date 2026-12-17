using System;
using System.Data;
using Microsoft.Data.SqlClient;
using P = CapaDatos.Procedimiento;

namespace CapaDatos
{
    /// <summary>Catálogo de servicios del taller.</summary>
    public class DServicio
    {
        public int IdServicio { get; set; }
        public string Descripcion { get; set; }
        public decimal Costo { get; set; }
        public string CedulaTecnico { get; set; }

        public string Insertar()
        {
            SqlParameter id = P.Salida("@idservicio", SqlDbType.Int);
            string rpta = P.Ejecutar("spinsertar_servicio", id,
                P.Entrada("@descripcion", SqlDbType.VarChar, this.Descripcion, 256),
                P.Entrada("@costo", SqlDbType.Money, this.Costo),
                P.Entrada("@cedula_empl", SqlDbType.VarChar, this.CedulaTecnico, 10));
            if (rpta == "OK") this.IdServicio = Convert.ToInt32(id.Value);
            return rpta;
        }

        public string Editar()
        {
            return P.Ejecutar("speditar_servicio",
                P.Entrada("@idservicio", SqlDbType.Int, this.IdServicio),
                P.Entrada("@descripcion", SqlDbType.VarChar, this.Descripcion, 256),
                P.Entrada("@costo", SqlDbType.Money, this.Costo),
                P.Entrada("@cedula_empl", SqlDbType.VarChar, this.CedulaTecnico, 10));
        }

        public static string Eliminar(int idServicio)
        {
            return P.Ejecutar("speliminar_servicio", P.Entrada("@idservicio", SqlDbType.Int, idServicio));
        }

        public static DataTable Mostrar()
        {
            return P.Consultar("spmostrar_servicio");
        }

        public static DataTable BuscarDescripcion(string texto)
        {
            return P.Consultar("spbuscar_servicio_descripcion",
                P.Entrada("@textobuscar", SqlDbType.VarChar, texto, 50));
        }
    }
}
