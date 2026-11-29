using System.Drawing;
using System.Windows.Forms;
#nullable enable annotations

namespace Demo_Sistema
{
    partial class FrmRol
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
            grpDatosRol = new GroupBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            chkActivo = new CheckBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            grpListadoRoles = new GroupBox();
            dgvRoles = new DataGridView();
            colNombre = new DataGridViewTextBoxColumn();
            colDescripcion = new DataGridViewTextBoxColumn();
            colActivo = new DataGridViewCheckBoxColumn();
            panel1 = new Panel();
            lblTitulo = new Label();
            panel2 = new Panel();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEditar = new Button();
            btnDesactivar = new Button();
            btnCancelar = new Button();
            grpDatosRol.SuspendLayout();
            grpListadoRoles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRoles).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // grpDatosRol
            // 
            grpDatosRol.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpDatosRol.Controls.Add(lblNombre);
            grpDatosRol.Controls.Add(txtNombre);
            grpDatosRol.Controls.Add(chkActivo);
            grpDatosRol.Controls.Add(lblDescripcion);
            grpDatosRol.Controls.Add(txtDescripcion);
            grpDatosRol.Location = new Point(23, 101);
            grpDatosRol.Margin = new Padding(3, 4, 3, 4);
            grpDatosRol.Name = "grpDatosRol";
            grpDatosRol.Padding = new Padding(3, 4, 3, 4);
            grpDatosRol.Size = new Size(983, 189);
            grpDatosRol.TabIndex = 0;
            grpDatosRol.TabStop = false;
            grpDatosRol.Text = "Datos del rol";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(23, 37);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(111, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre del rol";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(23, 69);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.MaxLength = 30;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(377, 27);
            txtNombre.TabIndex = 0;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Location = new Point(23, 140);
            chkActivo.Margin = new Padding(3, 4, 3, 4);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(73, 24);
            chkActivo.TabIndex = 2;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(446, 37);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(87, 20);
            lblDescripcion.TabIndex = 3;
            lblDescripcion.Text = "Descripción";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescripcion.Location = new Point(446, 61);
            txtDescripcion.Margin = new Padding(3, 4, 3, 4);
            txtDescripcion.MaxLength = 255;
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(502, 74);
            txtDescripcion.TabIndex = 1;
            // 
            // grpListadoRoles
            // 
            grpListadoRoles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpListadoRoles.Controls.Add(dgvRoles);
            grpListadoRoles.Location = new Point(23, 427);
            grpListadoRoles.Margin = new Padding(3, 4, 3, 4);
            grpListadoRoles.Name = "grpListadoRoles";
            grpListadoRoles.Padding = new Padding(3, 4, 3, 4);
            grpListadoRoles.Size = new Size(983, 387);
            grpListadoRoles.TabIndex = 6;
            grpListadoRoles.TabStop = false;
            grpListadoRoles.Text = "Roles registrados";
            // 
            // dgvRoles
            // 
            dgvRoles.AllowUserToAddRows = false;
            dgvRoles.AllowUserToDeleteRows = false;
            dgvRoles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoles.BackgroundColor = Color.White;
            dgvRoles.ColumnHeadersHeight = 29;
            dgvRoles.Columns.AddRange(new DataGridViewColumn[] { colNombre, colDescripcion, colActivo });
            dgvRoles.Location = new Point(17, 37);
            dgvRoles.Margin = new Padding(3, 4, 3, 4);
            dgvRoles.MultiSelect = false;
            dgvRoles.Name = "dgvRoles";
            dgvRoles.ReadOnly = true;
            dgvRoles.RowHeadersVisible = false;
            dgvRoles.RowHeadersWidth = 51;
            dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoles.Size = new Size(949, 329);
            dgvRoles.TabIndex = 0;
            dgvRoles.CellClick += dgvRoles_CellClick;
            // 
            // colNombre
            // 
            colNombre.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colNombre.DataPropertyName = "nombre";
            colNombre.FillWeight = 10.6730242F;
            colNombre.HeaderText = "Nombre del rol";
            colNombre.MinimumWidth = 6;
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            colNombre.Width = 350;
            // 
            // colDescripcion
            // 
            colDescripcion.DataPropertyName = "descripcion";
            colDescripcion.FillWeight = 160.984741F;
            colDescripcion.HeaderText = "Descripción";
            colDescripcion.MinimumWidth = 6;
            colDescripcion.Name = "colDescripcion";
            colDescripcion.ReadOnly = true;
            // 
            // colActivo
            // 
            colActivo.DataPropertyName = "estado";
            colActivo.FillWeight = 128.342239F;
            colActivo.HeaderText = "Activo";
            colActivo.MinimumWidth = 6;
            colActivo.Name = "colActivo";
            colActivo.ReadOnly = true;
            colActivo.Resizable = DataGridViewTriState.True;
            colActivo.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblTitulo);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1029, 81);
            panel1.TabIndex = 7;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(14, 63, 104);
            lblTitulo.Location = new Point(353, 22);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(322, 37);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Administración de roles";
            // 
            // panel2
            // 
            panel2.Controls.Add(btnNuevo);
            panel2.Controls.Add(btnGuardar);
            panel2.Controls.Add(btnEditar);
            panel2.Controls.Add(btnDesactivar);
            panel2.Controls.Add(btnCancelar);
            panel2.Location = new Point(41, 308);
            panel2.Name = "panel2";
            panel2.Size = new Size(930, 88);
            panel2.TabIndex = 8;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(46, 30);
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
            btnGuardar.Location = new Point(219, 30);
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
            btnEditar.Location = new Point(397, 30);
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
            btnDesactivar.Location = new Point(578, 30);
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
            btnCancelar.Location = new Point(790, 30);
            btnCancelar.Margin = new Padding(3, 4, 3, 4);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmRol
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1029, 847);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(grpDatosRol);
            Controls.Add(grpListadoRoles);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(912, 758);
            Name = "FrmRol";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administración de roles";
            Load += FrmRol_Load;
            grpDatosRol.ResumeLayout(false);
            grpDatosRol.PerformLayout();
            grpListadoRoles.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRoles).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }
        private GroupBox grpDatosRol = null!;
        private Label lblNombre = null!;
        private TextBox txtNombre = null!;
        private Label lblDescripcion = null!;
        private TextBox txtDescripcion = null!;
        private CheckBox chkActivo = null!;
        private GroupBox grpListadoRoles = null!;
        private DataGridView dgvRoles = null!;
        private Panel panel1 = null!;
        private Label lblTitulo = null!;
        private Panel panel2 = null!;
        private Button btnNuevo = null!;
        private Button btnGuardar = null!;
        private Button btnEditar = null!;
        private Button btnDesactivar = null!;
        private Button btnCancelar = null!;
        private DataGridViewTextBoxColumn colNombre = null!;
        private DataGridViewTextBoxColumn colDescripcion = null!;
        private DataGridViewCheckBoxColumn colActivo = null!;
    }
}
