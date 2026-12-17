using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CapaPresentacion
{
    /// <summary>
    /// Diálogo de alta y edición armado por campos. Ejemplo:
    /// <code>
    /// var f = new FrmEdicion("Nuevo proveedor");
    /// f.Texto("nombre", "Nombre", 15, obligatorio: true);
    /// f.Guardar = v => NProveedor.Insertar(v.Texto("nombre"), ...);
    /// f.ShowDialog();
    /// </code>
    /// Si Guardar devuelve "OK" el diálogo se cierra con DialogResult.OK;
    /// si no, muestra el error y sigue abierto.
    /// </summary>
    public class FrmEdicion : Form
    {
        private readonly TableLayoutPanel tabla = new TableLayoutPanel
        {
            Dock = DockStyle.Top, ColumnCount = 2, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(16, 16, 16, 8)
        };
        private readonly Dictionary<string, Control> campos = new Dictionary<string, Control>();
        private readonly List<Func<string>> validaciones = new List<Func<string>>();
        private readonly ErrorProvider errores = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };

        /// <summary>Acción de guardar: recibe el diálogo y devuelve "OK" o el mensaje de error.</summary>
        public Func<FrmEdicion, string> Guardar { get; set; }

        public FrmEdicion(string titulo)
        {
            Text = Ui.Titulo + " - " + titulo;
            Font = Ui.Fuente;
            BackColor = Ui.ColorFondo;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            errores.ContainerControl = this;

            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300));

            Button guardar = Ui.Boton("Guardar", (s, e) => AlGuardar());
            Button cancelar = Ui.Boton("Cancelar", (s, e) => { DialogResult = DialogResult.Cancel; Close(); });
            FlowLayoutPanel botones = new FlowLayoutPanel
            {
                Dock = DockStyle.Top, FlowDirection = FlowDirection.RightToLeft, Height = 50, Padding = new Padding(16, 4, 16, 8)
            };
            botones.Controls.Add(cancelar);
            botones.Controls.Add(guardar);
            AcceptButton = guardar;
            CancelButton = cancelar;

            // Con Dock = Top, el último agregado queda arriba.
            Controls.Add(botones);
            Controls.Add(tabla);
            Load += (s, e) => ClientSize = new Size(tabla.PreferredSize.Width, tabla.PreferredSize.Height + botones.Height);
        }

        private T Agregar<T>(string clave, string etiqueta, T control) where T : Control
        {
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(3, 4, 20, 4);
            tabla.Controls.Add(new Label { Text = etiqueta + ":", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 8, 4) });
            tabla.Controls.Add(control);
            campos[clave] = control;
            return control;
        }

        private void Validar(Control c, Func<string> regla)
        {
            validaciones.Add(() =>
            {
                string error = regla();
                errores.SetError(c, error ?? "");
                return error;
            });
        }

        // --- Tipos de campo ---------------------------------------------

        public TextBox Texto(string clave, string etiqueta, int largo, object valor = null,
                             bool obligatorio = false, string patron = null, string mensajePatron = null,
                             bool soloLectura = false, bool multilinea = false)
        {
            TextBox t = Agregar(clave, etiqueta, new TextBox
            {
                MaxLength = largo, Text = Convert.ToString(valor ?? ""), ReadOnly = soloLectura,
                Multiline = multilinea, Height = multilinea ? 60 : 23, ScrollBars = multilinea ? ScrollBars.Vertical : ScrollBars.None
            });
            Validar(t, () =>
            {
                string v = t.Text.Trim();
                if (obligatorio && v == "") return etiqueta + " es obligatorio.";
                if (patron != null && v != "" && !Regex.IsMatch(v, patron)) return mensajePatron ?? etiqueta + " no es válido.";
                return null;
            });
            return t;
        }

        public NumericUpDown Numero(string clave, string etiqueta, object valor = null, int decimales = 0,
                                    decimal minimo = 0, decimal maximo = 1_000_000)
        {
            NumericUpDown n = Agregar(clave, etiqueta, new NumericUpDown
            {
                DecimalPlaces = decimales, Minimum = minimo, Maximum = maximo, ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right, Increment = decimales > 0 ? 1 : 1
            });
            if (valor != null && valor != DBNull.Value) n.Value = Math.Max(minimo, Math.Min(maximo, Convert.ToDecimal(valor)));
            return n;
        }

        /// <summary>Lista desplegable con opciones fijas.</summary>
        public ComboBox Opciones(string clave, string etiqueta, string[] opciones, object valor = null)
        {
            ComboBox c = Agregar(clave, etiqueta, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
            c.Items.AddRange(opciones);
            c.SelectedItem = valor != null && Array.IndexOf(opciones, Convert.ToString(valor)) >= 0 ? Convert.ToString(valor) : opciones[0];
            return c;
        }

        /// <summary>Lista desplegable cargada desde una consulta (ej. clientes, técnicos).</summary>
        public ComboBox Lista(string clave, string etiqueta, DataTable datos, string columnaValor,
                              string columnaTexto, object valor = null)
        {
            ComboBox c = Agregar(clave, etiqueta, new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList, DataSource = datos,
                ValueMember = columnaValor, DisplayMember = columnaTexto
            });
            Shown += (s, e) => { if (valor != null) c.SelectedValue = valor; else if (c.Items.Count > 0) c.SelectedIndex = 0; };
            Validar(c, () => c.SelectedValue == null ? "Seleccione " + etiqueta.ToLower() + "." : null);
            return c;
        }

        public DateTimePicker Fecha(string clave, string etiqueta, object valor = null)
        {
            DateTimePicker d = Agregar(clave, etiqueta, new DateTimePicker { Format = DateTimePickerFormat.Short });
            if (valor != null && valor != DBNull.Value) d.Value = Convert.ToDateTime(valor);
            return d;
        }

        /// <summary>Agrega una regla que involucra varios campos.</summary>
        public void Regla(string clave, Func<FrmEdicion, string> regla)
        {
            Validar(campos[clave], () => regla(this));
        }

        // --- Lectura de valores -----------------------------------------

        public string Texto(string clave) => campos[clave] switch
        {
            TextBox t => t.Text.Trim(),
            ComboBox c when c.DataSource == null => c.Text,
            Control c => c.Text,
        };

        public decimal Decimal(string clave) => ((NumericUpDown)campos[clave]).Value;
        public int Entero(string clave) => (int)((NumericUpDown)campos[clave]).Value;
        public DateTime FechaDe(string clave) => ((DateTimePicker)campos[clave]).Value.Date;
        public object Valor(string clave) => ((ComboBox)campos[clave]).SelectedValue;

        private void AlGuardar()
        {
            bool valido = true;
            foreach (Func<string> v in validaciones)
                if (v() != null) valido = false;
            if (!valido) return;

            string rpta = Guardar?.Invoke(this) ?? "OK";
            if (rpta == "OK")
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                Ui.Error(rpta);
            }
        }
    }
}
