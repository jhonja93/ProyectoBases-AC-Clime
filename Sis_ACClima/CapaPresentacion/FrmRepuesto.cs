using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>Inventario de repuestos. El stock actual baja al usarlos en órdenes.</summary>
    public class FrmRepuesto : FrmCatalogo
    {
        public FrmRepuesto() : base("Repuestos", "Nombre", "Marca") { }

        protected override DataTable Mostrar() => NRepuesto.Mostrar();

        protected override DataTable Buscar(string criterio, string texto) =>
            criterio == "Marca" ? NRepuesto.BuscarMarca(texto) : NRepuesto.BuscarNombre(texto);

        protected override void ConfigurarColumnas(DataGridView g) => Ui.Columnas(g, new Dictionary<string, string>
        {
            ["nombre"] = "Repuesto", ["marca"] = "Marca", ["descripcion"] = "Descripción",
            ["precio_venta"] = "Precio", ["stock_inicial"] = "Stock inicial", ["stock_actual"] = "Stock actual",
        }, "precio_venta");

        protected override bool Nuevo() => Abrir(null);
        protected override bool Editar(DataRow fila) => Abrir(fila);
        protected override string Eliminar(DataRow fila) => NRepuesto.Eliminar((int)fila["id_repuesto"]);
        protected override string Describir(DataRow fila) => "el repuesto " + fila["nombre"];

        private bool Abrir(DataRow r)
        {
            bool nuevo = r == null;
            FrmEdicion f = new FrmEdicion(nuevo ? "Nuevo repuesto" : "Editar repuesto");
            f.Texto("nombre", "Nombre", 25, r?["nombre"], obligatorio: true);
            f.Texto("marca", "Marca", 15, r?["marca"]);
            f.Texto("descripcion", "Descripción", 256, r?["descripcion"], multilinea: true);
            f.Numero("precio", "Precio de venta", r?["precio_venta"], decimales: 2, maximo: 100_000);
            NumericUpDown inicial = f.Numero("inicial", "Stock inicial", r?["stock_inicial"], maximo: 100_000);
            NumericUpDown actual = f.Numero("actual", "Stock actual", r?["stock_actual"], maximo: 100_000);
            if (nuevo) inicial.ValueChanged += (s, e) => actual.Value = inicial.Value;   // al crear, empiezan iguales
            f.Regla("precio", v => v.Decimal("precio") <= 0 ? "El precio debe ser mayor que cero." : null);
            f.Guardar = v => nuevo
                ? NRepuesto.Insertar(v.Texto("nombre"), v.Texto("marca"), v.Texto("descripcion"),
                                     (float)v.Decimal("precio"), v.Entero("inicial"), v.Entero("actual"))
                : NRepuesto.Editar((int)r["id_repuesto"], v.Texto("nombre"), v.Texto("marca"), v.Texto("descripcion"),
                                   (float)v.Decimal("precio"), v.Entero("inicial"), v.Entero("actual"));
            return f.ShowDialog(this) == DialogResult.OK;
        }
    }
}
