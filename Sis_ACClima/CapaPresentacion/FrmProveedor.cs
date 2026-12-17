using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>Catálogo de proveedores de repuestos.</summary>
    public class FrmProveedor : FrmCatalogo
    {
        public FrmProveedor() : base("Proveedores", "Nombre", "Responsable") { }

        protected override DataTable Mostrar() => NProveedor.Mostrar();

        protected override DataTable Buscar(string criterio, string texto) =>
            criterio == "Responsable" ? NProveedor.BuscarResponsable(texto) : NProveedor.BuscarNombre(texto);

        protected override void ConfigurarColumnas(DataGridView g) => Ui.Columnas(g, new Dictionary<string, string>
        {
            ["nombre_prov"] = "Proveedor", ["responsable"] = "Responsable",
            ["telefono_prov"] = "Teléfono", ["direccion_prov"] = "Dirección",
        });

        protected override bool Nuevo() => Abrir(null);
        protected override bool Editar(DataRow fila) => Abrir(fila);
        protected override string Eliminar(DataRow fila) => NProveedor.Eliminar((int)fila["id_proveedor"]);
        protected override string Describir(DataRow fila) => "al proveedor " + fila["nombre_prov"];

        private bool Abrir(DataRow p)
        {
            FrmEdicion f = new FrmEdicion(p == null ? "Nuevo proveedor" : "Editar proveedor");
            f.Texto("nombre", "Nombre", 15, p?["nombre_prov"], obligatorio: true);
            f.Texto("responsable", "Responsable", 25, p?["responsable"], obligatorio: true);
            f.Texto("telefono", "Teléfono", 12, p?["telefono_prov"], patron: @"^\d{7,12}$",
                    mensajePatron: "El teléfono solo puede tener números (7 a 12).");
            f.Texto("direccion", "Dirección", 50, p?["direccion_prov"]);
            f.Guardar = v => p == null
                ? NProveedor.Insertar(v.Texto("nombre"), v.Texto("responsable"), v.Texto("direccion"), v.Texto("telefono"))
                : NProveedor.Editar((int)p["id_proveedor"], v.Texto("nombre"), v.Texto("responsable"), v.Texto("direccion"), v.Texto("telefono"));
            return f.ShowDialog(this) == DialogResult.OK;
        }
    }
}
