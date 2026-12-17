using System;
using System.Drawing;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>Menú principal: un botón por módulo y el estado de la conexión.</summary>
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();

            Agregar("Clientes", Properties.Resources.clientes1, () => new FrmCliente());
            Agregar("Vehículos", Properties.Resources.vehiculo, () => new FrmVehiculo());
            Agregar("Órdenes de trabajo", Properties.Resources.ordenTrabajo, () => new FrmOrdenTrabajo());
            Agregar("Repuestos", Properties.Resources.repuestos, () => new FrmRepuesto());
            Agregar("Servicios", Properties.Resources.icono_llena_formulario, () => new FrmServicio());
            Agregar("Proveedores", Properties.Resources.clients2, () => new FrmProveedor());
            Agregar("Empleados", Properties.Resources.trabajador, () => new FrmEmpleado());
            Agregar("Facturas", Properties.Resources.factura12, () => new FrmFactura());
            Agregar("Reportes", Properties.Resources.reporte, () => new Reportes());
        }

        private void Agregar(string texto, Image imagen, Func<Form> crear)
        {
            Button b = new Button
            {
                Text = texto,
                Image = new Bitmap(imagen, new Size(72, 72 * imagen.Height / imagen.Width)),
                TextImageRelation = TextImageRelation.ImageAboveText,
                TextAlign = ContentAlignment.BottomCenter,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Dock = DockStyle.Fill,
                Margin = new Padding(8),
                Cursor = Cursors.Hand,
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(200, 180, 150);
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 244, 232);
            b.Click += (s, e) =>
            {
                using (Form f = crear())
                {
                    Hide();
                    f.ShowDialog();
                    Show();
                }
            };
            grilla.Controls.Add(b);
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            string error = new Class1().estadoConexion();
            if (error == "")
            {
                lblconexion.Text = "● Conectado a la base de datos";
                lblconexion.ForeColor = Color.DarkGreen;
                return;
            }

            lblconexion.Text = "● Sin conexión";
            lblconexion.ForeColor = Color.Firebrick;
            MessageBox.Show(
                "No se pudo establecer conexión con la base de datos.\n\n" + error +
                "\n\nRevise la cadena de conexión en appsettings.json (o la variable AC_CLIMA_CONEXION) " +
                "y que la base se haya creado con database\\crear_base.ps1.",
                "Conexión con la base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            grilla.Enabled = false;
        }
    }
}
