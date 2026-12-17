using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>Catálogo de vehículos. Desde aquí se puede abrir una orden de trabajo.</summary>
    public class FrmVehiculo : FrmCatalogo
    {
        /// <summary>Placa ecuatoriana: 3 letras y 3 o 4 números, con o sin guion.</summary>
        public const string PatronPlaca = @"^[A-Z]{3}-?\d{3,4}$";

        public FrmVehiculo() : base("Vehículos", "Placa", "Cliente", "Chasis")
        {
            panelBotones.Controls.Add(Ui.Boton("Nueva orden", (s, e) => ConFila(NuevaOrden), 110));
        }

        protected override DataTable Mostrar() => NVehiculo.Mostrar();

        protected override DataTable Buscar(string criterio, string texto) => criterio switch
        {
            "Cliente" => NVehiculo.BuscarCliente(texto),
            "Chasis" => NVehiculo.BuscarChasis(texto),
            _ => NVehiculo.BuscarPlaca(texto.ToUpperInvariant()),
        };

        protected override void ConfigurarColumnas(DataGridView g) => Ui.Columnas(g, new Dictionary<string, string>
        {
            ["placa_veh"] = "Placa", ["marca_veh"] = "Marca", ["modelo_veh"] = "Modelo",
            ["num_chasis"] = "Chasis", ["cliente"] = "Cliente",
        });

        protected override bool Nuevo() => Abrir(null);
        protected override bool Editar(DataRow fila) => Abrir(fila);
        protected override string Eliminar(DataRow fila) => NVehiculo.Eliminar((string)fila["placa_veh"]);
        protected override string Describir(DataRow fila) => "el vehículo " + fila["placa_veh"];

        public static DataTable Clientes()
        {
            DataTable t = NCliente.Mostrar();
            t?.Columns.Add("nombre_completo", typeof(string), "apellido_cli + ' ' + nombre_cli + ' (' + numero_documento + ')'");
            if (t != null) t.DefaultView.Sort = "nombre_completo";
            return t?.DefaultView.ToTable();
        }

        private bool Abrir(DataRow v)
        {
            bool nuevo = v == null;
            DataTable clientes = Ui.Verificar(Clientes());
            if (clientes == null) return false;

            FrmEdicion f = new FrmEdicion(nuevo ? "Nuevo vehículo" : "Editar vehículo");
            TextBox placa = f.Texto("placa", "Placa", 8, v?["placa_veh"], obligatorio: true, patron: PatronPlaca,
                                    mensajePatron: "Placa no válida (ej. GBA-1234).", soloLectura: !nuevo);
            placa.CharacterCasing = CharacterCasing.Upper;
            f.Texto("marca", "Marca", 10, v?["marca_veh"], obligatorio: true);
            f.Texto("modelo", "Modelo", 10, v?["modelo_veh"], obligatorio: true);
            TextBox chasis = f.Texto("chasis", "Chasis (VIN)", 17, v?["num_chasis"], patron: @"^[A-HJ-NPR-Z0-9]{17}$",
                                     mensajePatron: "El chasis (VIN) tiene 17 letras y números.");
            chasis.CharacterCasing = CharacterCasing.Upper;
            f.Lista("cliente", "Dueño", clientes, "id_cliente", "nombre_completo", v?["idCliente1"]);
            f.Guardar = d => nuevo
                ? NVehiculo.Insertar(d.Texto("placa"), d.Texto("chasis"), d.Texto("marca"), d.Texto("modelo"), (int)d.Valor("cliente"))
                : NVehiculo.Editar(d.Texto("placa"), d.Texto("chasis"), d.Texto("marca"), d.Texto("modelo"), (int)d.Valor("cliente"));
            return f.ShowDialog(this) == DialogResult.OK;
        }

        private void NuevaOrden(DataRow v)
        {
            using (FrmDetalleOrden f = new FrmDetalleOrden(null, (string)v["placa_veh"]))
                f.ShowDialog(this);
        }
    }
}
