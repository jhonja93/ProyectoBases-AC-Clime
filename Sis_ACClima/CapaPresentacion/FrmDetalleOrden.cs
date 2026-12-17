using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Una orden de trabajo: datos generales, repuestos usados (descuentan
    /// stock), servicios aplicados, costo y saldo, y generación de la factura.
    /// </summary>
    public class FrmDetalleOrden : Form
    {
        private string idOrden;
        private decimal costo;

        // Datos de la orden
        private readonly ComboBox cbVehiculo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 420 };
        private readonly DateTimePicker dtIngreso = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 120 };
        private readonly DateTimePicker dtEntrega = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 120 };
        private readonly ComboBox cbEstado = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
        private readonly NumericUpDown numAdelanto = new NumericUpDown { DecimalPlaces = 2, Maximum = 1_000_000, Width = 120, ThousandsSeparator = true, TextAlign = HorizontalAlignment.Right };
        private readonly TextBox txtDescripcion = new TextBox { Multiline = true, MaxLength = 256, Width = 420, Height = 48 };
        private readonly Label lblOrden = new Label { AutoSize = true, Font = Ui.FuenteTitulo, ForeColor = Ui.ColorAcento };

        // Repuestos
        private readonly ComboBox cbRepuesto = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 380, FormattingEnabled = true };
        private readonly NumericUpDown numCantRepuesto = new NumericUpDown { Minimum = 1, Maximum = 1000, Value = 1, Width = 60 };
        private readonly DataGridView gRepuestos = Ui.CrearGrilla();

        // Servicios
        private readonly ComboBox cbServicio = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 300, FormattingEnabled = true };
        private readonly DateTimePicker dtServicio = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 110 };
        private readonly NumericUpDown numCantServicio = new NumericUpDown { Minimum = 1, Maximum = 100, Value = 1, Width = 60 };
        private readonly DataGridView gServicios = Ui.CrearGrilla();

        private readonly TabControl tabs = new TabControl { Dock = DockStyle.Fill };
        private readonly Label lblTotales = new Label { AutoSize = true, Font = new Font(Ui.Fuente.FontFamily, 10F, FontStyle.Bold), Margin = new Padding(8, 8, 24, 0) };
        private readonly Button btnFactura, btnCotizacion;

        public FrmDetalleOrden(string idOrden, string placa)
        {
            this.idOrden = idOrden;
            Text = Ui.Titulo + " - Orden de trabajo";
            Font = Ui.Fuente;
            BackColor = Ui.ColorFondo;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(900, 680);
            MinimumSize = new Size(820, 600);

            cbEstado.Items.AddRange(NOrdenTrabajo.Estados);
            cbEstado.SelectedIndex = 0;
            dtEntrega.Value = DateTime.Today.AddDays(1);

            // --- Cabecera ---
            TableLayoutPanel cab = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 4, Padding = new Padding(8) };
            cab.Controls.Add(lblOrden, 0, 0);
            cab.SetColumnSpan(lblOrden, 4);
            Fila(cab, 1, "Vehículo:", cbVehiculo, "Estado:", cbEstado);
            Fila(cab, 2, "Ingreso:", dtIngreso, "Entrega:", dtEntrega);
            Fila(cab, 3, "Descripción:", txtDescripcion, "Adelanto:", numAdelanto);
            Button btnGuardar = Ui.Boton("Guardar datos", (s, e) => GuardarCabecera(), 120);
            cab.Controls.Add(btnGuardar, 3, 4);

            // --- Repuestos ---
            FlowLayoutPanel barraR = Barra(new Label { Text = "Repuesto:", AutoSize = true, Margin = new Padding(0, 7, 0, 0) },
                cbRepuesto, new Label { Text = "Cantidad:", AutoSize = true, Margin = new Padding(8, 7, 0, 0) }, numCantRepuesto,
                Ui.Boton("Agregar", (s, e) => AgregarRepuesto(), 80),
                Ui.Boton("Quitar", (s, e) => QuitarRepuesto(), 80));
            tabs.TabPages.Add(Pestana("Repuestos", barraR, gRepuestos));

            // --- Servicios ---
            FlowLayoutPanel barraS = Barra(new Label { Text = "Servicio:", AutoSize = true, Margin = new Padding(0, 7, 0, 0) },
                cbServicio, dtServicio, new Label { Text = "Veces:", AutoSize = true, Margin = new Padding(8, 7, 0, 0) }, numCantServicio,
                Ui.Boton("Agregar", (s, e) => AgregarServicio(), 80),
                Ui.Boton("Quitar", (s, e) => QuitarServicio(), 80));
            tabs.TabPages.Add(Pestana("Servicios", barraS, gServicios));

            // --- Pie ---
            btnFactura = Ui.Boton("Generar factura", (s, e) => Facturar(false), 130);
            btnCotizacion = Ui.Boton("Cotización", (s, e) => Facturar(true), 100);
            FlowLayoutPanel pie = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, Padding = new Padding(8) };
            pie.Controls.AddRange(new Control[] { lblTotales, btnCotizacion, btnFactura, Ui.Boton("Cerrar", (s, e) => Close(), 90) });

            Panel centro = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 8, 0) };
            centro.Controls.Add(tabs);
            Controls.Add(centro);
            Controls.Add(pie);
            Controls.Add(cab);

            gRepuestos.DataBindingComplete += (s, e) => Ui.Columnas(gRepuestos, new Dictionary<string, string>
            {
                ["nombre"] = "Repuesto", ["marca"] = "Marca", ["cantidad"] = "Cantidad",
                ["precio_unitario"] = "Precio", ["importe"] = "Importe",
            }, "precio_unitario", "importe");
            gServicios.DataBindingComplete += (s, e) => Ui.Columnas(gServicios, new Dictionary<string, string>
            {
                ["descripcion_serv"] = "Servicio", ["fecha_serv"] = "Fecha", ["tecnico"] = "Técnico",
                ["cantidad_serv"] = "Veces", ["costo_serv"] = "Costo", ["importe"] = "Importe",
            }, "costo_serv", "importe");

            Load += (s, e) => Cargar(placa);
        }

        // --- Armado de la pantalla --------------------------------------

        private static void Fila(TableLayoutPanel t, int fila, string e1, Control c1, string e2, Control c2)
        {
            t.Controls.Add(new Label { Text = e1, AutoSize = true, Margin = new Padding(3, 8, 3, 3) }, 0, fila);
            t.Controls.Add(c1, 1, fila);
            t.Controls.Add(new Label { Text = e2, AutoSize = true, Margin = new Padding(16, 8, 3, 3) }, 2, fila);
            t.Controls.Add(c2, 3, fila);
        }

        private static FlowLayoutPanel Barra(params Control[] controles)
        {
            FlowLayoutPanel b = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(4, 6, 4, 0), WrapContents = false };
            b.Controls.AddRange(controles);
            return b;
        }

        private static TabPage Pestana(string titulo, Control barra, DataGridView grilla)
        {
            TabPage p = new TabPage(titulo) { BackColor = Ui.ColorFondo };
            grilla.Dock = DockStyle.Fill;
            p.Controls.Add(grilla);
            p.Controls.Add(barra);
            return p;
        }

        // --- Carga ------------------------------------------------------

        private void Cargar(string placa)
        {
            DataTable vehiculos = Ui.Verificar(NVehiculo.Mostrar());
            if (vehiculos == null) { Close(); return; }
            vehiculos.Columns.Add("texto", typeof(string), "placa_veh + '  ·  ' + marca_veh + ' ' + modelo_veh + '  ·  ' + cliente");
            cbVehiculo.DataSource = vehiculos;
            cbVehiculo.ValueMember = "placa_veh";
            cbVehiculo.DisplayMember = "texto";
            if (placa != null) cbVehiculo.SelectedValue = placa;

            DataTable servicios = Ui.Verificar(NServicio.Mostrar());
            if (servicios != null)
            {
                servicios.Columns.Add("texto", typeof(string), "descripcion_serv");
                cbServicio.DataSource = servicios;
                cbServicio.ValueMember = "id_servicio";
                cbServicio.DisplayMember = "texto";
                cbServicio.Format += (s, e) =>
                {
                    if (e.ListItem is DataRowView r) e.Value = r["descripcion_serv"] + "  ·  " + Ui.Dinero(r["costo_serv"]);
                };
            }

            if (idOrden != null) CargarOrden();
            else ActualizarEstado();
        }

        private void CargarRepuestos()
        {
            object seleccionado = cbRepuesto.SelectedValue;
            DataTable repuestos = Ui.Verificar(NRepuesto.Mostrar());
            if (repuestos == null) return;
            cbRepuesto.DataSource = repuestos;
            cbRepuesto.ValueMember = "id_repuesto";
            cbRepuesto.DisplayMember = "nombre";
            cbRepuesto.Format -= FormatoRepuesto;
            cbRepuesto.Format += FormatoRepuesto;
            if (seleccionado != null) cbRepuesto.SelectedValue = seleccionado;
        }

        private void FormatoRepuesto(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is DataRowView r)
                e.Value = $"{r["nombre"]} ({r["marca"]})  ·  {Ui.Dinero(r["precio_venta"])}  ·  stock {r["stock_actual"]}";
        }

        private void CargarOrden()
        {
            DataTable t = Ui.Verificar(NOrdenTrabajo.BuscarId(idOrden));
            if (t == null || t.Rows.Count == 0) { Ui.Error("No se encontró la orden " + idOrden); Close(); return; }
            DataRow o = t.Rows[0];
            cbVehiculo.SelectedValue = o["placa_veh1"];
            dtIngreso.Value = (DateTime)o["fecha_in"];
            dtEntrega.Value = (DateTime)o["fecha_out"];
            cbEstado.SelectedItem = o["estado"];
            numAdelanto.Value = (decimal)o["adelanto"];
            txtDescripcion.Text = Convert.ToString(o["descripcion"]);
            costo = (decimal)o["costo"];
            lblTotales.Text = $"Costo: {Ui.Dinero(costo)}    Adelanto: {Ui.Dinero(o["adelanto"])}    Saldo: {Ui.Dinero(o["saldo"])}";

            gRepuestos.DataSource = Ui.Verificar(NOrdenTrabajo.MostrarRepuestos(idOrden));
            gServicios.DataSource = Ui.Verificar(NOrdenTrabajo.MostrarServicios(idOrden));
            CargarRepuestos();
            ActualizarEstado();
        }

        /// <summary>Habilita lo que corresponde: una orden nueva solo tiene cabecera.</summary>
        private void ActualizarEstado()
        {
            bool existe = idOrden != null;
            lblOrden.Text = existe ? "Orden " + idOrden : "Nueva orden de trabajo";
            cbVehiculo.Enabled = !existe;
            dtIngreso.Enabled = !existe;
            cbEstado.Enabled = existe;
            tabs.Enabled = existe;
            btnFactura.Enabled = btnCotizacion.Enabled = existe;
            if (!existe) lblTotales.Text = "Guarde los datos para agregar repuestos y servicios.";
        }

        // --- Acciones ---------------------------------------------------

        private void GuardarCabecera()
        {
            string rpta;
            if (idOrden == null)
            {
                if (cbVehiculo.SelectedValue == null) { Ui.Error("Seleccione el vehículo."); return; }
                rpta = NOrdenTrabajo.Insertar((string)cbVehiculo.SelectedValue, dtIngreso.Value, dtEntrega.Value,
                                              txtDescripcion.Text, numAdelanto.Value, out string nueva);
                if (rpta == "OK") idOrden = nueva;
            }
            else
            {
                rpta = NOrdenTrabajo.Editar(idOrden, dtIngreso.Value, dtEntrega.Value, txtDescripcion.Text,
                                            numAdelanto.Value, costo, cbEstado.Text);
            }
            if (rpta != "OK") { Ui.Error(rpta); return; }
            Ui.Ok("Se guardó la orden " + idOrden + ".");
            CargarOrden();
        }

        private void Resultado(string rpta)
        {
            if (rpta != "OK") Ui.Error(rpta);
            CargarOrden();
        }

        private void AgregarRepuesto()
        {
            if (cbRepuesto.SelectedValue == null) { Ui.Error("Seleccione un repuesto."); return; }
            Resultado(NOrdenTrabajo.AgregarRepuesto(idOrden, (int)cbRepuesto.SelectedValue, (int)numCantRepuesto.Value));
            numCantRepuesto.Value = 1;
        }

        private void QuitarRepuesto()
        {
            DataRow r = Ui.FilaSeleccionada(gRepuestos);
            if (r == null) { Ui.Error("Seleccione el repuesto que desea quitar."); return; }
            if (Ui.Confirmar($"¿Quitar {r["nombre"]} de la orden? Las unidades vuelven al stock."))
                Resultado(NOrdenTrabajo.QuitarRepuesto(idOrden, (int)r["id_repuesto"]));
        }

        private void AgregarServicio()
        {
            if (cbServicio.SelectedValue == null) { Ui.Error("Seleccione un servicio."); return; }
            Resultado(NOrdenTrabajo.AgregarServicio(idOrden, (int)cbServicio.SelectedValue, dtServicio.Value, (int)numCantServicio.Value));
            numCantServicio.Value = 1;
        }

        private void QuitarServicio()
        {
            DataRow r = Ui.FilaSeleccionada(gServicios);
            if (r == null) { Ui.Error("Seleccione el servicio que desea quitar."); return; }
            if (Ui.Confirmar($"¿Quitar \"{r["descripcion_serv"]}\" de la orden?"))
                Resultado(NOrdenTrabajo.QuitarServicio(idOrden, (int)r["id_servicio"]));
        }

        private void Facturar(bool cotizacion)
        {
            string tipo = cotizacion ? "una cotización" : "la factura";
            if (!Ui.Confirmar($"¿Generar {tipo} de la orden {idOrden} por {Ui.Dinero(costo)} más IVA ({NFactura.PorcentajeIva} %)?"))
                return;
            string rpta = NFactura.Generar(idOrden, cotizacion, out string codigo);
            if (rpta != "OK") { Ui.Error(rpta); return; }
            using (FrmVerFactura f = new FrmVerFactura(codigo)) f.ShowDialog(this);
        }
    }
}
