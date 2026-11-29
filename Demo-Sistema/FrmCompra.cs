using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DemoSistema.Entidades;
using DemoSistema.Negocio;


namespace Demo_Sistema
{
    public partial class FrmCompra : Form
    {
        private readonly NPersona negocioPersona = new NPersona();
        private readonly NProducto negocioProducto = new NProducto();
        private readonly NCompra negocioCompra = new NCompra();
        private readonly BindingList<DetalleCompra> detalles = new();
        private readonly UsuarioSesion? sesionActual;

        public FrmCompra()
        {
            InitializeComponent();
        }
        public FrmCompra(UsuarioSesion sesion) : this()
        {
            sesionActual = sesion ?? throw new ArgumentNullException(nameof(sesion));
        }

        private void FrmCompra_Load(object sender, EventArgs e)
        {
            if (sesionActual == null)
            {
                MostrarAviso("Primero debe iniciar sesión.");
                Close();
                return;
            }

            lblUsuarioCompra.Text = sesionActual.Nombre;
            dgvDetalleCompra.AutoGenerateColumns = false;
            dgvDetalleCompra.DataSource = detalles;
            cboTipoComprobante.Items.AddRange(new[] { "Factura", "Ticket" });
            cboTipoComprobante.SelectedIndex = 0;

            try
            {
                DataView proveedores = negocioPersona.Listar().DefaultView;
                proveedores.RowFilter = "tipo_persona = 'Proveedor'";
                proveedores.Sort = "nombre ASC";
                cboProveedor.DisplayMember = "nombre";
                cboProveedor.ValueMember = "idpersona";
                cboProveedor.DataSource = proveedores;
                cboProveedor.SelectedIndex = -1;

                cboProducto.DisplayMember = "nombre";
                cboProducto.ValueMember = "idproducto";
                cboProducto.DataSource = negocioProducto.Listar();
                cboProducto.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MostrarAviso("No se pudieron cargar los catálogos. " + ex.Message);
                Close();
                return;
            }

            ActualizarTotales();
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            if (cboProducto.SelectedValue is not int idProducto)
            {
                MostrarAviso("Seleccione un producto.");
                return;
            }

            if (nudPrecioCompra.Value <= 0m)
            {
                MostrarAviso("Ingrese un precio de compra mayor que cero.");
                return;
            }

            if (detalles.Any(linea => linea.IdProducto == idProducto))
            {
                MostrarAviso("Quite la línea anterior para cambiar la cantidad.");
                return;
            }

            detalles.Add(new DetalleCompra
            {
                IdProducto = idProducto,
                NombreProducto = cboProducto.Text,
                Cantidad = (int)nudCantidad.Value,
                Precio = nudPrecioCompra.Value
            });

            cboProducto.SelectedIndex = -1;
            nudCantidad.Value = 1;
            nudPrecioCompra.Value = 0m;
            ActualizarTotales();

        }

        private void btnQuitarDetalle_Click(object sender, EventArgs e)
        {
            if (dgvDetalleCompra.SelectedRows.Count != 1 ||
    dgvDetalleCompra.SelectedRows[0].DataBoundItem
        is not DetalleCompra detalle)
            {
                MostrarAviso("Seleccione una fila del detalle.");
                return;
            }

            detalles.Remove(detalle);
            ActualizarTotales();
        }

        private void nudImpuesto_ValueChanged(object sender, EventArgs e)
        {
            ActualizarTotales();
        }

        private Compra LeerCompra()
        {
            return new Compra
            {
                IdProveedor = cboProveedor.SelectedValue is int id ? id : 0,
                TipoComprobante = cboTipoComprobante.Text,
                SerieComprobante = txtSerie.Text.Trim(),
                NumComprobante = txtNumero.Text.Trim(),
                Impuesto = nudImpuesto.Value,
                Detalles = detalles
            };
        }
        private void ActualizarTotales()
        {
            Compra compra = LeerCompra();
            lblSubtotal.Text = compra.Subtotal.ToString("N2");
            lblMontoImpuesto.Text = compra.MontoImpuesto.ToString("N2");
            lblTotal.Text = compra.Total.ToString("N2");
        }

        private void btnGuardarCompra_Click(object sender, EventArgs e)
        {
            if (sesionActual == null)
            {
                MostrarAviso("Primero debe iniciar sesión.");
                return;
            }

            btnGuardarCompra.Enabled = false;
            int idCompra;

            try
            {
                idCompra = negocioCompra.Registrar(LeerCompra(), sesionActual);
            }
            catch (Exception ex)
            {
                MostrarAviso("No se pudo confirmar el guardado. " + ex.Message);
                return;
            }
            finally
            {
                btnGuardarCompra.Enabled = true;
            }

            detalles.Clear();
            cboProveedor.SelectedIndex = -1;
            cboTipoComprobante.SelectedIndex = 0;
            txtSerie.Clear();
            txtNumero.Clear();
            nudImpuesto.Value = 0m;
            cboProducto.SelectedIndex = -1;
            nudCantidad.Value = 1;
            nudPrecioCompra.Value = 0m;
            ActualizarTotales();

            MessageBox.Show(this, $"Compra registrada. Número interno {idCompra}.",
                "Registro completado", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        private void MostrarAviso(string mensaje)
        {
            MessageBox.Show(this, mensaje, "Compras a proveedores",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

    }
}
