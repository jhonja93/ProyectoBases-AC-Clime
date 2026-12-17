using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>Catálogo de servicios que ofrece el taller, con su técnico responsable.</summary>
    public class FrmServicio : FrmCatalogo
    {
        public FrmServicio() : base("Servicios", "Descripción") { }

        protected override DataTable Mostrar() => NServicio.Mostrar();
        protected override DataTable Buscar(string criterio, string texto) => NServicio.BuscarDescripcion(texto);

        protected override void ConfigurarColumnas(DataGridView g) => Ui.Columnas(g, new Dictionary<string, string>
        {
            ["descripcion_serv"] = "Servicio", ["costo_serv"] = "Costo", ["tecnico"] = "Técnico responsable",
        }, "costo_serv");

        protected override bool Nuevo() => Abrir(null);
        protected override bool Editar(DataRow fila) => Abrir(fila);
        protected override string Eliminar(DataRow fila) => NServicio.Eliminar((int)fila["id_servicio"]);
        protected override string Describir(DataRow fila) => "el servicio \"" + fila["descripcion_serv"] + "\"";

        /// <summary>Empleados con una columna "nombre_completo" para las listas.</summary>
        public static DataTable Tecnicos()
        {
            DataTable t = NEmpleado.Mostrar();
            t?.Columns.Add("nombre_completo", typeof(string), "nombre_empl + ' ' + apellido_empl");
            return t;
        }

        private bool Abrir(DataRow s)
        {
            DataTable tecnicos = Ui.Verificar(Tecnicos());
            if (tecnicos == null) return false;
            if (tecnicos.Rows.Count == 0) { Ui.Error("Primero registre al menos un empleado."); return false; }

            FrmEdicion f = new FrmEdicion(s == null ? "Nuevo servicio" : "Editar servicio");
            f.Texto("descripcion", "Descripción", 256, s?["descripcion_serv"], obligatorio: true);
            f.Numero("costo", "Costo", s?["costo_serv"], decimales: 2, maximo: 100_000);
            f.Lista("tecnico", "Técnico", tecnicos, "cedula_empl", "nombre_completo", s?["cedula_empl1"]);
            f.Guardar = v => s == null
                ? NServicio.Insertar(v.Texto("descripcion"), v.Decimal("costo"), (string)v.Valor("tecnico"))
                : NServicio.Editar((int)s["id_servicio"], v.Texto("descripcion"), v.Decimal("costo"), (string)v.Valor("tecnico"));
            return f.ShowDialog(this) == DialogResult.OK;
        }
    }
}
