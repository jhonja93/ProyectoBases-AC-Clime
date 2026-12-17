using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    /// <summary>
    /// Formulario base de los catálogos (empleados, proveedores, servicios,
    /// vehículos, órdenes, facturas): búsqueda por criterio, grilla y botones
    /// Nuevo / Editar / Eliminar. Cada catálogo solo define sus consultas y
    /// qué hacer con una fila.
    /// </summary>
    public abstract class FrmCatalogo : Form
    {
        protected readonly ComboBox cbCriterio = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
        protected readonly TextBox txtBuscar = new TextBox { Width = 220 };
        protected readonly DataGridView grilla = Ui.CrearGrilla();
        protected readonly Label lblTotal = new Label { AutoSize = true, ForeColor = Color.DimGray };
        protected readonly FlowLayoutPanel panelBotones = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(8), FlowDirection = FlowDirection.LeftToRight
        };
        protected Button btnNuevo, btnEditar, btnEliminar;

        protected FrmCatalogo(string titulo, params string[] criterios)
        {
            Text = Ui.Titulo + " - " + titulo;
            Font = Ui.Fuente;
            BackColor = Ui.ColorFondo;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(960, 580);
            MinimumSize = new Size(720, 420);

            Label lblTitulo = new Label { Text = titulo, Font = Ui.FuenteTitulo, ForeColor = Ui.ColorAcento, AutoSize = true, Margin = new Padding(0, 4, 24, 0) };
            cbCriterio.Items.AddRange(criterios);
            if (criterios.Length > 0) cbCriterio.SelectedIndex = 0;
            Button btnBuscar = Ui.Boton("Buscar", (s, e) => Refrescar(), 80);
            Button btnTodos = Ui.Boton("Ver todos", (s, e) => { txtBuscar.Clear(); Refrescar(); }, 90);
            txtBuscar.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Refrescar(); } };

            FlowLayoutPanel arriba = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8, 10, 8, 0), WrapContents = false };
            arriba.Controls.Add(lblTitulo);
            if (criterios.Length > 0)
            {
                arriba.Controls.Add(new Label { Text = "Buscar por:", AutoSize = true, Margin = new Padding(0, 7, 4, 0) });
                arriba.Controls.Add(cbCriterio);
                arriba.Controls.Add(txtBuscar);
                arriba.Controls.Add(btnBuscar);
            }
            arriba.Controls.Add(btnTodos);

            btnNuevo = Ui.Boton("Nuevo", (s, e) => { if (Nuevo()) Refrescar(); });
            btnEditar = Ui.Boton("Editar", (s, e) => ConFila(f => { if (Editar(f)) Refrescar(); }));
            btnEliminar = Ui.Boton("Eliminar", (s, e) => ConFila(EliminarConfirmando));
            panelBotones.Controls.AddRange(new Control[] { btnNuevo, btnEditar, btnEliminar });
            lblTotal.Margin = new Padding(16, 8, 0, 0);

            grilla.Dock = DockStyle.Fill;
            grilla.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) btnEditar.PerformClick(); };
            grilla.DataBindingComplete += (s, e) => ConfigurarColumnas(grilla);

            Panel centro = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8, 0, 8, 0) };
            centro.Controls.Add(grilla);
            Controls.Add(centro);
            Controls.Add(panelBotones);
            Controls.Add(arriba);

            Load += (s, e) => { panelBotones.Controls.Add(lblTotal); Refrescar(); };
        }

        /// <summary>Consulta todo el catálogo.</summary>
        protected abstract DataTable Mostrar();

        /// <summary>Consulta según el criterio elegido.</summary>
        protected abstract DataTable Buscar(string criterio, string texto);

        /// <summary>Encabezados y formato de las columnas.</summary>
        protected abstract void ConfigurarColumnas(DataGridView g);

        /// <summary>Abre el alta. Devuelve true si hubo cambios.</summary>
        protected abstract bool Nuevo();

        /// <summary>Abre la edición de una fila. Devuelve true si hubo cambios.</summary>
        protected abstract bool Editar(DataRow fila);

        /// <summary>Elimina una fila. Devuelve "OK" o el error.</summary>
        protected abstract string Eliminar(DataRow fila);

        /// <summary>Texto con el que se identifica la fila al confirmar la eliminación.</summary>
        protected abstract string Describir(DataRow fila);

        protected void Refrescar()
        {
            string texto = txtBuscar.Text.Trim();
            DataTable datos = texto == "" ? Mostrar() : Buscar(cbCriterio.Text, texto);
            grilla.DataSource = Ui.Verificar(datos);
            lblTotal.Text = "Total de registros: " + (datos?.Rows.Count ?? 0);
        }

        protected void ConFila(Action<DataRow> accion)
        {
            DataRow fila = Ui.FilaSeleccionada(grilla);
            if (fila == null) { Ui.Error("Seleccione un registro de la lista."); return; }
            accion(fila);
        }

        private void EliminarConfirmando(DataRow fila)
        {
            if (!Ui.Confirmar("¿Eliminar " + Describir(fila) + "?")) return;
            string rpta = Eliminar(fila);
            if (rpta == "OK") { Ui.Ok("Se eliminó el registro."); Refrescar(); }
            else Ui.Error(rpta);
        }
    }
}
