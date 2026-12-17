using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    /// <summary>
    /// Catálogo de clientes. El alta y la edición usan el formulario original
    /// del proyecto (FrmMantenimientoCliente), que también administra los
    /// vehículos del cliente.
    /// </summary>
    public class FrmCliente : FrmCatalogo
    {
        public FrmCliente() : base("Clientes", "Apellido", "Nombre", "Documento") { }

        protected override DataTable Mostrar() => NCliente.Mostrar();

        protected override DataTable Buscar(string criterio, string texto) => criterio switch
        {
            "Nombre" => NCliente.BuscarNombre(texto),
            "Documento" => NCliente.BuscarNumeroDocumento(texto),
            _ => NCliente.BuscarApellido(texto),
        };

        protected override void ConfigurarColumnas(DataGridView g) => Ui.Columnas(g, new Dictionary<string, string>
        {
            ["apellido_cli"] = "Apellido", ["nombre_cli"] = "Nombre", ["tipo_documento"] = "Documento",
            ["numero_documento"] = "Número", ["tipo_cli"] = "Tipo", ["telefono_cli"] = "Teléfono",
            ["correo_cli"] = "Correo", ["direccion_cli"] = "Dirección",
        });

        protected override bool Nuevo()
        {
            using (FrmMantenimientoCliente f = new FrmMantenimientoCliente()) f.ShowDialog(this);
            return true;
        }

        protected override bool Editar(DataRow c)
        {
            Hashtable datos = new Hashtable
            {
                ["id"] = Convert.ToString(c["id_cliente"]),
                ["nombre"] = Convert.ToString(c["nombre_cli"]),
                ["apellido"] = Convert.ToString(c["apellido_cli"]),
                ["tipoDocumento"] = Convert.ToString(c["tipo_documento"]),
                ["numeroDocumento"] = Convert.ToString(c["numero_documento"]),
                ["tipoCliente"] = Convert.ToString(c["tipo_cli"]),
                ["correo"] = Convert.ToString(c["correo_cli"]),
                ["telefono"] = Convert.ToString(c["telefono_cli"]),
                ["direccion"] = Convert.ToString(c["direccion_cli"]),
            };
            using (FrmMantenimientoCliente f = new FrmMantenimientoCliente(datos)) f.ShowDialog(this);
            return true;
        }

        protected override string Eliminar(DataRow c) => NCliente.Eliminar((int)c["id_cliente"]);
        protected override string Describir(DataRow c) => "al cliente " + c["nombre_cli"] + " " + c["apellido_cli"];
    }
}
