namespace Demo_Sistema
{
    partial class FrmCategoria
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
            pnlEncabezado = new Panel();
            LblTitulo = new Label();
            grpDatosCategoria = new GroupBox();
            chkActivo = new CheckBox();
            txtDescripcion = new TextBox();
            txtNombre = new TextBox();
            txtIdCategoria = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pnlAciones = new Panel();
            btnCancelar = new Button();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            grpListadoCategorias = new GroupBox();
            dgvCategorias = new DataGridView();
            colIdCategoria = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colDescripcion = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewCheckBoxColumn();
            pnlEncabezado.SuspendLayout();
            grpDatosCategoria.SuspendLayout();
            pnlAciones.SuspendLayout();
            grpListadoCategorias.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.Controls.Add(LblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(882, 60);
            pnlEncabezado.TabIndex = 0;
            // 
            // LblTitulo
            // 
            LblTitulo.AutoSize = true;
            LblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            LblTitulo.ForeColor = Color.FromArgb(14, 63, 104);
            LblTitulo.Location = new Point(268, 19);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(299, 37);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "Gestión de Categorías";
            // 
            // grpDatosCategoria
            // 
            grpDatosCategoria.Controls.Add(chkActivo);
            grpDatosCategoria.Controls.Add(txtDescripcion);
            grpDatosCategoria.Controls.Add(txtNombre);
            grpDatosCategoria.Controls.Add(txtIdCategoria);
            grpDatosCategoria.Controls.Add(label3);
            grpDatosCategoria.Controls.Add(label2);
            grpDatosCategoria.Controls.Add(label1);
            grpDatosCategoria.Location = new Point(0, 78);
            grpDatosCategoria.Name = "grpDatosCategoria";
            grpDatosCategoria.Size = new Size(837, 169);
            grpDatosCategoria.TabIndex = 1;
            grpDatosCategoria.TabStop = false;
            grpDatosCategoria.Text = "Datos de categoria";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Location = new Point(474, 110);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(139, 24);
            chkActivo.TabIndex = 6;
            chkActivo.Text = "Categoría activa";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(127, 100);
            txtDescripcion.MaxLength = 255;
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(311, 34);
            txtDescripcion.TabIndex = 5;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(383, 47);
            txtNombre.MaxLength = 50;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(311, 27);
            txtNombre.TabIndex = 4;
            // 
            // txtIdCategoria
            // 
            txtIdCategoria.Location = new Point(127, 43);
            txtIdCategoria.Name = "txtIdCategoria";
            txtIdCategoria.ReadOnly = true;
            txtIdCategoria.Size = new Size(125, 27);
            txtIdCategoria.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 100);
            label3.Name = "label3";
            label3.Size = new Size(87, 20);
            label3.TabIndex = 2;
            label3.Text = "Descripción";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(299, 50);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 1;
            label2.Text = "Nombre";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 39);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 0;
            label1.Text = "Código";
            label1.Click += label1_Click;
            // 
            // pnlAciones
            // 
            pnlAciones.Controls.Add(btnCancelar);
            pnlAciones.Controls.Add(btnEliminar);
            pnlAciones.Controls.Add(btnEditar);
            pnlAciones.Controls.Add(btnGuardar);
            pnlAciones.Controls.Add(btnNuevo);
            pnlAciones.Location = new Point(2, 253);
            pnlAciones.Name = "pnlAciones";
            pnlAciones.Size = new Size(835, 69);
            pnlAciones.TabIndex = 2;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(649, 19);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(487, 19);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(329, 19);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 29);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(181, 19);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(33, 19);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(94, 29);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // grpListadoCategorias
            // 
            grpListadoCategorias.Controls.Add(dgvCategorias);
            grpListadoCategorias.Location = new Point(17, 333);
            grpListadoCategorias.Name = "grpListadoCategorias";
            grpListadoCategorias.Size = new Size(820, 402);
            grpListadoCategorias.TabIndex = 3;
            grpListadoCategorias.TabStop = false;
            grpListadoCategorias.Text = "Categorías Registradas";
            // 
            // dgvCategorias
            // 
            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.AllowUserToDeleteRows = false;
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategorias.Columns.AddRange(new DataGridViewColumn[] { colIdCategoria, colNombre, colDescripcion, colEstado });
            dgvCategorias.Dock = DockStyle.Fill;
            dgvCategorias.Location = new Point(3, 23);
            dgvCategorias.MultiSelect = false;
            dgvCategorias.Name = "dgvCategorias";
            dgvCategorias.ReadOnly = true;
            dgvCategorias.RowHeadersVisible = false;
            dgvCategorias.RowHeadersWidth = 51;
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategorias.Size = new Size(814, 376);
            dgvCategorias.TabIndex = 0;
            dgvCategorias.CellClick += dgvCategorias_CellClick;
            // 
            // colIdCategoria
            // 
            colIdCategoria.DataPropertyName = "idcategoria";
            colIdCategoria.HeaderText = "Código";
            colIdCategoria.MinimumWidth = 6;
            colIdCategoria.Name = "colIdCategoria";
            colIdCategoria.ReadOnly = true;
            // 
            // colNombre
            // 
            colNombre.DataPropertyName = "nombre";
            colNombre.HeaderText = "Nombre";
            colNombre.MinimumWidth = 6;
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            // 
            // colDescripcion
            // 
            colDescripcion.DataPropertyName = "descripcion";
            colDescripcion.HeaderText = "Descripción";
            colDescripcion.MinimumWidth = 6;
            colDescripcion.Name = "colDescripcion";
            colDescripcion.ReadOnly = true;
            // 
            // colEstado
            // 
            colEstado.DataPropertyName = "estado";
            colEstado.HeaderText = "Estado";
            colEstado.MinimumWidth = 6;
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            colEstado.Resizable = DataGridViewTriState.True;
            colEstado.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // FrmCategoria
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 747);
            Controls.Add(grpListadoCategorias);
            Controls.Add(pnlAciones);
            Controls.Add(grpDatosCategoria);
            Controls.Add(pnlEncabezado);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCategoria";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion de Categoria";
            Load += FrmCategoria_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpDatosCategoria.ResumeLayout(false);
            grpDatosCategoria.PerformLayout();
            pnlAciones.ResumeLayout(false);
            grpListadoCategorias.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCategorias).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label LblTitulo;
        private GroupBox grpDatosCategoria;
        private TextBox txtDescripcion;
        private TextBox txtNombre;
        private TextBox txtIdCategoria;
        private Label label3;
        private Label label2;
        private Label label1;
        private CheckBox chkActivo;
        private Panel pnlAciones;
        private Button btnCancelar;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnGuardar;
        private Button btnNuevo;
        private GroupBox grpListadoCategorias;
        private DataGridView dgvCategorias;
        private DataGridViewTextBoxColumn colIdCategoria;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colDescripcion;
        private DataGridViewCheckBoxColumn colEstado;
    }
}