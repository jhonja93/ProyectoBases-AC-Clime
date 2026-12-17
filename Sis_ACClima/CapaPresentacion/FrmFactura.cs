using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>Facturas y cotizaciones emitidas.</summary>
    public class FrmFactura : FrmCatalogo
    {
        public FrmFactura() : base("Facturas y cotizaciones", "Cliente", "Código")
        {
            btnNuevo.Text = "Generar";
            btnEditar.Text = "Ver / Imprimir";
            btnEditar.Width = 110;
            btnEliminar.Text = "Anular";
        }

        protected override DataTable Mostrar() => NFactura.Mostrar();

        protected override DataTable Buscar(string criterio, string texto) =>
            criterio == "Código" ? NFactura.BuscarCodigo(texto.ToUpperInvariant()) : NFactura.BuscarCliente(texto);

        protected override void ConfigurarColumnas(DataGridView g) => Ui.Columnas(g, new Dictionary<string, string>
        {
            ["codigo"] = "Código", ["tipo"] = "Tipo", ["fecha_emision"] = "Fecha", ["id_orden"] = "Orden",
            ["placa"] = "Placa", ["cliente"] = "Cliente", ["subtotal"] = "Subtotal", ["iva"] = "IVA", ["total"] = "Total",
        }, "subtotal", "iva", "total");

        protected override bool Nuevo()
        {
            DataTable ordenes = Ui.Verificar(NOrdenTrabajo.Mostrar());
            if (ordenes == null) return false;
            ordenes.Columns.Add("texto", typeof(string), "id_ordenTrabajo + '  ·  ' + placa_veh1 + '  ·  ' + cliente + '  ·  ' + estado");

            string codigo = null;
            FrmEdicion f = new FrmEdicion("Generar factura");
            f.Lista("orden", "Orden de trabajo", ordenes, "id_ordenTrabajo", "texto");
            f.Opciones("tipo", "Tipo", new[] { "Factura", "Cotización" });
            f.Guardar = v => NFactura.Generar((string)v.Valor("orden"), v.Texto("tipo") == "Cotización", out codigo);
            if (f.ShowDialog(this) != DialogResult.OK) return false;
            using (FrmVerFactura ver = new FrmVerFactura(codigo)) ver.ShowDialog(this);
            return true;
        }

        protected override bool Editar(DataRow fila)
        {
            using (FrmVerFactura f = new FrmVerFactura((string)fila["codigo"])) f.ShowDialog(this);
            return false;
        }

        protected override string Eliminar(DataRow fila) => NFactura.Eliminar((string)fila["codigo"]);
        protected override string Describir(DataRow fila) => "la " + fila["tipo"].ToString().ToLower() + " " + fila["codigo"];
    }
}
