using System;
using System.Data;
using System.IO;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace CapaDatos
{
    /// <summary>
    /// Cadena de conexión a SQL Server.
    ///
    /// Se toma, en este orden, de:
    ///   1. la variable de entorno AC_CLIMA_CONEXION;
    ///   2. appsettings.local.json (no se sube al repositorio);
    ///   3. appsettings.json;
    ///   4. un valor por defecto: SQL Server Express local.
    /// </summary>
    public class Conexion
    {
        public const string PorDefecto =
            @"Server=localhost\SQLEXPRESS;Database=acClimaDB;Integrated Security=true;TrustServerCertificate=true";

        private static string _conexion;

        public static string conexion
        {
            get { return _conexion ?? (_conexion = Cargar()); }
            set { _conexion = value; }
        }

        private static string Cargar()
        {
            string variable = Environment.GetEnvironmentVariable("AC_CLIMA_CONEXION");
            if (!string.IsNullOrWhiteSpace(variable)) return variable;

            foreach (string archivo in new[] { "appsettings.local.json", "appsettings.json" })
            {
                string ruta = Path.Combine(AppContext.BaseDirectory, archivo);
                if (!File.Exists(ruta)) continue;
                using (JsonDocument json = JsonDocument.Parse(File.ReadAllText(ruta)))
                {
                    if (json.RootElement.TryGetProperty("ConnectionStrings", out JsonElement cadenas)
                        && cadenas.TryGetProperty("acClimaDB", out JsonElement valor)
                        && !string.IsNullOrWhiteSpace(valor.GetString()))
                    {
                        return valor.GetString();
                    }
                }
            }
            return PorDefecto;
        }

        public string ProbarConexion()
        {
            string rpta = "";
            SqlConnection SqlCon = new SqlConnection();
            try
            {
                SqlCon.ConnectionString = Conexion.conexion;
                SqlCon.Open();
            }
            catch (Exception ex)
            {
                rpta = ex.Message;
            }
            finally
            {
                if (SqlCon.State == ConnectionState.Open) SqlCon.Close();
            }
            return rpta;
        }
    }
}
