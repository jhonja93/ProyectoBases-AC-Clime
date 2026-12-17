using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Reportes gerenciales. Reemplaza al ReportViewer de 2015 (que no existe
    /// en .NET 8): cada reporte es un procedimiento almacenado que se muestra
    /// en una grilla y se puede exportar a CSV para abrirlo en Excel.
    /// </summary>
    public class Reportes : Form
    {
        private readonly ComboBox cbReporte = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
        private readonly DateTimePicker dtDesde = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 110 };
        private readonly DateTimePicker dtHasta = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 110 };
        private readonly NumericUpDown numMinimo = new NumericUpDown { Maximum = 1000, Value = 5, Width = 60 };
        private readonly Label lblMinimo = new Label { Text = "Stock ≤", AutoSize = true, Margin = new Padding(12, 7, 0, 0) };
        private readonly Label lblResumen = new Label { AutoSize = true, Margin = new Padding(16, 8, 0, 0), Font = new Font(Ui.Fuente, FontStyle.Bold) };
        private readonly DataGridView grilla = Ui.CrearGrilla();

        private static readonly Dictionary<string, string> Encabezados = new Dictionary<string, string>
        {
            ["estado"] = "Estado", ["ordenes"] = "Órdenes", ["monto"] = "Monto", ["saldo_pendiente"] = "Saldo pendiente",
            ["nombre"] = "Repuesto", ["marca"] = "Marca", ["stock_actual"] = "Stock actual", ["stock_inicial"] = "Stock inicial",
            ["precio_venta"] = "Precio", ["mes"] = "Mes", ["facturas"] = "Facturas", ["subtotal"] = "Subtotal",
            ["iva"] = "IVA", ["total"] = "Total", ["servicio"] = "Servicio", ["veces"] = "Veces",
            ["cliente"] = "Cliente", ["telefono"] = "Teléfono",
        };
        private static readonly string[] Dinero = { "monto", "saldo_pendiente", "precio_venta", "subtotal", "iva", "total" };

        public Reportes()
        {
            Text = Ui.Titulo + " - Reportes";
            Font = Ui.Fuente;
            BackColor = Ui.ColorFondo;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(900, 560);

            cbReporte.Items.AddRange(NReporte.Disponibles);
            cbReporte.SelectedIndexChanged += (s, e) => { AjustarFiltros(); Generar(); };
            dtDesde.Value = new DateTime(DateTime.Today.Year, 1, 1);

            FlowLayoutPanel filtros = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(8, 10, 8, 0), WrapContents = false };
            filtros.Controls.AddRange(new Control[]
            {
                new Label { Text = "Reporte:", AutoSize = true, Margin = new Padding(0, 7, 4, 0) }, cbReporte,
                new Label { Text = "Desde:", AutoSize = true, Margin = new Padding(12, 7, 4, 0) }, dtDesde,
                new Label { Text = "Hasta:", AutoSize = true, Margin = new Padding(8, 7, 4, 0) }, dtHasta,
                lblMinimo, numMinimo,
                Ui.Boton("Generar", (s, e) => Generar(), 80),
                Ui.Boton("Exportar CSV", (s, e) => Ui.ExportarCsv(grilla, cbReporte.Text), 100),
            });

            FlowLayoutPanel pie = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 36 };
            pie.Controls.Add(lblResumen);

            grilla.Dock = DockStyle.Fill;
            grilla.DataBindingComplete += (s, e) => Ui.Columnas(grilla, Encabezados, Dinero);
            Panel centro = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 8, 0) };
            centro.Controls.Add(grilla);
            Controls.Add(centro);
            Controls.Add(pie);
            Controls.Add(filtros);

            Load += (s, e) => cbReporte.SelectedIndex = 0;
        }

        private void AjustarFiltros()
        {
            bool fechas = NReporte.UsaFechas(cbReporte.Text);
            dtDesde.Enabled = dtHasta.Enabled = fechas;
            lblMinimo.Visible = numMinimo.Visible = cbReporte.Text == "Repuestos con stock bajo";
        }

        private void Generar()
        {
            DataTable datos;
            try
            {
                datos = NReporte.Generar(cbReporte.Text, dtDesde.Value, dtHasta.Value, (int)numMinimo.Value);
            }
            catch (ArgumentException ex)
            {
                Ui.Error(ex.Message);
                return;
            }
            grilla.DataSource = Ui.Verificar(datos);
            if (datos == null) return;

            // Resumen: cantidad de filas y la suma de la columna de dinero principal.
            string columna = new[] { "total", "monto" }.FirstOrDefault(datos.Columns.Contains);
            decimal suma = columna == null ? 0 : datos.AsEnumerable().Sum(r => r.IsNull(columna) ? 0 : Convert.ToDecimal(r[columna]));
            lblResumen.Text = $"{datos.Rows.Count} filas" + (columna != null ? $"    ·    {Encabezados[columna]}: {Ui.Dinero(suma)}" : "");
        }
    }
}
