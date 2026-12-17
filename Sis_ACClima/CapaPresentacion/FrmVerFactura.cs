using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>Muestra una factura o cotización y permite imprimirla.</summary>
    public class FrmVerFactura : Form
    {
        private readonly DataRow cabecera;
        private readonly DataTable lineas;

        public FrmVerFactura(string codigo)
        {
            Text = Ui.Titulo + " - " + codigo;
            Font = Ui.Fuente;
            BackColor = Color.White;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(720, 560);

            DataTable t = Ui.Verificar(NFactura.BuscarCodigo(codigo));
            lineas = Ui.Verificar(NFactura.Detalle(codigo));
            if (t == null || t.Rows.Count == 0 || lineas == null)
            {
                Load += (s, e) => Close();
                return;
            }
            cabecera = t.Rows[0];

            Label titulo = new Label
            {
                Dock = DockStyle.Top, Height = 40, Font = Ui.FuenteTitulo, ForeColor = Ui.ColorAcento,
                Text = $"{cabecera["tipo"]} {codigo}", Padding = new Padding(12, 10, 0, 0)
            };
            Label datos = new Label
            {
                Dock = DockStyle.Top, Height = 64, Padding = new Padding(12, 0, 0, 0),
                Text = $"Fecha: {(DateTime)cabecera["fecha_emision"]:d}        Orden: {cabecera["id_orden"]}        Placa: {cabecera["placa"]}\n" +
                       $"Cliente: {cabecera["cliente"]}        Documento: {cabecera["numero_documento"]}"
            };

            DataGridView g = Ui.CrearGrilla();
            g.Dock = DockStyle.Fill;
            g.DataSource = lineas;
            g.DataBindingComplete += (s, e) =>
            {
                Ui.Columnas(g, new Dictionary<string, string>
                {
                    ["tipo"] = "Tipo", ["descripcion"] = "Descripción", ["cantidad"] = "Cant.",
                    ["precio"] = "Precio", ["importe"] = "Importe",
                }, "precio", "importe");
                g.Columns["descripcion"].FillWeight = 300;
                g.Columns["cantidad"].FillWeight = 50;
            };

            Label totales = new Label
            {
                Dock = DockStyle.Right, Width = 260, TextAlign = ContentAlignment.MiddleRight,
                Font = new Font(Ui.Fuente.FontFamily, 10F, FontStyle.Bold), Padding = new Padding(0, 0, 12, 0),
                Text = $"Subtotal: {Ui.Dinero(cabecera["subtotal"])}\nIVA {NFactura.PorcentajeIva} %: {Ui.Dinero(cabecera["iva"])}\nTotal: {Ui.Dinero(cabecera["total"])}"
            };
            FlowLayoutPanel botones = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8, 24, 0, 0) };
            botones.Controls.Add(Ui.Boton("Imprimir", (s, e) => Imprimir()));
            botones.Controls.Add(Ui.Boton("Cerrar", (s, e) => Close()));
            Panel pie = new Panel { Dock = DockStyle.Bottom, Height = 80 };
            pie.Controls.Add(botones);
            pie.Controls.Add(totales);

            Panel centro = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 12, 0) };
            centro.Controls.Add(g);
            Controls.Add(centro);
            Controls.Add(pie);
            Controls.Add(datos);
            Controls.Add(titulo);
        }

        private void Imprimir()
        {
            using (PrintDocument doc = new PrintDocument { DocumentName = cabecera["tipo"] + " " + cabecera["codigo"] })
            using (PrintPreviewDialog vista = new PrintPreviewDialog { Document = doc, Width = 900, Height = 700 })
            {
                doc.PrintPage += Dibujar;
                vista.ShowDialog(this);
            }
        }

        /// <summary>Dibuja la factura en una página. (Pocas líneas: un taller rara vez usa más de una página.)</summary>
        private void Dibujar(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float x = e.MarginBounds.Left, y = e.MarginBounds.Top, ancho = e.MarginBounds.Width;
            using Font titulo = new Font("Segoe UI", 18, FontStyle.Bold);
            using Font negrita = new Font("Segoe UI", 10, FontStyle.Bold);
            using Font normal = new Font("Segoe UI", 10);
            StringFormat derecha = new StringFormat { Alignment = StringAlignment.Far };

            g.DrawString("AC-Clima · Taller de aire acondicionado automotriz", negrita, Brushes.DimGray, x, y);
            y += 28;
            g.DrawString($"{cabecera["tipo"]} {cabecera["codigo"]}", titulo, Brushes.Black, x, y);
            y += 44;
            g.DrawString($"Fecha: {(DateTime)cabecera["fecha_emision"]:d}     Orden: {cabecera["id_orden"]}     Placa: {cabecera["placa"]}", normal, Brushes.Black, x, y);
            y += 20;
            g.DrawString($"Cliente: {cabecera["cliente"]}     Documento: {cabecera["numero_documento"]}", normal, Brushes.Black, x, y);
            y += 36;

            float[] col = { x, x + ancho * 0.12f, x + ancho * 0.62f, x + ancho * 0.80f, x + ancho };
            void Linea(Font f, string tipo, string desc, string cant, string precio, string importe)
            {
                g.DrawString(tipo, f, Brushes.Black, col[0], y);
                g.DrawString(desc, f, Brushes.Black, new RectangleF(col[1], y, col[2] - col[1] - 8, 20));
                g.DrawString(cant, f, Brushes.Black, col[2] - 30, y);
                g.DrawString(precio, f, Brushes.Black, new RectangleF(col[2], y, col[3] - col[2], 20), derecha);
                g.DrawString(importe, f, Brushes.Black, new RectangleF(col[3], y, col[4] - col[3], 20), derecha);
                y += 22;
            }
            Linea(negrita, "Tipo", "Descripción", "Cant.", "Precio", "Importe");
            g.DrawLine(Pens.Gray, x, y, x + ancho, y);
            y += 4;
            foreach (DataRow r in lineas.Rows)
                Linea(normal, (string)r["tipo"], (string)r["descripcion"], r["cantidad"].ToString(),
                      Ui.Dinero(r["precio"]), Ui.Dinero(r["importe"]));
            g.DrawLine(Pens.Gray, x, y, x + ancho, y);
            y += 10;

            RectangleF etiquetas = new RectangleF(col[2], y, col[3] - col[2], 20);
            RectangleF valores = new RectangleF(col[3], y, col[4] - col[3], 20);
            foreach (var (etiqueta, valor, fuente) in new[]
            {
                ("Subtotal", cabecera["subtotal"], normal),
                ($"IVA {NFactura.PorcentajeIva} %", cabecera["iva"], normal),
                ("Total", cabecera["total"], negrita),
            })
            {
                g.DrawString(etiqueta, fuente, Brushes.Black, etiquetas, derecha);
                g.DrawString(Ui.Dinero(valor), fuente, Brushes.Black, valores, derecha);
                etiquetas.Y += 22;
                valores.Y += 22;
            }
        }
    }
}
