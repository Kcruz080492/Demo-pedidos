using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DemoSistema.Entidades;
using DemoSistema.Negocio;


namespace Demo_Sistema
{
    public partial class FrmPedido : Form
    {
        private readonly NPedido negocioPedido = new NPedido();
        private readonly NProducto negocioProducto = new NProducto();
        private readonly BindingList<DetallePedido> detalles = new();
        private readonly int idUsuario;

        public FrmPedido()
        {
            InitializeComponent();
        }

        public FrmPedido(int idUsuario) : this()
        {
            this.idUsuario = idUsuario;
        }

        private void FrmPedido_Load(object sender, EventArgs e)
        {
            btnGuardar.Enabled = false;
            btnAgregarProducto.Enabled = false;
            if (idUsuario <= 0)
            {
                Avisar("Abra el formulario desde una sesión activa.");
                return;
            }

            dgvDetalle.AutoGenerateColumns = false;
            dgvDetalle.DefaultCellStyle.FormatProvider =
                CultureInfo.GetCultureInfo("en-US");
            dgvDetalle.DataSource = detalles;
            cboTipoComprobante.Items.AddRange(new object[] { "Factura", "Ticket" });
            cboTipoComprobante.SelectedIndex = 0;

            try
            {
                cboCliente.DisplayMember = "nombre";
                cboCliente.ValueMember = "idpersona";
                cboCliente.DataSource = negocioPedido.ListarClientes();
                cboCliente.SelectedIndex = -1;
                CargarProductos();
                btnGuardar.Enabled = true;
            }
            catch (DbException)
            {
                Avisar("No se pudo cargar el catálogo. " +
                    "Revise la conexión y vuelva a abrir.");
            }

            MostrarTotales();
        }

        private void CargarProductos()
        {
            cboProducto.DisplayMember = "nombre";
            cboProducto.ValueMember = "idproducto";
            cboProducto.DataSource = negocioProducto.Listar();
            cboProducto.SelectedIndex = -1;
            btnAgregarProducto.Enabled = cboProducto.Items.Count > 0;
            MostrarProducto();
        }

        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarProducto();
        }

        private void MostrarProducto()
        {
            if (cboProducto.SelectedItem is DataRowView fila)
            {
                txtStockDisponible.Text = Convert.ToInt32(fila["stock"]).ToString();
                txtPrecioVenta.Text = Dinero(Convert.ToDecimal(fila["precio_venta"]));
                return;
            }

            txtStockDisponible.Clear();
            txtPrecioVenta.Clear();
        }
        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (cboProducto.SelectedItem is not DataRowView fila)
            {
                Avisar("Seleccione un producto.");
                return;
            }

            int idProducto = Convert.ToInt32(fila["idproducto"]);
            int cantidad = decimal.ToInt32(nudCantidad.Value);
            int stock = Convert.ToInt32(fila["stock"]);
            decimal precio = Convert.ToDecimal(fila["precio_venta"]);
            decimal descuento = nudDescuento.Value;

            if (detalles.Any(linea => linea.IdProducto == idProducto))
            {
                Avisar("Quite la línea existente para cambiar la cantidad.");
                return;
            }

            if (cantidad > stock)
            {
                Avisar($"El stock mostrado para este producto es de {stock} unidades.");
                return;
            }

            if (precio <= 0 || descuento > cantidad * precio)
            {
                Avisar("Revise el precio de venta y el descuento de la línea.");
                return;
            }

            detalles.Add(new DetallePedido
            {
                IdProducto = idProducto,
                Producto = Convert.ToString(fila["nombre"]) ?? string.Empty,
                Cantidad = cantidad,
                Precio = precio,
                Descuento = descuento
            });
            MostrarTotales();
        }

        private void btnQuitarProducto_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow?.DataBoundItem is DetallePedido linea)
            {
                detalles.Remove(linea);
                MostrarTotales();
            }
        }

        private void nudImpuesto_ValueChanged(object sender, EventArgs e)
        {
            MostrarTotales();
        }
        private void MostrarTotales()
        {
            Pedido pedido = CrearPedido();
            txtSubtotal.Text = Dinero(pedido.Subtotal);
            txtTotal.Text = Dinero(pedido.Total);

        }

        private Pedido CrearPedido()
        {
            Pedido pedido = new Pedido
            {
                IdCliente = cboCliente.SelectedValue is int idCliente ? idCliente : 0,
                IdUsuario = idUsuario,
                TipoComprobante = cboTipoComprobante.Text,
                SerieComprobante = string.IsNullOrWhiteSpace(txtSerie.Text)
                    ? null : txtSerie.Text.Trim(),
                NumComprobante = txtNumero.Text.Trim(),
                ImpuestoPorcentaje = nudImpuesto.Value
            };
        pedido.Detalles.AddRange(detalles);
            return pedido;
        }

        private static string Dinero(decimal valor)
        {
            return valor.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
        }


        private void btnGuardarCompra_Click(object sender, EventArgs e)
        {
            int idPedido;
            try
            {
                idPedido = negocioPedido.Registrar(CrearPedido());
            }
            catch (InvalidOperationException ex)
            {
                Avisar(ex.Message);
                return;
            }
            catch (DbException)
            {
                Avisar("No se confirmó el guardado. Consulte el comprobante " +
                    "en SQL Server antes de volver a intentarlo.");
                return;
            }

            LimpiarPedido();
            MessageBox.Show(this, $"Pedido guardado. Número interno {idPedido}.",
                "Pedidos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            try
            {
                CargarProductos();
            }
            catch (DbException)
            {
                btnAgregarProducto.Enabled = false;
                Avisar("El pedido se guardó. " +
                    "Vuelva a abrir para actualizar el catálogo.");
            }

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarPedido();
        }

        private void LimpiarPedido()
        {
            detalles.Clear();
            cboCliente.SelectedIndex = -1;
            cboProducto.SelectedIndex = -1;
            cboTipoComprobante.SelectedIndex =
                cboTipoComprobante.Items.Count > 0 ? 0 : -1;
            txtSerie.Clear();
            txtNumero.Clear();
            nudCantidad.Value = 1;
            nudDescuento.Value = 0;
            nudImpuesto.Value = 0;
            MostrarTotales();
        }
        private void Avisar(string mensaje)
        {
            MessageBox.Show(this, mensaje, "Pedidos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
