namespace Demo_Sistema
{
    partial class FrmProducto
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
            panel1 = new Panel();
            label1 = new Label();
            grpDatosProducto = new GroupBox();
            label8 = new Label();
            btnCancelar = new Button();
            btnSeleccionarImagen = new Button();
            btnGuardar = new Button();
            pbImagenProducto = new PictureBox();
            nudStock = new NumericUpDown();
            label7 = new Label();
            label6 = new Label();
            nudPrecio = new NumericUpDown();
            label5 = new Label();
            cboCategoria = new ComboBox();
            txtCodigo = new TextBox();
            label4 = new Label();
            chkActivo = new CheckBox();
            txtDescripcion = new TextBox();
            txtNombre = new TextBox();
            label3 = new Label();
            label2 = new Label();
            grpListadoProductos = new GroupBox();
            cboFiltroCategoria = new ComboBox();
            btnMostrarTodos = new Button();
            btnFiltrarCategoria = new Button();
            btnEliminar = new Button();
            label9 = new Label();
            btnNuevo = new Button();
            dgvProductos = new DataGridView();
            Codigo = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            Categoria = new DataGridViewTextBoxColumn();
            Precio = new DataGridViewTextBoxColumn();
            Existencia = new DataGridViewTextBoxColumn();
            Activo = new DataGridViewCheckBoxColumn();
            ofdImagenProducto = new OpenFileDialog();
            panel1.SuspendLayout();
            grpDatosProducto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbImagenProducto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            grpListadoProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1686, 60);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(14, 63, 104);
            label1.Location = new Point(814, 19);
            label1.Name = "label1";
            label1.Size = new Size(243, 31);
            label1.TabIndex = 0;
            label1.Text = "Gestión de Productos";
            // 
            // grpDatosProducto
            // 
            grpDatosProducto.Controls.Add(label8);
            grpDatosProducto.Controls.Add(btnCancelar);
            grpDatosProducto.Controls.Add(btnSeleccionarImagen);
            grpDatosProducto.Controls.Add(btnGuardar);
            grpDatosProducto.Controls.Add(pbImagenProducto);
            grpDatosProducto.Controls.Add(nudStock);
            grpDatosProducto.Controls.Add(label7);
            grpDatosProducto.Controls.Add(label6);
            grpDatosProducto.Controls.Add(nudPrecio);
            grpDatosProducto.Controls.Add(label5);
            grpDatosProducto.Controls.Add(cboCategoria);
            grpDatosProducto.Controls.Add(txtCodigo);
            grpDatosProducto.Controls.Add(label4);
            grpDatosProducto.Controls.Add(chkActivo);
            grpDatosProducto.Controls.Add(txtDescripcion);
            grpDatosProducto.Controls.Add(txtNombre);
            grpDatosProducto.Controls.Add(label3);
            grpDatosProducto.Controls.Add(label2);
            grpDatosProducto.Location = new Point(1144, 93);
            grpDatosProducto.Name = "grpDatosProducto";
            grpDatosProducto.Size = new Size(494, 654);
            grpDatosProducto.TabIndex = 1;
            grpDatosProducto.TabStop = false;
            grpDatosProducto.Text = "Datos del producto";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(27, 376);
            label8.Name = "label8";
            label8.Size = new Size(149, 20);
            label8.TabIndex = 15;
            label8.Text = "Imagen del producto";
            label8.Click += label8_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(337, 608);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnSeleccionarImagen
            // 
            btnSeleccionarImagen.Location = new Point(207, 412);
            btnSeleccionarImagen.Name = "btnSeleccionarImagen";
            btnSeleccionarImagen.Size = new Size(163, 29);
            btnSeleccionarImagen.TabIndex = 14;
            btnSeleccionarImagen.Text = "Seleccionar imagen";
            btnSeleccionarImagen.UseVisualStyleBackColor = true;
            btnSeleccionarImagen.Click += btnSeleccionarImagen_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(226, 608);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // pbImagenProducto
            // 
            pbImagenProducto.BorderStyle = BorderStyle.FixedSingle;
            pbImagenProducto.Location = new Point(25, 412);
            pbImagenProducto.Name = "pbImagenProducto";
            pbImagenProducto.Size = new Size(158, 164);
            pbImagenProducto.SizeMode = PictureBoxSizeMode.Zoom;
            pbImagenProducto.TabIndex = 13;
            pbImagenProducto.TabStop = false;
            // 
            // nudStock
            // 
            nudStock.Location = new Point(310, 189);
            nudStock.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(150, 27);
            nudStock.TabIndex = 12;
            nudStock.TextAlign = HorizontalAlignment.Right;
            nudStock.ThousandsSeparator = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(310, 164);
            label7.Name = "label7";
            label7.Size = new Size(80, 20);
            label7.TabIndex = 11;
            label7.Text = "Existencias";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 157);
            label6.Name = "label6";
            label6.Size = new Size(111, 20);
            label6.TabIndex = 10;
            label6.Text = "Precio de venta";
            // 
            // nudPrecio
            // 
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            nudPrecio.Location = new Point(26, 189);
            nudPrecio.Maximum = new decimal(new int[] { 1000000, 0, 0, 131072 });
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(150, 27);
            nudPrecio.TabIndex = 9;
            nudPrecio.TextAlign = HorizontalAlignment.Right;
            nudPrecio.ThousandsSeparator = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 113);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 8;
            label5.Text = "Categoría";
            // 
            // cboCategoria
            // 
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Items.AddRange(new object[] { "Bebidas", "Alimentos", "Limpieza" });
            cboCategoria.Location = new Point(111, 113);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(357, 28);
            cboCategoria.TabIndex = 7;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(111, 38);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 6;
            txtCodigo.KeyPress += txtCodigo_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 41);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 5;
            label4.Text = "Código";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Location = new Point(27, 335);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(73, 24);
            chkActivo.TabIndex = 4;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(27, 257);
            txtDescripcion.MaxLength = 255;
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(441, 63);
            txtDescripcion.TabIndex = 3;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(111, 71);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(357, 27);
            txtNombre.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 229);
            label3.Name = "label3";
            label3.Size = new Size(87, 20);
            label3.TabIndex = 1;
            label3.Text = "Descripción";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 74);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 0;
            label2.Text = "Nombre";
            // 
            // grpListadoProductos
            // 
            grpListadoProductos.Controls.Add(cboFiltroCategoria);
            grpListadoProductos.Controls.Add(btnMostrarTodos);
            grpListadoProductos.Controls.Add(btnFiltrarCategoria);
            grpListadoProductos.Controls.Add(btnEliminar);
            grpListadoProductos.Controls.Add(label9);
            grpListadoProductos.Controls.Add(btnNuevo);
            grpListadoProductos.Controls.Add(dgvProductos);
            grpListadoProductos.Location = new Point(21, 93);
            grpListadoProductos.Name = "grpListadoProductos";
            grpListadoProductos.Size = new Size(1103, 654);
            grpListadoProductos.TabIndex = 2;
            grpListadoProductos.TabStop = false;
            grpListadoProductos.Text = "Listado de Productos";
            // 
            // cboFiltroCategoria
            // 
            cboFiltroCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroCategoria.FormattingEnabled = true;
            cboFiltroCategoria.Items.AddRange(new object[] { "Bebidas", "Alimentos", "Limpieza" });
            cboFiltroCategoria.Location = new Point(175, 41);
            cboFiltroCategoria.Name = "cboFiltroCategoria";
            cboFiltroCategoria.Size = new Size(593, 28);
            cboFiltroCategoria.TabIndex = 8;
            cboFiltroCategoria.SelectedIndexChanged += cboFiltroCategoria_SelectedIndexChanged;
            // 
            // btnMostrarTodos
            // 
            btnMostrarTodos.Location = new Point(942, 41);
            btnMostrarTodos.Name = "btnMostrarTodos";
            btnMostrarTodos.Size = new Size(94, 29);
            btnMostrarTodos.TabIndex = 7;
            btnMostrarTodos.Text = "Mostrar todos";
            btnMostrarTodos.UseVisualStyleBackColor = true;
            btnMostrarTodos.Click += btnMostrarTodos_Click;
            // 
            // btnFiltrarCategoria
            // 
            btnFiltrarCategoria.Location = new Point(808, 41);
            btnFiltrarCategoria.Name = "btnFiltrarCategoria";
            btnFiltrarCategoria.Size = new Size(94, 29);
            btnFiltrarCategoria.TabIndex = 6;
            btnFiltrarCategoria.Text = "Filtrar";
            btnFiltrarCategoria.UseVisualStyleBackColor = true;
            btnFiltrarCategoria.Click += btnFiltrarCategoria_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(956, 608);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(28, 44);
            label9.Name = "label9";
            label9.Size = new Size(141, 20);
            label9.TabIndex = 1;
            label9.Text = "Filtrar por categoría";
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(823, 608);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(94, 29);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.ColumnHeadersHeight = 29;
            dgvProductos.Columns.AddRange(new DataGridViewColumn[] { Codigo, Nombre, Descripcion, Categoria, Precio, Existencia, Activo });
            dgvProductos.Location = new Point(6, 91);
            dgvProductos.MultiSelect = false;
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(1091, 485);
            dgvProductos.TabIndex = 0;
            dgvProductos.CellClick += dgvProductos_CellClick;
            // 
            // Codigo
            // 
            Codigo.DataPropertyName = "codigo";
            Codigo.HeaderText = "Código";
            Codigo.MinimumWidth = 6;
            Codigo.Name = "Codigo";
            Codigo.ReadOnly = true;
            Codigo.Width = 149;
            // 
            // Nombre
            // 
            Nombre.DataPropertyName = "nombre";
            Nombre.HeaderText = "Nombre del producto";
            Nombre.MinimumWidth = 6;
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            Nombre.Width = 150;
            // 
            // Descripcion
            // 
            Descripcion.DataPropertyName = "descripcion";
            Descripcion.HeaderText = "Descripción";
            Descripcion.MinimumWidth = 6;
            Descripcion.Name = "Descripcion";
            Descripcion.ReadOnly = true;
            Descripcion.Width = 149;
            // 
            // Categoria
            // 
            Categoria.DataPropertyName = "categoria";
            Categoria.HeaderText = "Categoría";
            Categoria.MinimumWidth = 6;
            Categoria.Name = "Categoria";
            Categoria.ReadOnly = true;
            Categoria.Width = 150;
            // 
            // Precio
            // 
            Precio.DataPropertyName = "precio_venta";
            Precio.HeaderText = "Precio";
            Precio.MinimumWidth = 6;
            Precio.Name = "Precio";
            Precio.ReadOnly = true;
            Precio.Width = 149;
            // 
            // Existencia
            // 
            Existencia.DataPropertyName = "stock";
            Existencia.HeaderText = "Existencia";
            Existencia.MinimumWidth = 6;
            Existencia.Name = "Existencia";
            Existencia.ReadOnly = true;
            Existencia.Width = 150;
            // 
            // Activo
            // 
            Activo.DataPropertyName = "estado";
            Activo.HeaderText = "Activo";
            Activo.MinimumWidth = 6;
            Activo.Name = "Activo";
            Activo.ReadOnly = true;
            Activo.Resizable = DataGridViewTriState.True;
            Activo.SortMode = DataGridViewColumnSortMode.Automatic;
            Activo.Width = 149;
            // 
            // ofdImagenProducto
            // 
            ofdImagenProducto.FileName = "Seleccionar Imagen";
            // 
            // FrmProducto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1686, 759);
            Controls.Add(grpListadoProductos);
            Controls.Add(grpDatosProducto);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmProducto";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Productos";
            Load += FrmProducto_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            grpDatosProducto.ResumeLayout(false);
            grpDatosProducto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbImagenProducto).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            grpListadoProductos.ResumeLayout(false);
            grpListadoProductos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private GroupBox grpDatosProducto;
        private GroupBox grpListadoProductos;
        private CheckBox chkActivo;
        private TextBox txtDescripcion;
        private TextBox txtNombre;
        private Label label3;
        private Label label2;
        private Label label4;
        private TextBox txtCodigo;
        private Label label5;
        private ComboBox cboCategoria;
        private Label label6;
        private NumericUpDown nudPrecio;
        private Label label7;
        private NumericUpDown nudStock;
        private DataGridView dgvProductos;
        private Button btnCancelar;
        private Button btnGuardar;
        private Button btnNuevo;
        private Button btnSeleccionarImagen;
        private PictureBox pbImagenProducto;
        private Button btnEliminar;
        private OpenFileDialog ofdImagenProducto;
        private DataGridViewTextBoxColumn Codigo;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Descripcion;
        private DataGridViewTextBoxColumn Categoria;
        private DataGridViewTextBoxColumn Precio;
        private DataGridViewTextBoxColumn Existencia;
        private DataGridViewCheckBoxColumn Activo;
        private Label label8;
        private Button btnMostrarTodos;
        private Button btnFiltrarCategoria;
        private Label label9;
        private ComboBox cboFiltroCategoria;
    }
}