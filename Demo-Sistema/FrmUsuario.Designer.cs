using System.Drawing;
using System.Windows.Forms;
#nullable enable annotations


namespace Demo_Sistema
{
    partial class FrmUsuario
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpDatosUsuario = new GroupBox();
            label9 = new Label();
            label1 = new Label();
            txtDireccion = new TextBox();
            txtTelefono = new TextBox();
            label5 = new Label();
            label4 = new Label();
            cmbTipoDocumento = new ComboBox();
            txtNumeroDocumento = new TextBox();
            label3 = new Label();
            label2 = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblRol = new Label();
            cmbRol = new ComboBox();
            grpListadoUsuarios = new GroupBox();
            dgvUsuariosRegistrados = new DataGridView();
            colNombre = new DataGridViewTextBoxColumn();
            colTipoDocumento = new DataGridViewTextBoxColumn();
            colNumeroDocumento = new DataGridViewTextBoxColumn();
            colTelefono = new DataGridViewTextBoxColumn();
            colCorreo = new DataGridViewTextBoxColumn();
            colRol = new DataGridViewTextBoxColumn();
            colActivo = new DataGridViewCheckBoxColumn();
            panel1 = new Panel();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnDesactivar = new Button();
            btnCancelar = new Button();
            groupBox1 = new GroupBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            chkActivo = new CheckBox();
            lblContrasena = new Label();
            lblCorreo = new Label();
            txtContrasena = new TextBox();
            txtCorreo = new TextBox();
            lblConfirmarContrasena = new Label();
            txtConfirmarContrasena = new TextBox();
            lblAyudaContrasena = new Label();
            panel2 = new Panel();
            lblTitulo = new Label();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            grpDatosUsuario.SuspendLayout();
            grpListadoUsuarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuariosRegistrados).BeginInit();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // grpDatosUsuario
            // 
            grpDatosUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpDatosUsuario.Controls.Add(label9);
            grpDatosUsuario.Controls.Add(label1);
            grpDatosUsuario.Controls.Add(txtDireccion);
            grpDatosUsuario.Controls.Add(txtTelefono);
            grpDatosUsuario.Controls.Add(label5);
            grpDatosUsuario.Controls.Add(label4);
            grpDatosUsuario.Controls.Add(cmbTipoDocumento);
            grpDatosUsuario.Controls.Add(txtNumeroDocumento);
            grpDatosUsuario.Controls.Add(label3);
            grpDatosUsuario.Controls.Add(label2);
            grpDatosUsuario.Controls.Add(lblNombre);
            grpDatosUsuario.Controls.Add(txtNombre);
            grpDatosUsuario.Controls.Add(lblRol);
            grpDatosUsuario.Controls.Add(cmbRol);
            grpDatosUsuario.Location = new Point(23, 93);
            grpDatosUsuario.Margin = new Padding(3, 4, 3, 4);
            grpDatosUsuario.Name = "grpDatosUsuario";
            grpDatosUsuario.Padding = new Padding(3, 4, 3, 4);
            grpDatosUsuario.Size = new Size(701, 373);
            grpDatosUsuario.TabIndex = 0;
            grpDatosUsuario.TabStop = false;
            grpDatosUsuario.Text = "Datos del usuario";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(392, 285);
            label9.Name = "label9";
            label9.Size = new Size(15, 20);
            label9.TabIndex = 20;
            label9.Text = "*";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(149, 35);
            label1.Name = "label1";
            label1.Size = new Size(15, 20);
            label1.TabIndex = 9;
            label1.Text = "*";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(23, 210);
            txtDireccion.Multiline = true;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(648, 54);
            txtDireccion.TabIndex = 17;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(25, 313);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(316, 27);
            txtTelefono.TabIndex = 16;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(24, 290);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 15;
            label5.Text = "Teléfono";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 179);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 14;
            label4.Text = "Dirección";
            // 
            // cmbTipoDocumento
            // 
            cmbTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoDocumento.FormattingEnabled = true;
            cmbTipoDocumento.Items.AddRange(new object[] { "DUI", "NIT", "Pasaporte" });
            cmbTipoDocumento.Location = new Point(23, 135);
            cmbTipoDocumento.Name = "cmbTipoDocumento";
            cmbTipoDocumento.Size = new Size(258, 28);
            cmbTipoDocumento.TabIndex = 13;
            // 
            // txtNumeroDocumento
            // 
            txtNumeroDocumento.Location = new Point(331, 136);
            txtNumeroDocumento.Name = "txtNumeroDocumento";
            txtNumeroDocumento.Size = new Size(340, 27);
            txtNumeroDocumento.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(331, 108);
            label3.Name = "label3";
            label3.Size = new Size(127, 20);
            label3.TabIndex = 11;
            label3.Text = "N° de documento";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 108);
            label2.Name = "label2";
            label2.Size = new Size(140, 20);
            label2.TabIndex = 10;
            label2.Text = "Tipo de documento";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(23, 37);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(132, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre completo";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(23, 61);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.MaxLength = 100;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(648, 27);
            txtNombre.TabIndex = 0;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(365, 289);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(31, 20);
            lblRol.TabIndex = 7;
            lblRol.Text = "Rol";
            // 
            // cmbRol
            // 
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(363, 313);
            cmbRol.Margin = new Padding(3, 4, 3, 4);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(308, 28);
            cmbRol.TabIndex = 2;
            // 
            // grpListadoUsuarios
            // 
            grpListadoUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpListadoUsuarios.Controls.Add(dgvUsuariosRegistrados);
            grpListadoUsuarios.Location = new Point(23, 590);
            grpListadoUsuarios.Margin = new Padding(3, 4, 3, 4);
            grpListadoUsuarios.Name = "grpListadoUsuarios";
            grpListadoUsuarios.Padding = new Padding(3, 4, 3, 4);
            grpListadoUsuarios.Size = new Size(1351, 262);
            grpListadoUsuarios.TabIndex = 6;
            grpListadoUsuarios.TabStop = false;
            grpListadoUsuarios.Text = "Usuarios registrados";
            // 
            // dgvUsuariosRegistrados
            // 
            dgvUsuariosRegistrados.AllowUserToAddRows = false;
            dgvUsuariosRegistrados.AllowUserToDeleteRows = false;
            dgvUsuariosRegistrados.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsuariosRegistrados.BackgroundColor = Color.White;
            dgvUsuariosRegistrados.ColumnHeadersHeight = 29;
            dgvUsuariosRegistrados.Columns.AddRange(new DataGridViewColumn[] { colNombre, colTipoDocumento, colNumeroDocumento, colTelefono, colCorreo, colRol, colActivo });
            dgvUsuariosRegistrados.Location = new Point(17, 37);
            dgvUsuariosRegistrados.Margin = new Padding(3, 4, 3, 4);
            dgvUsuariosRegistrados.MultiSelect = false;
            dgvUsuariosRegistrados.Name = "dgvUsuariosRegistrados";
            dgvUsuariosRegistrados.ReadOnly = true;
            dgvUsuariosRegistrados.RowHeadersVisible = false;
            dgvUsuariosRegistrados.RowHeadersWidth = 51;
            dgvUsuariosRegistrados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuariosRegistrados.Size = new Size(1317, 205);
            dgvUsuariosRegistrados.TabIndex = 0;
            dgvUsuariosRegistrados.CellClick += dgvUsuariosRegistrados_CellClick;
            // 
            // colNombre
            // 
            colNombre.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colNombre.DataPropertyName = "nombre";
            colNombre.FillWeight = 565.240662F;
            colNombre.HeaderText = "Nombre completo";
            colNombre.MinimumWidth = 6;
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            colNombre.Width = 350;
            // 
            // colTipoDocumento
            // 
            colTipoDocumento.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colTipoDocumento.DataPropertyName = "tipo_documento";
            colTipoDocumento.FillWeight = 22.4598885F;
            colTipoDocumento.HeaderText = "Tipo de documento";
            colTipoDocumento.MinimumWidth = 6;
            colTipoDocumento.Name = "colTipoDocumento";
            colTipoDocumento.ReadOnly = true;
            colTipoDocumento.Width = 180;
            // 
            // colNumeroDocumento
            // 
            colNumeroDocumento.DataPropertyName = "num_documento";
            colNumeroDocumento.FillWeight = 22.4598885F;
            colNumeroDocumento.HeaderText = "Número de documento";
            colNumeroDocumento.MinimumWidth = 6;
            colNumeroDocumento.Name = "colNumeroDocumento";
            colNumeroDocumento.ReadOnly = true;
            colNumeroDocumento.Width = 226;
            // 
            // colTelefono
            // 
            colTelefono.DataPropertyName = "telefono";
            colTelefono.FillWeight = 22.4598885F;
            colTelefono.HeaderText = "Teléfono";
            colTelefono.MinimumWidth = 6;
            colTelefono.Name = "colTelefono";
            colTelefono.ReadOnly = true;
            colTelefono.Width = 125;
            // 
            // colCorreo
            // 
            colCorreo.DataPropertyName = "email";
            colCorreo.FillWeight = 22.4598885F;
            colCorreo.HeaderText = "Correo electrónico";
            colCorreo.MinimumWidth = 6;
            colCorreo.Name = "colCorreo";
            colCorreo.ReadOnly = true;
            colCorreo.Width = 300;
            // 
            // colRol
            // 
            colRol.DataPropertyName = "rol";
            colRol.FillWeight = 22.4598885F;
            colRol.HeaderText = "Rol";
            colRol.MinimumWidth = 6;
            colRol.Name = "colRol";
            colRol.ReadOnly = true;
            colRol.Width = 125;
            // 
            // colActivo
            // 
            colActivo.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colActivo.DataPropertyName = "estado";
            colActivo.FillWeight = 22.4598885F;
            colActivo.HeaderText = "Activo";
            colActivo.MinimumWidth = 6;
            colActivo.Name = "colActivo";
            colActivo.ReadOnly = true;
            colActivo.Resizable = DataGridViewTriState.True;
            colActivo.SortMode = DataGridViewColumnSortMode.Automatic;
            colActivo.Width = 75;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnNuevo);
            panel1.Controls.Add(btnGuardar);
            panel1.Controls.Add(btnEditar);
            panel1.Controls.Add(btnDesactivar);
            panel1.Controls.Add(btnCancelar);
            panel1.Location = new Point(84, 498);
            panel1.Name = "panel1";
            panel1.Size = new Size(1186, 69);
            panel1.TabIndex = 8;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(238, 20);
            btnNuevo.Margin = new Padding(3, 4, 3, 4);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(94, 29);
            btnNuevo.TabIndex = 6;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(392, 20);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Enabled = false;
            btnEditar.Location = new Point(546, 20);
            btnEditar.Margin = new Padding(3, 4, 3, 4);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(94, 29);
            btnEditar.TabIndex = 8;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnDesactivar
            // 
            btnDesactivar.Enabled = false;
            btnDesactivar.Location = new Point(701, 20);
            btnDesactivar.Margin = new Padding(3, 4, 3, 4);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(94, 29);
            btnDesactivar.TabIndex = 9;
            btnDesactivar.Text = "Desactivar";
            btnDesactivar.UseVisualStyleBackColor = true;
            btnDesactivar.Click += btnDesactivar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(855, 20);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(chkActivo);
            groupBox1.Controls.Add(lblContrasena);
            groupBox1.Controls.Add(lblCorreo);
            groupBox1.Controls.Add(txtContrasena);
            groupBox1.Controls.Add(txtCorreo);
            groupBox1.Controls.Add(lblConfirmarContrasena);
            groupBox1.Controls.Add(txtConfirmarContrasena);
            groupBox1.Controls.Add(lblAyudaContrasena);
            groupBox1.Location = new Point(755, 93);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(579, 373);
            groupBox1.TabIndex = 43;
            groupBox1.TabStop = false;
            groupBox1.Text = "Acceso al sistema";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(170, 178);
            label8.Name = "label8";
            label8.Size = new Size(15, 20);
            label8.TabIndex = 53;
            label8.Text = "*";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(102, 107);
            label7.Name = "label7";
            label7.Size = new Size(15, 20);
            label7.TabIndex = 52;
            label7.Text = "*";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(152, 36);
            label6.Name = "label6";
            label6.Size = new Size(15, 20);
            label6.TabIndex = 51;
            label6.Text = "*";
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Location = new Point(25, 281);
            chkActivo.Margin = new Padding(3, 4, 3, 4);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(73, 24);
            chkActivo.TabIndex = 47;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Location = new Point(25, 108);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(83, 20);
            lblContrasena.TabIndex = 48;
            lblContrasena.Text = "Contraseña";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(24, 37);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(132, 20);
            lblCorreo.TabIndex = 44;
            lblCorreo.Text = "Correo electrónico";
            // 
            // txtContrasena
            // 
            txtContrasena.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtContrasena.Location = new Point(24, 136);
            txtContrasena.Margin = new Padding(3, 4, 3, 4);
            txtContrasena.MaxLength = 128;
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(537, 27);
            txtContrasena.TabIndex = 45;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(24, 61);
            txtCorreo.Margin = new Padding(3, 4, 3, 4);
            txtCorreo.MaxLength = 50;
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(537, 27);
            txtCorreo.TabIndex = 43;
            // 
            // lblConfirmarContrasena
            // 
            lblConfirmarContrasena.AutoSize = true;
            lblConfirmarContrasena.Location = new Point(24, 179);
            lblConfirmarContrasena.Name = "lblConfirmarContrasena";
            lblConfirmarContrasena.Size = new Size(151, 20);
            lblConfirmarContrasena.TabIndex = 49;
            lblConfirmarContrasena.Text = "Confirmar contraseña";
            // 
            // txtConfirmarContrasena
            // 
            txtConfirmarContrasena.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtConfirmarContrasena.Location = new Point(24, 210);
            txtConfirmarContrasena.Margin = new Padding(3, 4, 3, 4);
            txtConfirmarContrasena.MaxLength = 128;
            txtConfirmarContrasena.Name = "txtConfirmarContrasena";
            txtConfirmarContrasena.Size = new Size(537, 27);
            txtConfirmarContrasena.TabIndex = 46;
            txtConfirmarContrasena.UseSystemPasswordChar = true;
            // 
            // lblAyudaContrasena
            // 
            lblAyudaContrasena.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAyudaContrasena.ForeColor = Color.DimGray;
            lblAyudaContrasena.Location = new Point(25, 241);
            lblAyudaContrasena.Name = "lblAyudaContrasena";
            lblAyudaContrasena.Size = new Size(537, 47);
            lblAyudaContrasena.TabIndex = 50;
            lblAyudaContrasena.Text = "Al editar, deja ambos campos vacíos para conservar la contraseña.";
            // 
            // panel2
            // 
            panel2.Controls.Add(lblTitulo);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1397, 76);
            panel2.TabIndex = 44;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(14, 63, 104);
            lblTitulo.Location = new Point(515, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(366, 37);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Administración de usuarios";
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // FrmUsuario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1397, 885);
            Controls.Add(panel2);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Controls.Add(grpDatosUsuario);
            Controls.Add(grpListadoUsuarios);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1140, 851);
            Name = "FrmUsuario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administración de usuarios";
            Load += FrmUsuario_Load;
            grpDatosUsuario.ResumeLayout(false);
            grpDatosUsuario.PerformLayout();
            grpListadoUsuarios.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsuariosRegistrados).EndInit();
            panel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }
        private GroupBox grpDatosUsuario = null!;
        private Label lblNombre = null!;
        private TextBox txtNombre = null!;
        private Label lblRol = null!;
        private ComboBox cmbRol = null!;
        private GroupBox grpListadoUsuarios = null!;
        private DataGridView dgvUsuariosRegistrados = null!;
        private ComboBox cmbTipoDocumento = null!;
        private TextBox txtNumeroDocumento = null!;
        private Label label3 = null!;
        private Label label2 = null!;
        private TextBox txtDireccion = null!;
        private TextBox txtTelefono = null!;
        private Label label5 = null!;
        private Label label4 = null!;
        private Label label1 = null!;
        private Panel panel1 = null!;
        private Button btnNuevo = null!;
        private Button btnGuardar = null!;
        private Button btnEditar = null!;
        private Button btnDesactivar = null!;
        private Button btnCancelar = null!;
        private Label label9 = null!;
        private GroupBox groupBox1 = null!;
        private Label label8 = null!;
        private Label label7 = null!;
        private Label label6 = null!;
        private CheckBox chkActivo = null!;
        private Label lblContrasena = null!;
        private Label lblCorreo = null!;
        private TextBox txtContrasena = null!;
        private TextBox txtCorreo = null!;
        private Label lblConfirmarContrasena = null!;
        private TextBox txtConfirmarContrasena = null!;
        private Label lblAyudaContrasena = null!;
        private Panel panel2 = null!;
        private Label lblTitulo = null!;
        private DataGridViewTextBoxColumn colNombre = null!;
        private DataGridViewTextBoxColumn colTipoDocumento = null!;
        private DataGridViewTextBoxColumn colNumeroDocumento = null!;
        private DataGridViewTextBoxColumn colTelefono = null!;
        private DataGridViewTextBoxColumn colCorreo = null!;
        private DataGridViewTextBoxColumn colRol = null!;
        private DataGridViewCheckBoxColumn colActivo = null!;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1 = null!;
    }
}
