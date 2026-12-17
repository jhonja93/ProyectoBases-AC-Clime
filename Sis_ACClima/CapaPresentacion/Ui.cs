using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CapaPresentacion
{
    /// <summary>Utilidades comunes de la interfaz: mensajes, grillas y formato.</summary>
    public static class Ui
    {
        public const string Titulo = "AC-Clima";
        public static readonly Font Fuente = new Font("Segoe UI", 9F);
        public static readonly Font FuenteTitulo = new Font("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Color ColorFondo = Color.FromArgb(245, 240, 230);
        public static readonly Color ColorAcento = Color.FromArgb(160, 120, 70);

        public static void Ok(string mensaje) =>
            MessageBox.Show(mensaje, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Error(string mensaje) =>
            MessageBox.Show(mensaje, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Confirmar(string pregunta) =>
            MessageBox.Show(pregunta, Titulo, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        /// <summary>Muestra el error de una consulta que devolvió null (falló la conexión o el procedimiento).</summary>
        public static DataTable Verificar(DataTable tabla)
        {
            if (tabla == null)
                Error("No se pudo consultar la base de datos. Revise la conexión.");
            return tabla;
        }

        public static string Dinero(object valor) =>
            valor == null || valor == DBNull.Value ? "" : Convert.ToDecimal(valor).ToString("C2", CultureInfo.CurrentCulture);

        /// <summary>Crea una grilla de solo lectura con el estilo de la aplicación.</summary>
        public static DataGridView CrearGrilla()
        {
            DataGridView g = new DataGridView
            {
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = Fuente,
            };
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = ColorAcento;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font(Fuente, FontStyle.Bold);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 247, 242);
            return g;
        }

        /// <summary>
        /// Aplica encabezados legibles. Las columnas que no aparecen en
        /// <paramref name="encabezados"/> se ocultan. Las de dinero se formatean.
        /// </summary>
        public static void Columnas(DataGridView g, IDictionary<string, string> encabezados, params string[] dinero)
        {
            foreach (DataGridViewColumn c in g.Columns)
            {
                if (encabezados.TryGetValue(c.DataPropertyName, out string texto))
                {
                    c.HeaderText = texto;
                    c.Visible = true;
                }
                else
                {
                    c.Visible = false;
                }
                if (dinero.Contains(c.DataPropertyName))
                {
                    c.DefaultCellStyle.Format = "C2";
                    c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "d";
            }
            // Orden de las columnas: el del diccionario. Se asigna aparte y en
            // orden, porque cambiar un DisplayIndex corre a las demás.
            int i = 0;
            foreach (string clave in encabezados.Keys)
                if (g.Columns.Contains(clave)) g.Columns[clave].DisplayIndex = i++;
        }

        public static DataRow FilaSeleccionada(DataGridView g)
        {
            if (g.CurrentRow?.DataBoundItem is DataRowView v) return v.Row;
            return null;
        }

        public static Button Boton(string texto, EventHandler click, int ancho = 100)
        {
            Button b = new Button { Text = texto, Width = ancho, Height = 30, Font = Fuente, UseVisualStyleBackColor = true };
            b.Click += click;
            return b;
        }

        /// <summary>Exporta las columnas visibles de una grilla a CSV (se abre bien en Excel).</summary>
        public static void ExportarCsv(DataGridView g, string nombreSugerido)
        {
            using (SaveFileDialog d = new SaveFileDialog
            {
                Filter = "CSV (*.csv)|*.csv",
                FileName = nombreSugerido + ".csv",
            })
            {
                if (d.ShowDialog() != DialogResult.OK) return;
                string sep = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
                var columnas = g.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible)
                                .OrderBy(c => c.DisplayIndex).ToList();
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(string.Join(sep, columnas.Select(c => Csv(c.HeaderText, sep))));
                foreach (DataGridViewRow r in g.Rows)
                    sb.AppendLine(string.Join(sep, columnas.Select(c => Csv(r.Cells[c.Index].FormattedValue?.ToString(), sep))));
                File.WriteAllText(d.FileName, sb.ToString(), new UTF8Encoding(true));
                Ok("Se exportó el archivo:\n" + d.FileName);
            }
        }

        private static string Csv(string valor, string sep)
        {
            valor ??= "";
            return valor.Contains(sep) || valor.Contains('"') || valor.Contains('\n')
                ? "\"" + valor.Replace("\"", "\"\"") + "\""
                : valor;
        }
    }
}
