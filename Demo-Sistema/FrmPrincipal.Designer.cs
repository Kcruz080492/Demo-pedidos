namespace Demo_Sistema
{
    partial class FrmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            mnuPrincipal = new MenuStrip();
            sistemaToolStripMenuItem = new ToolStripMenuItem();
            mnuCerrarSesion = new ToolStripMenuItem();
            mnuSalir = new ToolStripMenuItem();
            catálogosToolStripMenuItem = new ToolStripMenuItem();
            mnuCategorias = new ToolStripMenuItem();
            mnuProductos = new ToolStripMenuItem();
            mnuClientes = new ToolStripMenuItem();
            procesosToolStripMenuItem = new ToolStripMenuItem();
            mnuPedidos = new ToolStripMenuItem();
            mnuCompras = new ToolStripMenuItem();
            reportesToolStripMenuItem = new ToolStripMenuItem();
            reporteDeProductosToolStripMenuItem = new ToolStripMenuItem();
            mnuComprobanteVenta = new ToolStripMenuItem();
            mnuPedidosPorFecha = new ToolStripMenuItem();
            mnuVentanas = new ToolStripMenuItem();
            mnuCascada = new ToolStripMenuItem();
            mnuHorizontal = new ToolStripMenuItem();
            mnuVertical = new ToolStripMenuItem();
            ayudaToolStripMenuItem = new ToolStripMenuItem();
            mnuAcercaDe = new ToolStripMenuItem();
            mnuSeguridad = new ToolStripMenuItem();
            mnuRoles = new ToolStripMenuItem();
            mnuUsuarios = new ToolStripMenuItem();
            tlsAccesosRapidos = new ToolStrip();
            btnCategoria = new ToolStripButton();
            btnProductos = new ToolStripButton();
            btnCerrarSesion = new ToolStripButton();
            stsEstado = new StatusStrip();
            lblEstado = new ToolStripStatusLabel();
            lblUsuario = new ToolStripStatusLabel();
            mnuPrincipal.SuspendLayout();
            tlsAccesosRapidos.SuspendLayout();
            stsEstado.SuspendLayout();
            SuspendLayout();
            // 
            // mnuPrincipal
            // 
            mnuPrincipal.ImageScalingSize = new Size(20, 20);
            mnuPrincipal.Items.AddRange(new ToolStripItem[] { sistemaToolStripMenuItem, catálogosToolStripMenuItem, procesosToolStripMenuItem, reportesToolStripMenuItem, mnuVentanas, ayudaToolStripMenuItem, mnuSeguridad });
            mnuPrincipal.Location = new Point(0, 0);
            mnuPrincipal.Name = "mnuPrincipal";
            mnuPrincipal.Size = new Size(894, 28);
            mnuPrincipal.TabIndex = 1;
            mnuPrincipal.Text = "menuStrip1";
            // 
            // sistemaToolStripMenuItem
            // 
            sistemaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuCerrarSesion, mnuSalir });
            sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            sistemaToolStripMenuItem.Size = new Size(75, 24);
            sistemaToolStripMenuItem.Text = "Sistema";
            // 
            // mnuCerrarSesion
            // 
            mnuCerrarSesion.Name = "mnuCerrarSesion";
            mnuCerrarSesion.Size = new Size(172, 26);
            mnuCerrarSesion.Text = "Cerra sesión";
            mnuCerrarSesion.Click += mnuCerrarSesion_Click;
            // 
            // mnuSalir
            // 
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Size = new Size(172, 26);
            mnuSalir.Text = "Salir";
            mnuSalir.Click += mnuSalir_Click;
            // 
            // catálogosToolStripMenuItem
            // 
            catálogosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuCategorias, mnuProductos, mnuClientes });
            catálogosToolStripMenuItem.Name = "catálogosToolStripMenuItem";
            catálogosToolStripMenuItem.Size = new Size(90, 24);
            catálogosToolStripMenuItem.Text = "Catálogos";
            // 
            // mnuCategorias
            // 
            mnuCategorias.Name = "mnuCategorias";
            mnuCategorias.Size = new Size(163, 26);
            mnuCategorias.Text = "Categorías";
            mnuCategorias.Click += mnuCategorias_Click;
            // 
            // mnuProductos
            // 
            mnuProductos.Name = "mnuProductos";
            mnuProductos.Size = new Size(163, 26);
            mnuProductos.Text = "Productos";
            mnuProductos.Click += mnuProductos_Click;
            // 
            // mnuClientes
            // 
            mnuClientes.Name = "mnuClientes";
            mnuClientes.Size = new Size(163, 26);
            mnuClientes.Text = "Personas";
            mnuClientes.Click += mnuClientes_Click;
            // 
            // procesosToolStripMenuItem
            // 
            procesosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuPedidos, mnuCompras });
            procesosToolStripMenuItem.Name = "procesosToolStripMenuItem";
            procesosToolStripMenuItem.Size = new Size(81, 24);
            procesosToolStripMenuItem.Text = "Procesos";
            // 
            // mnuPedidos
            // 
            mnuPedidos.Name = "mnuPedidos";
            mnuPedidos.Size = new Size(151, 26);
            mnuPedidos.Text = "Pedidos";
            mnuPedidos.Click += mnuPedidos_Click;
            // 
            // mnuCompras
            // 
            mnuCompras.Name = "mnuCompras";
            mnuCompras.Size = new Size(151, 26);
            mnuCompras.Text = "Compras";
            mnuCompras.Click += comprasToolStripMenuItem_Click;
            // 
            // reportesToolStripMenuItem
            // 
            reportesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { reporteDeProductosToolStripMenuItem, mnuComprobanteVenta, mnuPedidosPorFecha });
            reportesToolStripMenuItem.Name = "reportesToolStripMenuItem";
            reportesToolStripMenuItem.Size = new Size(82, 24);
            reportesToolStripMenuItem.Text = "Reportes";
            // 
            // reporteDeProductosToolStripMenuItem
            // 
            reporteDeProductosToolStripMenuItem.Name = "reporteDeProductosToolStripMenuItem";
            reporteDeProductosToolStripMenuItem.Size = new Size(237, 26);
            reporteDeProductosToolStripMenuItem.Text = "Reporte de productos";
            reporteDeProductosToolStripMenuItem.Click += reporteDeProductosToolStripMenuItem_Click;
            // 
            // mnuComprobanteVenta
            // 
            mnuComprobanteVenta.Name = "mnuComprobanteVenta";
            mnuComprobanteVenta.Size = new Size(237, 26);
            mnuComprobanteVenta.Text = "Comprobante pedido";
            mnuComprobanteVenta.Click += mnuComprobanteVenta_Click;
            // 
            // mnuPedidosPorFecha
            //
            mnuPedidosPorFecha.Name = "mnuPedidosPorFecha";
            mnuPedidosPorFecha.Size = new Size(237, 26);
            mnuPedidosPorFecha.Text = "Pedidos por rango de fechas";
            mnuPedidosPorFecha.Click += mnuPedidosPorFecha_Click;
            // mnuVentanas
            // 
            mnuVentanas.DropDownItems.AddRange(new ToolStripItem[] { mnuCascada, mnuHorizontal, mnuVertical });
            mnuVentanas.Name = "mnuVentanas";
            mnuVentanas.Size = new Size(82, 24);
            mnuVentanas.Text = "Ventanas";
            // 
            // mnuCascada
            // 
            mnuCascada.Name = "mnuCascada";
            mnuCascada.Size = new Size(162, 26);
            mnuCascada.Text = "Cascada";
            mnuCascada.Click += mnuCascada_Click;
            // 
            // mnuHorizontal
            // 
            mnuHorizontal.Name = "mnuHorizontal";
            mnuHorizontal.Size = new Size(162, 26);
            mnuHorizontal.Text = "Horizontal";
            mnuHorizontal.Click += mnuHorizontal_Click;
            // 
            // mnuVertical
            // 
            mnuVertical.Name = "mnuVertical";
            mnuVertical.Size = new Size(162, 26);
            mnuVertical.Text = "Vertical";
            mnuVertical.Click += mnuVertical_Click;
            // 
            // ayudaToolStripMenuItem
            // 
            ayudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuAcercaDe });
            ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            ayudaToolStripMenuItem.Size = new Size(65, 24);
            ayudaToolStripMenuItem.Text = "Ayuda";
            // 
            // mnuAcercaDe
            // 
            mnuAcercaDe.Name = "mnuAcercaDe";
            mnuAcercaDe.Size = new Size(158, 26);
            mnuAcercaDe.Text = "Acerca de";
            mnuAcercaDe.Click += mnuAcercaDe_Click;
            // 
            // mnuSeguridad
            // 
            mnuSeguridad.DropDownItems.AddRange(new ToolStripItem[] { mnuRoles, mnuUsuarios });
            mnuSeguridad.Name = "mnuSeguridad";
            mnuSeguridad.Size = new Size(91, 24);
            mnuSeguridad.Text = "Seguridad";
            // 
            // mnuRoles
            // 
            mnuRoles.Name = "mnuRoles";
            mnuRoles.Size = new Size(148, 26);
            mnuRoles.Text = "Roles";
            mnuRoles.Click += mnuRoles_Click;
            // 
            // mnuUsuarios
            // 
            mnuUsuarios.Name = "mnuUsuarios";
            mnuUsuarios.Size = new Size(148, 26);
            mnuUsuarios.Text = "Usuarios";
            mnuUsuarios.Click += mnuUsuarios_Click;
            // 
            // tlsAccesosRapidos
            // 
            tlsAccesosRapidos.ImageScalingSize = new Size(20, 20);
            tlsAccesosRapidos.Items.AddRange(new ToolStripItem[] { btnCategoria, btnProductos, btnCerrarSesion });
            tlsAccesosRapidos.Location = new Point(0, 28);
            tlsAccesosRapidos.Name = "tlsAccesosRapidos";
            tlsAccesosRapidos.Size = new Size(894, 27);
            tlsAccesosRapidos.TabIndex = 3;
            tlsAccesosRapidos.Text = "toolStrip1";
            // 
            // btnCategoria
            // 
            btnCategoria.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnCategoria.Image = (Image)resources.GetObject("btnCategoria.Image");
            btnCategoria.ImageTransparentColor = Color.Magenta;
            btnCategoria.Name = "btnCategoria";
            btnCategoria.Size = new Size(29, 24);
            btnCategoria.Text = "Categorías";
            btnCategoria.Click += btnCategoria_Click;
            // 
            // btnProductos
            // 
            btnProductos.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnProductos.Image = (Image)resources.GetObject("btnProductos.Image");
            btnProductos.ImageTransparentColor = Color.Magenta;
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(29, 24);
            btnProductos.Text = "Productos";
            btnProductos.Click += btnProductos_Click;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.DisplayStyle = ToolStripItemDisplayStyle.Image;
            btnCerrarSesion.Image = (Image)resources.GetObject("btnCerrarSesion.Image");
            btnCerrarSesion.ImageTransparentColor = Color.Magenta;
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(29, 24);
            btnCerrarSesion.Text = "Cerra sesión";
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // stsEstado
            // 
            stsEstado.ImageScalingSize = new Size(20, 20);
            stsEstado.Items.AddRange(new ToolStripItem[] { lblEstado, lblUsuario });
            stsEstado.Location = new Point(0, 547);
            stsEstado.Name = "stsEstado";
            stsEstado.Size = new Size(894, 26);
            stsEstado.TabIndex = 5;
            stsEstado.Text = "statusStrip1";
            // 
            // lblEstado
            // 
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(93, 20);
            lblEstado.Text = "Sistema listo";
            // 
            // lblUsuario
            // 
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(159, 20);
            lblUsuario.Text = "Usuario: administrador";
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(894, 573);
            Controls.Add(stsEstado);
            Controls.Add(tlsAccesosRapidos);
            Controls.Add(mnuPrincipal);
            IsMdiContainer = true;
            MainMenuStrip = mnuPrincipal;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ventana Principal";
            WindowState = FormWindowState.Maximized;
            mnuPrincipal.ResumeLayout(false);
            mnuPrincipal.PerformLayout();
            tlsAccesosRapidos.ResumeLayout(false);
            tlsAccesosRapidos.PerformLayout();
            stsEstado.ResumeLayout(false);
            stsEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mnuPrincipal;
        private ToolStripMenuItem sistemaToolStripMenuItem;
        private ToolStripMenuItem mnuCerrarSesion;
        private ToolStripMenuItem mnuSalir;
        private ToolStripMenuItem catálogosToolStripMenuItem;
        private ToolStripMenuItem mnuCategorias;
        private ToolStripMenuItem mnuProductos;
        private ToolStripMenuItem mnuClientes;
        private ToolStripMenuItem procesosToolStripMenuItem;
        private ToolStripMenuItem mnuPedidos;
        private ToolStripMenuItem reportesToolStripMenuItem;
        private ToolStripMenuItem reporteDeProductosToolStripMenuItem;
        private ToolStripMenuItem mnuComprobanteVenta;
        private ToolStripMenuItem mnuPedidosPorFecha;
        private ToolStripMenuItem ayudaToolStripMenuItem;
        private ToolStripMenuItem mnuAcercaDe;
        private ToolStrip tlsAccesosRapidos;
        private ToolStripButton btnCategoria;
        private ToolStripButton btnProductos;
        private ToolStripButton btnCerrarSesion;
        private StatusStrip stsEstado;
        private ToolStripStatusLabel lblEstado;
        private ToolStripStatusLabel lblUsuario;
        private ToolStripMenuItem mnuVentanas;
        private ToolStripMenuItem mnuCascada;
        private ToolStripMenuItem mnuHorizontal;
        private ToolStripMenuItem mnuVertical;
        private ToolStripMenuItem mnuSeguridad;
        private ToolStripMenuItem mnuRoles;
        private ToolStripMenuItem mnuUsuarios;
        private ToolStripMenuItem mnuCompras;
    }
}