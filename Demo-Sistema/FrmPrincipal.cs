using System;
using System.Windows.Forms;
using DemoSistema.Entidades;
using DemoSistema.Negocio;

namespace Demo_Sistema
{
    public partial class FrmPrincipal : Form
    {
        // Guarda la identidad del usuario que inició sesión.
        private UsuarioSesion? sesionActual;
        // =====================================================
        // CONSTRUCTORES
        // =====================================================

        public FrmPrincipal()
        {
            InitializeComponent();

            mnuSeguridad.Enabled = false;
            mnuRoles.Enabled = false;
            mnuUsuarios.Enabled = false;
        }

        public FrmPrincipal(UsuarioSesion sesion) : this()
        {
            sesionActual = sesion ??
                throw new ArgumentNullException(nameof(sesion));

            lblUsuario.Text =
                $"Usuario: {sesion.Nombre} | Rol: {sesion.Rol}";

            AplicarPermisos();
        }

        // =====================================================
        // COMPROBACIÓN DE SESIÓN
        // =====================================================

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (sesionActual == null)
            {
                MessageBox.Show(
                    "Primero debe iniciar sesión.",
                    "Sesión requerida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
            }
        }

        // =====================================================
        // CONTROL DE ACCESO SEGÚN EL ROL
        // =====================================================

        private void AplicarPermisos()
        {
            bool permitido = sesionActual != null &&
                PermisosAcceso.PuedeAdministrarSeguridad(
                    sesionActual);

            mnuSeguridad.Enabled = permitido;
            mnuRoles.Enabled = permitido;
            mnuUsuarios.Enabled = permitido;
        }

        private bool PuedeAbrir(Form formulario)
        {
            if (sesionActual == null)
                return false;

            bool esSeguridad =
                formulario is FrmRol ||
                formulario is FrmUsuario;

            if (!esSeguridad)
                return true;

            return PermisosAcceso.PuedeAdministrarSeguridad(
                sesionActual);
        }

        // =====================================================
        // APERTURA DE FORMULARIOS HIJOS
        // Comprueba permisos y evita ventanas duplicadas.
        // =====================================================

        private void AbrirFormulario(Form formulario)
        {
            if (!PuedeAbrir(formulario))
            {
                formulario.Dispose();

                MessageBox.Show(
                    "Su rol no permite abrir esta opción.",
                    "Acceso restringido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            foreach (Form formularioAbierto in this.MdiChildren)
            {
                if (formularioAbierto.GetType() ==
                    formulario.GetType())
                {
                    formularioAbierto.Activate();
                    formulario.Dispose();
                    return;
                }
            }

            formulario.MdiParent = this;
            formulario.Show();
        }

        // =====================================================
        // MENÚ CATÁLOGOS
        // =====================================================

        private void mnuCategorias_Click(
            object sender, EventArgs e)
        {
            AbrirFormulario(new FrmCategoria());

            lblEstado.Text =
                "Formulario de categoría abierto";
        }

        private void mnuProductos_Click(
            object sender, EventArgs e)
        {
            AbrirFormulario(new FrmProducto());

            lblEstado.Text =
                "Formulario de productos abierto";
        }

        private void mnuClientes_Click(
            object sender, EventArgs e)
        {
            AbrirFormulario(new FrmPersona());

            lblEstado.Text =
                "Formulario de personas abierto";
        }

        // =====================================================
        // MENÚ SEGURIDAD
        // =====================================================

        private void mnuRoles_Click(
            object sender, EventArgs e)
        {
            AbrirFormulario(new FrmRol());
        }

        private void mnuUsuarios_Click(
            object sender, EventArgs e)
        {
            AbrirFormulario(new FrmUsuario());
        }

        // =====================================================
        // ORGANIZACIÓN DE VENTANAS MDI
        // =====================================================

        private void mnuCascada_Click(
            object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void mnuHorizontal_Click(
            object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void mnuVertical_Click(
            object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        // =====================================================
        // BOTONES DEL TOOLSTRIP
        // Reutilizan los eventos de los menús.
        // =====================================================

        private void btnCategoria_Click(
            object sender, EventArgs e)
        {
            mnuCategorias.PerformClick();
        }

        private void btnProductos_Click(
            object sender, EventArgs e)
        {
            mnuProductos.PerformClick();
        }

        private void btnCerrarSesion_Click(
            object sender, EventArgs e)
        {
            mnuCerrarSesion.PerformClick();
        }

        // =====================================================
        // CERRAR SESIÓN
        // Regresa al formulario de ingreso.
        // =====================================================

        private void mnuCerrarSesion_Click(
            object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea cerrar la sesión actual?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.OK;
            }
        }

        // =====================================================
        // SALIR DEL SISTEMA
        // FrmLogin recibe Abort y finaliza la aplicación.
        // =====================================================

        private void mnuSalir_Click(
            object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea salir completamente del sistema?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Abort;
            }
        }

        // =====================================================
        // MENÚ AYUDA
        // =====================================================

        private void mnuAcercaDe_Click(
            object sender, EventArgs e)
        {
            MessageBox.Show(
                "Sistema de Gestión de Pedidos Versión 1.0",
                "Acerca de",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void comprasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (sesionActual == null)
            {
                MessageBox.Show("Primero debe iniciar sesión.", "Sesión requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AbrirFormulario(new FrmCompra(sesionActual));

        }

        private void mnuPedidos_Click(object sender, EventArgs e)
        {
            if (sesionActual == null)
            {
                MessageBox.Show("Primero debe iniciar sesión.", "Sesión requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AbrirFormulario(new FrmPedido(sesionActual.IdUsuario));

        }

        private void reporteDeProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmReporteProductos());
        }

        private void mnuComprobanteVenta_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmComprobanteVenta());
        }

        private void mnuPedidosPorFecha_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmConsultaPedidosFechas());
        }
    }
}