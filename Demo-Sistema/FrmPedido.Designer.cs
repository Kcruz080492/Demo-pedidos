namespace Demo_Sistema
{
    partial class FrmPedido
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            btnQuitarProducto = new Button();
            btnAgregarProducto = new Button();
            nudCantidad = new NumericUpDown();
            cboProducto = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            groupBox2 = new GroupBox();
            txtPrecioVenta = new TextBox();
            btnCancelar = new Button();
            txtSubtotal = new TextBox();
            txtTotal = new TextBox();
            label12 = new Label();
            btnGuardar = new Button();
            label10 = new Label();
            nudImpuesto = new NumericUpDown();
            label11 = new Label();
            txtStockDisponible = new TextBox();
            label13 = new Label();
            nudDescuento = new NumericUpDown();
            label5 = new Label();
            dgvDetalle = new DataGridView();
            groupBox1 = new GroupBox();
            cboTipoComprobante = new ComboBox();
            txtNumero = new TextBox();
            txtSerie = new TextBox();
            cboCliente = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            lblTitulo = new Label();
            colProducto = new DataGridViewTextBoxColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            colDescuento = new DataGridViewTextBoxColumn();
            colImporte = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudImpuesto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDescuento).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnQuitarProducto
            // 
            btnQuitarProducto.Font = new Font("Segoe UI", 9F);
            btnQuitarProducto.Location = new Point(1240, 89);
            btnQuitarProducto.Name = "btnQuitarProducto";
            btnQuitarProducto.Size = new Size(154, 37);
            btnQuitarProducto.TabIndex = 10;
            btnQuitarProducto.Text = "Quitar producto";
            btnQuitarProducto.UseVisualStyleBackColor = true;
            btnQuitarProducto.Click += btnQuitarProducto_Click;
            // 
            // btnAgregarProducto
            // 
            btnAgregarProducto.Font = new Font("Segoe UI", 9F);
            btnAgregarProducto.Location = new Point(1069, 89);
            btnAgregarProducto.Name = "btnAgregarProducto";
            btnAgregarProducto.Size = new Size(154, 37);
            btnAgregarProducto.TabIndex = 9;
            btnAgregarProducto.Text = "Agregar producto";
            btnAgregarProducto.UseVisualStyleBackColor = true;
            btnAgregarProducto.Click += btnAgregarProducto_Click;
            // 
            // nudCantidad
            // 
            nudCantidad.Font = new Font("Segoe UI", 9F);
            nudCantidad.Location = new Point(809, 93);
            nudCantidad.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(80, 27);
            nudCantidad.TabIndex = 7;
            nudCantidad.TextAlign = HorizontalAlignment.Right;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cboProducto
            // 
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducto.Font = new Font("Segoe UI", 9F);
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(17, 94);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(393, 28);
            cboProducto.TabIndex = 6;
            cboProducto.SelectedIndexChanged += cboProducto_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(643, 56);
            label6.Name = "label6";
            label6.Size = new Size(116, 20);
            label6.TabIndex = 5;
            label6.Text = "Precio de venta";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(809, 56);
            label7.Name = "label7";
            label7.Size = new Size(71, 20);
            label7.TabIndex = 4;
            label7.Text = "Cantidad";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 56);
            label8.Name = "label8";
            label8.Size = new Size(73, 20);
            label8.TabIndex = 3;
            label8.Text = "Producto";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtPrecioVenta);
            groupBox2.Controls.Add(btnCancelar);
            groupBox2.Controls.Add(txtSubtotal);
            groupBox2.Controls.Add(txtTotal);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(btnGuardar);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(nudImpuesto);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(txtStockDisponible);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(nudDescuento);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(dgvDetalle);
            groupBox2.Controls.Add(btnQuitarProducto);
            groupBox2.Controls.Add(btnAgregarProducto);
            groupBox2.Controls.Add(nudCantidad);
            groupBox2.Controls.Add(cboProducto);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(6, 236);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1422, 520);
            groupBox2.TabIndex = 51;
            groupBox2.TabStop = false;
            groupBox2.Text = "Productos";
            // 
            // txtPrecioVenta
            // 
            txtPrecioVenta.Location = new Point(643, 93);
            txtPrecioVenta.Name = "txtPrecioVenta";
            txtPrecioVenta.ReadOnly = true;
            txtPrecioVenta.Size = new Size(125, 27);
            txtPrecioVenta.TabIndex = 68;
            txtPrecioVenta.TabStop = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = SystemColors.ButtonFace;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.ForeColor = SystemColors.ActiveCaptionText;
            btnCancelar.Location = new Point(1080, 474);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(154, 40);
            btnCancelar.TabIndex = 67;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(1269, 355);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.Size = new Size(125, 27);
            txtSubtotal.TabIndex = 66;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(1269, 432);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(125, 27);
            txtTotal.TabIndex = 65;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(1208, 439);
            label12.Name = "label12";
            label12.Size = new Size(44, 20);
            label12.TabIndex = 64;
            label12.Text = "Total";
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.HotTrack;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = SystemColors.ButtonHighlight;
            btnGuardar.Location = new Point(1240, 474);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(154, 40);
            btnGuardar.TabIndex = 60;
            btnGuardar.Text = "Guardar pedido";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardarCompra_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(1184, 362);
            label10.Name = "label10";
            label10.Size = new Size(68, 20);
            label10.TabIndex = 63;
            label10.Text = "Subtotal";
            // 
            // nudImpuesto
            // 
            nudImpuesto.DecimalPlaces = 2;
            nudImpuesto.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudImpuesto.Location = new Point(1269, 396);
            nudImpuesto.Maximum = new decimal(new int[] { 9999, 0, 0, 131072 });
            nudImpuesto.Name = "nudImpuesto";
            nudImpuesto.Size = new Size(125, 27);
            nudImpuesto.TabIndex = 61;
            nudImpuesto.TextAlign = HorizontalAlignment.Right;
            nudImpuesto.ValueChanged += nudImpuesto_ValueChanged;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(1159, 398);
            label11.Name = "label11";
            label11.Size = new Size(93, 20);
            label11.TabIndex = 62;
            label11.Text = "Impuesto %";
            // 
            // txtStockDisponible
            // 
            txtStockDisponible.Location = new Point(474, 93);
            txtStockDisponible.Name = "txtStockDisponible";
            txtStockDisponible.ReadOnly = true;
            txtStockDisponible.Size = new Size(125, 27);
            txtStockDisponible.TabIndex = 15;
            txtStockDisponible.TabStop = false;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(474, 56);
            label13.Name = "label13";
            label13.Size = new Size(123, 20);
            label13.TabIndex = 14;
            label13.Text = "Stock disponible";
            // 
            // nudDescuento
            // 
            nudDescuento.DecimalPlaces = 2;
            nudDescuento.Font = new Font("Segoe UI", 9F);
            nudDescuento.Location = new Point(921, 94);
            nudDescuento.Maximum = new decimal(new int[] { 1215752191, 23, 0, 131072 });
            nudDescuento.Name = "nudDescuento";
            nudDescuento.Size = new Size(80, 27);
            nudDescuento.TabIndex = 13;
            nudDescuento.TextAlign = HorizontalAlignment.Right;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(917, 56);
            label5.Name = "label5";
            label5.Size = new Size(83, 20);
            label5.TabIndex = 12;
            label5.Text = "Descuento";
            // 
            // dgvDetalle
            // 
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalle.Columns.AddRange(new DataGridViewColumn[] { colProducto, colCantidad, colPrecio, colDescuento, colImporte });
            dgvDetalle.Location = new Point(17, 164);
            dgvDetalle.MultiSelect = false;
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.ReadOnly = true;
            dgvDetalle.RowHeadersWidth = 51;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.Size = new Size(1394, 165);
            dgvDetalle.TabIndex = 11;
            dgvDetalle.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboTipoComprobante);
            groupBox1.Controls.Add(txtNumero);
            groupBox1.Controls.Add(txtSerie);
            groupBox1.Controls.Add(cboCliente);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(6, 84);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1422, 125);
            groupBox1.TabIndex = 50;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos de la compra";
            // 
            // cboTipoComprobante
            // 
            cboTipoComprobante.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoComprobante.Font = new Font("Segoe UI", 9F);
            cboTipoComprobante.FormattingEnabled = true;
            cboTipoComprobante.Location = new Point(515, 67);
            cboTipoComprobante.Name = "cboTipoComprobante";
            cboTipoComprobante.Size = new Size(219, 28);
            cboTipoComprobante.TabIndex = 8;
            // 
            // txtNumero
            // 
            txtNumero.Font = new Font("Segoe UI", 9F);
            txtNumero.Location = new Point(941, 67);
            txtNumero.MaxLength = 10;
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(213, 27);
            txtNumero.TabIndex = 7;
            // 
            // txtSerie
            // 
            txtSerie.Font = new Font("Segoe UI", 9F);
            txtSerie.Location = new Point(773, 67);
            txtSerie.MaxLength = 7;
            txtSerie.Name = "txtSerie";
            txtSerie.Size = new Size(131, 27);
            txtSerie.TabIndex = 6;
            // 
            // cboCliente
            // 
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.Font = new Font("Segoe UI", 9F);
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(122, 67);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(351, 28);
            cboCliente.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(941, 40);
            label4.Name = "label4";
            label4.Size = new Size(146, 20);
            label4.TabIndex = 3;
            label4.Text = "N° de comprobante";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(773, 40);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 2;
            label3.Text = "Serie";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(515, 40);
            label2.Name = "label2";
            label2.Size = new Size(159, 20);
            label2.TabIndex = 1;
            label2.Text = "Tipo de comprobante";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(122, 40);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 0;
            label1.Text = "Cliente";
            // 
            // panel2
            // 
            panel2.Controls.Add(lblTitulo);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1432, 76);
            panel2.TabIndex = 49;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(14, 63, 104);
            lblTitulo.Location = new Point(515, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(418, 37);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Registro de pedidos de clientes";
            // 
            // colProducto
            // 
            colProducto.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colProducto.DataPropertyName = "Producto";
            colProducto.HeaderText = "Producto";
            colProducto.MinimumWidth = 6;
            colProducto.Name = "colProducto";
            colProducto.ReadOnly = true;
            colProducto.Width = 500;
            // 
            // colCantidad
            // 
            colCantidad.DataPropertyName = "Cantidad";
            dataGridViewCellStyle1.Format = "0";
            dataGridViewCellStyle1.NullValue = null;
            colCantidad.DefaultCellStyle = dataGridViewCellStyle1;
            colCantidad.HeaderText = "Cantidad";
            colCantidad.MinimumWidth = 6;
            colCantidad.Name = "colCantidad";
            colCantidad.ReadOnly = true;
            colCantidad.Width = 200;
            // 
            // colPrecio
            // 
            colPrecio.DataPropertyName = "Precio";
            dataGridViewCellStyle2.Format = "C2";
            dataGridViewCellStyle2.NullValue = null;
            colPrecio.DefaultCellStyle = dataGridViewCellStyle2;
            colPrecio.HeaderText = "Precio unitario";
            colPrecio.MinimumWidth = 6;
            colPrecio.Name = "colPrecio";
            colPrecio.ReadOnly = true;
            colPrecio.Width = 250;
            // 
            // colDescuento
            // 
            colDescuento.DataPropertyName = "Descuento";
            dataGridViewCellStyle3.Format = "C2";
            dataGridViewCellStyle3.NullValue = null;
            colDescuento.DefaultCellStyle = dataGridViewCellStyle3;
            colDescuento.HeaderText = "Descuento";
            colDescuento.MinimumWidth = 6;
            colDescuento.Name = "colDescuento";
            colDescuento.ReadOnly = true;
            colDescuento.Width = 200;
            // 
            // colImporte
            // 
            colImporte.DataPropertyName = "Importe";
            dataGridViewCellStyle4.Format = "C2";
            dataGridViewCellStyle4.NullValue = null;
            colImporte.DefaultCellStyle = dataGridViewCellStyle4;
            colImporte.HeaderText = "Importe";
            colImporte.MinimumWidth = 6;
            colImporte.Name = "colImporte";
            colImporte.ReadOnly = true;
            colImporte.Width = 200;
            // 
            // FrmPedido
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1432, 817);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel2);
            Name = "FrmPedido";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmPedido";
            Load += FrmPedido_Load;
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudImpuesto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDescuento).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnQuitarProducto;
        private Button btnAgregarProducto;
        private NumericUpDown nudCantidad;
        private ComboBox cboProducto;
        private Label label6;
        private Label label7;
        private Label label8;
        private GroupBox groupBox2;
        private DataGridView dgvDetalle;
        private GroupBox groupBox1;
        private ComboBox cboTipoComprobante;
        private TextBox txtNumero;
        private TextBox txtSerie;
        private ComboBox cboCliente;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panel2;
        private Label lblTitulo;
        private TextBox txtStockDisponible;
        private Label label13;
        private NumericUpDown nudDescuento;
        private Label label5;
        private TextBox txtSubtotal;
        private TextBox txtTotal;
        private Label label12;
        private Button btnGuardar;
        private Label label10;
        private NumericUpDown nudImpuesto;
        private Label label11;
        private Button btnCancelar;
        private TextBox txtPrecioVenta;
        private DataGridViewTextBoxColumn colProducto;
        private DataGridViewTextBoxColumn colCantidad;
        private DataGridViewTextBoxColumn colPrecio;
        private DataGridViewTextBoxColumn colDescuento;
        private DataGridViewTextBoxColumn colImporte;
    }
}