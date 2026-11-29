namespace Demo_Sistema
{
    partial class FrmCompra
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panel2 = new Panel();
            lblTitulo = new Label();
            groupBox1 = new GroupBox();
            lblUsuarioCompra = new Label();
            cboTipoComprobante = new ComboBox();
            txtNumero = new TextBox();
            txtSerie = new TextBox();
            cboProveedor = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvDetalleCompra = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            btnQuitarDetalle = new Button();
            btnAgregarDetalle = new Button();
            nudPrecioCompra = new NumericUpDown();
            nudCantidad = new NumericUpDown();
            cboProducto = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            groupBox3 = new GroupBox();
            lblTotal = new Label();
            lblMontoImpuesto = new Label();
            lblSubtotal = new Label();
            label12 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            nudImpuesto = new NumericUpDown();
            btnGuardarCompra = new Button();
            panel2.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleCompra).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioCompra).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudImpuesto).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(lblTitulo);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1428, 76);
            panel2.TabIndex = 45;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(14, 63, 104);
            lblTitulo.Location = new Point(515, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(322, 37);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Compras a proveedores";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblUsuarioCompra);
            groupBox1.Controls.Add(cboTipoComprobante);
            groupBox1.Controls.Add(txtNumero);
            groupBox1.Controls.Add(txtSerie);
            groupBox1.Controls.Add(cboProveedor);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(6, 84);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1422, 125);
            groupBox1.TabIndex = 46;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos de la compra";
            // 
            // lblUsuarioCompra
            // 
            lblUsuarioCompra.AutoSize = true;
            lblUsuarioCompra.Font = new Font("Segoe UI", 9F);
            lblUsuarioCompra.Location = new Point(1136, 69);
            lblUsuarioCompra.Name = "lblUsuarioCompra";
            lblUsuarioCompra.Size = new Size(50, 20);
            lblUsuarioCompra.TabIndex = 9;
            lblUsuarioCompra.Text = "label6";
            // 
            // cboTipoComprobante
            // 
            cboTipoComprobante.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoComprobante.Font = new Font("Segoe UI", 9F);
            cboTipoComprobante.FormattingEnabled = true;
            cboTipoComprobante.Location = new Point(410, 66);
            cboTipoComprobante.Name = "cboTipoComprobante";
            cboTipoComprobante.Size = new Size(219, 28);
            cboTipoComprobante.TabIndex = 8;
            // 
            // txtNumero
            // 
            txtNumero.Font = new Font("Segoe UI", 9F);
            txtNumero.Location = new Point(836, 66);
            txtNumero.MaxLength = 10;
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(213, 27);
            txtNumero.TabIndex = 7;
            // 
            // txtSerie
            // 
            txtSerie.Font = new Font("Segoe UI", 9F);
            txtSerie.Location = new Point(668, 66);
            txtSerie.MaxLength = 7;
            txtSerie.Name = "txtSerie";
            txtSerie.Size = new Size(131, 27);
            txtSerie.TabIndex = 6;
            // 
            // cboProveedor
            // 
            cboProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProveedor.Font = new Font("Segoe UI", 9F);
            cboProveedor.FormattingEnabled = true;
            cboProveedor.Location = new Point(17, 66);
            cboProveedor.Name = "cboProveedor";
            cboProveedor.Size = new Size(351, 28);
            cboProveedor.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1131, 36);
            label5.Name = "label5";
            label5.Size = new Size(63, 20);
            label5.TabIndex = 4;
            label5.Text = "Usuario";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(836, 39);
            label4.Name = "label4";
            label4.Size = new Size(146, 20);
            label4.TabIndex = 3;
            label4.Text = "N° de comprobante";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(668, 39);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 2;
            label3.Text = "Serie";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(410, 39);
            label2.Name = "label2";
            label2.Size = new Size(159, 20);
            label2.TabIndex = 1;
            label2.Text = "Tipo de comprobante";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 39);
            label1.Name = "label1";
            label1.Size = new Size(81, 20);
            label1.TabIndex = 0;
            label1.Text = "Proveedor";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvDetalleCompra);
            groupBox2.Controls.Add(btnQuitarDetalle);
            groupBox2.Controls.Add(btnAgregarDetalle);
            groupBox2.Controls.Add(nudPrecioCompra);
            groupBox2.Controls.Add(nudCantidad);
            groupBox2.Controls.Add(cboProducto);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(6, 236);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1422, 286);
            groupBox2.TabIndex = 47;
            groupBox2.TabStop = false;
            groupBox2.Text = "Productos";
            // 
            // dgvDetalleCompra
            // 
            dgvDetalleCompra.AllowUserToAddRows = false;
            dgvDetalleCompra.AllowUserToDeleteRows = false;
            dgvDetalleCompra.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleCompra.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dgvDetalleCompra.Dock = DockStyle.Bottom;
            dgvDetalleCompra.Location = new Point(3, 146);
            dgvDetalleCompra.MultiSelect = false;
            dgvDetalleCompra.Name = "dgvDetalleCompra";
            dgvDetalleCompra.ReadOnly = true;
            dgvDetalleCompra.RowHeadersWidth = 51;
            dgvDetalleCompra.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleCompra.Size = new Size(1416, 137);
            dgvDetalleCompra.TabIndex = 11;
            // 
            // Column1
            // 
            Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Column1.DataPropertyName = "NombreProducto";
            Column1.HeaderText = "Producto";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 750;
            // 
            // Column2
            // 
            Column2.DataPropertyName = "Cantidad";
            Column2.HeaderText = "Cantidad";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 250;
            // 
            // Column3
            // 
            Column3.DataPropertyName = "Precio";
            dataGridViewCellStyle3.Format = "N2";
            dataGridViewCellStyle3.NullValue = null;
            Column3.DefaultCellStyle = dataGridViewCellStyle3;
            Column3.HeaderText = "Precio de Compra";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 250;
            // 
            // Column4
            // 
            Column4.DataPropertyName = "Importe";
            dataGridViewCellStyle4.Format = "N2";
            dataGridViewCellStyle4.NullValue = null;
            Column4.DefaultCellStyle = dataGridViewCellStyle4;
            Column4.HeaderText = "Importe";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Width = 250;
            // 
            // btnQuitarDetalle
            // 
            btnQuitarDetalle.Font = new Font("Segoe UI", 9F);
            btnQuitarDetalle.Location = new Point(1116, 85);
            btnQuitarDetalle.Name = "btnQuitarDetalle";
            btnQuitarDetalle.Size = new Size(154, 37);
            btnQuitarDetalle.TabIndex = 10;
            btnQuitarDetalle.Text = "Quitar producto";
            btnQuitarDetalle.UseVisualStyleBackColor = true;
            btnQuitarDetalle.Click += btnQuitarDetalle_Click;
            // 
            // btnAgregarDetalle
            // 
            btnAgregarDetalle.Font = new Font("Segoe UI", 9F);
            btnAgregarDetalle.Location = new Point(941, 85);
            btnAgregarDetalle.Name = "btnAgregarDetalle";
            btnAgregarDetalle.Size = new Size(154, 37);
            btnAgregarDetalle.TabIndex = 9;
            btnAgregarDetalle.Text = "Agregar producto";
            btnAgregarDetalle.UseVisualStyleBackColor = true;
            btnAgregarDetalle.Click += btnAgregarDetalle_Click;
            // 
            // nudPrecioCompra
            // 
            nudPrecioCompra.DecimalPlaces = 2;
            nudPrecioCompra.Font = new Font("Segoe UI", 9F);
            nudPrecioCompra.Location = new Point(734, 95);
            nudPrecioCompra.Name = "nudPrecioCompra";
            nudPrecioCompra.Size = new Size(150, 27);
            nudPrecioCompra.TabIndex = 8;
            nudPrecioCompra.TextAlign = HorizontalAlignment.Right;
            // 
            // nudCantidad
            // 
            nudCantidad.Font = new Font("Segoe UI", 9F);
            nudCantidad.Location = new Point(519, 95);
            nudCantidad.Maximum = new decimal(new int[] { 1215752191, 23, 0, 131072 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(150, 27);
            nudCantidad.TabIndex = 7;
            nudCantidad.TextAlign = HorizontalAlignment.Right;
            // 
            // cboProducto
            // 
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducto.Font = new Font("Segoe UI", 9F);
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(17, 94);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(453, 28);
            cboProducto.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(734, 57);
            label6.Name = "label6";
            label6.Size = new Size(130, 20);
            label6.TabIndex = 5;
            label6.Text = "Precio de compra";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(515, 57);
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
            // groupBox3
            // 
            groupBox3.Controls.Add(lblTotal);
            groupBox3.Controls.Add(lblMontoImpuesto);
            groupBox3.Controls.Add(lblSubtotal);
            groupBox3.Controls.Add(label12);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(nudImpuesto);
            groupBox3.Controls.Add(btnGuardarCompra);
            groupBox3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.Location = new Point(9, 547);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1419, 140);
            groupBox3.TabIndex = 48;
            groupBox3.TabStop = false;
            groupBox3.Text = "Totales y guardado";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(806, 75);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(46, 25);
            lblTotal.TabIndex = 19;
            lblTotal.Text = "0.00";
            // 
            // lblMontoImpuesto
            // 
            lblMontoImpuesto.AutoSize = true;
            lblMontoImpuesto.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMontoImpuesto.Location = new Point(621, 75);
            lblMontoImpuesto.Name = "lblMontoImpuesto";
            lblMontoImpuesto.Size = new Size(46, 25);
            lblMontoImpuesto.TabIndex = 18;
            lblMontoImpuesto.Text = "0.00";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtotal.Location = new Point(449, 73);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(46, 25);
            lblSubtotal.TabIndex = 17;
            lblSubtotal.Text = "0.00";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(806, 37);
            label12.Name = "label12";
            label12.Size = new Size(44, 20);
            label12.TabIndex = 16;
            label12.Text = "Total";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(621, 37);
            label9.Name = "label9";
            label9.Size = new Size(147, 20);
            label9.TabIndex = 15;
            label9.Text = "Monto de impuesto";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(449, 37);
            label10.Name = "label10";
            label10.Size = new Size(68, 20);
            label10.TabIndex = 14;
            label10.Text = "Subtotal";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(215, 37);
            label11.Name = "label11";
            label11.Size = new Size(93, 20);
            label11.TabIndex = 13;
            label11.Text = "Impuesto %";
            // 
            // nudImpuesto
            // 
            nudImpuesto.DecimalPlaces = 2;
            nudImpuesto.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudImpuesto.Location = new Point(215, 73);
            nudImpuesto.Maximum = new decimal(new int[] { 9999, 0, 0, 131072 });
            nudImpuesto.Name = "nudImpuesto";
            nudImpuesto.Size = new Size(150, 27);
            nudImpuesto.TabIndex = 12;
            nudImpuesto.TextAlign = HorizontalAlignment.Right;
            nudImpuesto.ValueChanged += nudImpuesto_ValueChanged;
            // 
            // btnGuardarCompra
            // 
            btnGuardarCompra.BackColor = SystemColors.HotTrack;
            btnGuardarCompra.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardarCompra.ForeColor = SystemColors.ButtonHighlight;
            btnGuardarCompra.Location = new Point(1066, 58);
            btnGuardarCompra.Name = "btnGuardarCompra";
            btnGuardarCompra.Size = new Size(154, 40);
            btnGuardarCompra.TabIndex = 11;
            btnGuardarCompra.Text = "Guardar compra";
            btnGuardarCompra.UseVisualStyleBackColor = false;
            btnGuardarCompra.Click += btnGuardarCompra_Click;
            // 
            // FrmCompra
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1428, 722);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel2);
            ImeMode = ImeMode.NoControl;
            Name = "FrmCompra";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmCompra";
            Load += FrmCompra_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleCompra).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioCompra).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudImpuesto).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Label lblTitulo;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private ComboBox cboTipoComprobante;
        private TextBox txtNumero;
        private TextBox txtSerie;
        private ComboBox cboProveedor;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label lblUsuarioCompra;
        private DataGridView dgvDetalleCompra;
        private Button btnQuitarDetalle;
        private Button btnAgregarDetalle;
        private NumericUpDown nudPrecioCompra;
        private NumericUpDown nudCantidad;
        private ComboBox cboProducto;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label lblSubtotal;
        private Label label12;
        private Label label9;
        private Label label10;
        private Label label11;
        private NumericUpDown nudImpuesto;
        private Button btnGuardarCompra;
        private Label lblTotal;
        private Label lblMontoImpuesto;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
    }
}