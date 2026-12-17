using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>Listado de órdenes de trabajo. Nuevo/Editar abren el detalle de la orden.</summary>
    public class FrmOrdenTrabajo : FrmCatalogo
    {
        public FrmOrdenTrabajo() : base("Órdenes de trabajo", "Placa", "Estado")
        {
            btnEditar.Text = "Abrir";
            txtBuscar.Visible = false;
            ComboBox cbEstado = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220, Visible = false };
            cbEstado.Items.AddRange(NOrdenTrabajo.Estados);
            cbEstado.SelectedIndex = 0;
            txtBuscar.Parent.Controls.Add(cbEstado);
            txtBuscar.Parent.Controls.SetChildIndex(cbEstado, txtBuscar.Parent.Controls.GetChildIndex(txtBuscar) + 1);

            // Buscar por estado usa una lista en lugar de texto libre.
            cbCriterio.SelectedIndexChanged += (s, e) =>
            {
                bool porEstado = cbCriterio.Text == "Estado";
                cbEstado.Visible = porEstado;
                txtBuscar.Visible = !porEstado;
                txtBuscar.Text = porEstado ? cbEstado.Text : "";
            };
            cbEstado.SelectedIndexChanged += (s, e) => { txtBuscar.Text = cbEstado.Text; Refrescar(); };
            txtBuscar.Visible = true;
        }

        protected override DataTable Mostrar() => NOrdenTrabajo.Mostrar();

        protected override DataTable Buscar(string criterio, string texto) =>
            criterio == "Estado" ? NOrdenTrabajo.BuscarEstado(texto) : NOrdenTrabajo.BuscarPlaca(texto.ToUpperInvariant());

        protected override void ConfigurarColumnas(DataGridView g) => Ui.Columnas(g, new Dictionary<string, string>
        {
            ["id_ordenTrabajo"] = "Orden", ["estado"] = "Estado", ["fecha_in"] = "Ingreso", ["fecha_out"] = "Entrega",
            ["placa_veh1"] = "Placa", ["cliente"] = "Cliente", ["descripcion"] = "Descripción",
            ["costo"] = "Costo", ["saldo"] = "Saldo",
        }, "costo", "saldo");

        protected override bool Nuevo()
        {
            using (FrmDetalleOrden f = new FrmDetalleOrden(null, null)) f.ShowDialog(this);
            return true;
        }

        protected override bool Editar(DataRow fila)
        {
            using (FrmDetalleOrden f = new FrmDetalleOrden((string)fila["id_ordenTrabajo"], null)) f.ShowDialog(this);
            return true;
        }

        protected override string Eliminar(DataRow fila) => NOrdenTrabajo.Eliminar((string)fila["id_ordenTrabajo"]);

        protected override string Describir(DataRow fila) =>
            "la orden " + fila["id_ordenTrabajo"] + " (los repuestos vuelven al stock y se borran sus facturas)";
    }
}
