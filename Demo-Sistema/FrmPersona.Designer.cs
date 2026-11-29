namespace Demo_Sistema
{
    partial class FrmPersona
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
            groupBox1 = new GroupBox();
            rdbProveedor = new RadioButton();
            rdbCliente = new RadioButton();
            groupBox2 = new GroupBox();
            txtCorreo = new TextBox();
            txtDireccion = new TextBox();
            cmbTipoDocumento = new ComboBox();
            txtNumeroDocumento = new TextBox();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pnlAciones = new Panel();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnCancelar = new Button();
            btnGuardar = new Button();
            btnNuevo = new Button();
            groupBox3 = new GroupBox();
            dgvPersonas = new DataGridView();
            colTipoPersona = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colTipoDocumento = new DataGridViewTextBoxColumn();
            colNumeroDocumento = new DataGridViewTextBoxColumn();
            colDireccion = new DataGridViewTextBoxColumn();
            colTelefono = new DataGridViewTextBoxColumn();
            colCorreo = new DataGridViewTextBoxColumn();
            pnlEncabezado.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            pnlAciones.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonas).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.Controls.Add(LblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1392, 60);
            pnlEncabezado.TabIndex = 1;
            // 
            // LblTitulo
            // 
            LblTitulo.AutoSize = true;
            LblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            LblTitulo.ForeColor = Color.FromArgb(14, 63, 104);
            LblTitulo.Location = new Point(536, 19);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(460, 37);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "Registro de clientes y proveedores";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdbProveedor);
            groupBox1.Controls.Add(rdbCliente);
            groupBox1.Location = new Point(12, 82);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1368, 68);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tipo de persona";
            // 
            // rdbProveedor
            // 
            rdbProveedor.AutoSize = true;
            rdbProveedor.Location = new Point(239, 27);
            rdbProveedor.Name = "rdbProveedor";
            rdbProveedor.Size = new Size(98, 24);
            rdbProveedor.TabIndex = 1;
            rdbProveedor.TabStop = true;
            rdbProveedor.Text = "Proveedor";
            rdbProveedor.UseVisualStyleBackColor = true;
            // 
            // rdbCliente
            // 
            rdbCliente.AutoSize = true;
            rdbCliente.Location = new Point(41, 27);
            rdbCliente.Name = "rdbCliente";
            rdbCliente.Size = new Size(76, 24);
            rdbCliente.TabIndex = 0;
            rdbCliente.TabStop = true;
            rdbCliente.Text = "Cliente";
            rdbCliente.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtCorreo);
            groupBox2.Controls.Add(txtDireccion);
            groupBox2.Controls.Add(cmbTipoDocumento);
            groupBox2.Controls.Add(txtNumeroDocumento);
            groupBox2.Controls.Add(txtTelefono);
            groupBox2.Controls.Add(txtNombre);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(12, 156);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1368, 259);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos generales";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(716, 206);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(618, 27);
            txtCorreo.TabIndex = 11;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(712, 64);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(622, 27);
            txtDireccion.TabIndex = 10;
            // 
            // cmbTipoDocumento
            // 
            cmbTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoDocumento.FormattingEnabled = true;
            cmbTipoDocumento.Items.AddRange(new object[] { "DUI", "NIT", "Pasaporte" });
            cmbTipoDocumento.Location = new Point(35, 146);
            cmbTipoDocumento.Name = "cmbTipoDocumento";
            cmbTipoDocumento.Size = new Size(611, 28);
            cmbTipoDocumento.TabIndex = 9;
            // 
            // txtNumeroDocumento
            // 
            txtNumeroDocumento.Location = new Point(36, 201);
            txtNumeroDocumento.Name = "txtNumeroDocumento";
            txtNumeroDocumento.Size = new Size(610, 27);
            txtNumeroDocumento.TabIndex = 8;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(709, 146);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(625, 27);
            txtTelefono.TabIndex = 7;
            txtTelefono.KeyPress += txtTelefono_KeyPress;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(37, 64);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(614, 27);
            txtNombre.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(709, 180);
            label6.Name = "label6";
            label6.Size = new Size(132, 20);
            label6.TabIndex = 5;
            label6.Text = "Correo electrónico";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(709, 123);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 4;
            label5.Text = "Teléfono";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(709, 41);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 3;
            label4.Text = "Dirección";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 178);
            label3.Name = "label3";
            label3.Size = new Size(127, 20);
            label3.TabIndex = 2;
            label3.Text = "N° de documento";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 121);
            label2.Name = "label2";
            label2.Size = new Size(140, 20);
            label2.TabIndex = 1;
            label2.Text = "Tipo de documento";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 41);
            label1.Name = "label1";
            label1.Size = new Size(160, 20);
            label1.TabIndex = 0;
            label1.Text = "Nombre o razón social";
            // 
            // pnlAciones
            // 
            pnlAciones.Controls.Add(btnEditar);
            pnlAciones.Controls.Add(btnEliminar);
            pnlAciones.Controls.Add(btnCancelar);
            pnlAciones.Controls.Add(btnGuardar);
            pnlAciones.Controls.Add(btnNuevo);
            pnlAciones.Location = new Point(228, 436);
            pnlAciones.Name = "pnlAciones";
            pnlAciones.Size = new Size(908, 63);
            pnlAciones.TabIndex = 4;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(552, 19);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 29);
            btnEditar.TabIndex = 6;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(687, 19);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(411, 19);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click_1;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.Control;
            btnGuardar.ForeColor = SystemColors.ActiveCaptionText;
            btnGuardar.Location = new Point(266, 19);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 1;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click_1;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(133, 19);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(94, 29);
            btnNuevo.TabIndex = 0;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click_1;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvPersonas);
            groupBox3.Location = new Point(18, 505);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1328, 229);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Registro de personas";
            // 
            // dgvPersonas
            // 
            dgvPersonas.AllowUserToAddRows = false;
            dgvPersonas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPersonas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonas.Columns.AddRange(new DataGridViewColumn[] { colTipoPersona, colNombre, colTipoDocumento, colNumeroDocumento, colDireccion, colTelefono, colCorreo });
            dgvPersonas.Location = new Point(10, 28);
            dgvPersonas.MultiSelect = false;
            dgvPersonas.Name = "dgvPersonas";
            dgvPersonas.RowHeadersWidth = 51;
            dgvPersonas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersonas.Size = new Size(1312, 196);
            dgvPersonas.TabIndex = 0;
            dgvPersonas.CellClick += dgvPersonas_CellContentClick;
            // 
            // colTipoPersona
            // 
            colTipoPersona.DataPropertyName = "tipo_persona";
            colTipoPersona.HeaderText = "Tipo de persona";
            colTipoPersona.MinimumWidth = 6;
            colTipoPersona.Name = "colTipoPersona";
            // 
            // colNombre
            // 
            colNombre.DataPropertyName = "nombre";
            colNombre.HeaderText = "Nombre";
            colNombre.MinimumWidth = 6;
            colNombre.Name = "colNombre";
            // 
            // colTipoDocumento
            // 
            colTipoDocumento.DataPropertyName = "tipo_documento";
            colTipoDocumento.HeaderText = "Tipo de Documento";
            colTipoDocumento.MinimumWidth = 6;
            colTipoDocumento.Name = "colTipoDocumento";
            // 
            // colNumeroDocumento
            // 
            colNumeroDocumento.DataPropertyName = "num_documento";
            colNumeroDocumento.HeaderText = "N° de documento";
            colNumeroDocumento.MinimumWidth = 6;
            colNumeroDocumento.Name = "colNumeroDocumento";
            // 
            // colDireccion
            // 
            colDireccion.DataPropertyName = "direccion";
            colDireccion.HeaderText = "Dirección";
            colDireccion.MinimumWidth = 6;
            colDireccion.Name = "colDireccion";
            // 
            // colTelefono
            // 
            colTelefono.DataPropertyName = "telefono";
            colTelefono.HeaderText = "Teléfono";
            colTelefono.MinimumWidth = 6;
            colTelefono.Name = "colTelefono";
            // 
            // colCorreo
            // 
            colCorreo.DataPropertyName = "email";
            colCorreo.HeaderText = "Correo electrónico";
            colCorreo.MinimumWidth = 6;
            colCorreo.Name = "colCorreo";
            // 
            // FrmPersona
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1392, 741);
            Controls.Add(groupBox3);
            Controls.Add(pnlAciones);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(pnlEncabezado);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmPersona";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion de personas";
            Load += FrmPersona_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            pnlAciones.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPersonas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label LblTitulo;
        private GroupBox groupBox1;
        private RadioButton rdbProveedor;
        private RadioButton rdbCliente;
        private GroupBox groupBox2;
        private ComboBox cmbTipoDocumento;
        private TextBox txtNumeroDocumento;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtCorreo;
        private TextBox txtDireccion;
        private Panel pnlAciones;
        private Button btnEliminar;
        private Button btnCancelar;
        private Button btnGuardar;
        private Button btnNuevo;
        private GroupBox groupBox3;
        private DataGridView dgvPersonas;
        private Button btnEditar;
        private DataGridViewTextBoxColumn colTipoPersona;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colTipoDocumento;
        private DataGridViewTextBoxColumn colNumeroDocumento;
        private DataGridViewTextBoxColumn colDireccion;
        private DataGridViewTextBoxColumn colTelefono;
        private DataGridViewTextBoxColumn colCorreo;
    }
}