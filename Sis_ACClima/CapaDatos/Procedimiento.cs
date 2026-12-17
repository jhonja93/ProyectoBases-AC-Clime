using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    /// <summary>
    /// Ayudante para llamar procedimientos almacenados con menos código.
    ///
    /// Las clases originales (DCliente, DEmpleado...) arman cada parámetro a
    /// mano; las nuevas (DOrdenTrabajo, DServicio, DFactura, DReporte) usan
    /// este ayudante. Mantiene la misma convención del proyecto: los métodos
    /// que modifican datos devuelven "OK" o el mensaje de error.
    /// </summary>
    public static class Procedimiento
    {
        public static SqlParameter Entrada(string nombre, SqlDbType tipo, object valor, int tamano = 0)
        {
            SqlParameter p = new SqlParameter(nombre, tipo) { Value = valor ?? DBNull.Value };
            if (tamano > 0) p.Size = tamano;
            return p;
        }

        public static SqlParameter Salida(string nombre, SqlDbType tipo, int tamano = 0)
        {
            SqlParameter p = new SqlParameter(nombre, tipo) { Direction = ParameterDirection.Output };
            if (tamano > 0) p.Size = tamano;
            return p;
        }

        private static SqlCommand Comando(SqlConnection conexion, string nombre, SqlParameter[] parametros)
        {
            SqlCommand cmd = new SqlCommand(nombre, conexion) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddRange(parametros);
            return cmd;
        }

        /// <summary>Ejecuta un procedimiento que modifica datos. Devuelve "OK" o el error.</summary>
        public static string Ejecutar(string nombre, params SqlParameter[] parametros)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Conexion.conexion))
                using (SqlCommand cmd = Comando(con, nombre, parametros))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    return "OK";
                }
            }
            catch (SqlException ex)
            {
                return ex.Message;
            }
        }

        /// <summary>Ejecuta un procedimiento que devuelve filas.</summary>
        public static DataTable Consultar(string nombre, params SqlParameter[] parametros)
        {
            DataTable tabla = new DataTable(nombre);
            try
            {
                using (SqlConnection con = new SqlConnection(Conexion.conexion))
                using (SqlCommand cmd = Comando(con, nombre, parametros))
                using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd))
                {
                    adaptador.Fill(tabla);
                }
            }
            catch (SqlException)
            {
                tabla = null;   // misma convención que las clases originales
            }
            return tabla;
        }
    }
}
