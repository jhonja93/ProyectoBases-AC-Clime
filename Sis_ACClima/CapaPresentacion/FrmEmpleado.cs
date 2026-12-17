using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>Catálogo de empleados (técnicos del taller).</summary>
    public class FrmEmpleado : FrmCatalogo
    {
        public FrmEmpleado() : base("Empleados", "Apellido", "Nombre", "Cédula") { }

        protected override DataTable Mostrar() => NEmpleado.Mostrar();

        protected override DataTable Buscar(string criterio, string texto) => criterio switch
        {
            "Nombre" => NEmpleado.BuscarNombre(texto),
            "Cédula" => NEmpleado.BuscarCedula(texto),
            _ => NEmpleado.BuscarApellido(texto),
        };

        protected override void ConfigurarColumnas(DataGridView g) => Ui.Columnas(g, new Dictionary<string, string>
        {
            ["cedula_empl"] = "Cédula", ["apellido_empl"] = "Apellido", ["nombre_empl"] = "Nombre",
            ["telefono_empl"] = "Teléfono", ["direccion_empl"] = "Dirección",
        });

        protected override bool Nuevo() => Abrir(null);
        protected override bool Editar(DataRow fila) => Abrir(fila);
        protected override string Eliminar(DataRow fila) => NEmpleado.Eliminar((string)fila["cedula_empl"]);
        protected override string Describir(DataRow fila) =>
            "al empleado " + fila["nombre_empl"] + " " + fila["apellido_empl"];

        private bool Abrir(DataRow e)
        {
            bool nuevo = e == null;
            FrmEdicion f = new FrmEdicion(nuevo ? "Nuevo empleado" : "Editar empleado");
            f.Texto("cedula", "Cédula", 10, e?["cedula_empl"], obligatorio: true, patron: @"^\d{10}$",
                    mensajePatron: "La cédula debe tener 10 dígitos.", soloLectura: !nuevo);
            f.Texto("nombre", "Nombre", 20, e?["nombre_empl"], obligatorio: true);
            f.Texto("apellido", "Apellido", 20, e?["apellido_empl"], obligatorio: true);
            f.Texto("telefono", "Teléfono", 15, e?["telefono_empl"], patron: @"^\d{7,15}$",
                    mensajePatron: "El teléfono solo puede tener números (7 a 15).");
            f.Texto("direccion", "Dirección", 50, e?["direccion_empl"]);
            f.Guardar = v => nuevo
                ? NEmpleado.Insertar(v.Texto("cedula"), v.Texto("nombre"), v.Texto("apellido"), v.Texto("telefono"), v.Texto("direccion"))
                : NEmpleado.Editar(v.Texto("cedula"), v.Texto("nombre"), v.Texto("apellido"), v.Texto("telefono"), v.Texto("direccion"));
            return f.ShowDialog(this) == DialogResult.OK;
        }
    }
}
