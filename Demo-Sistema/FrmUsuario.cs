using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DemoSistema.Entidades;
using DemoSistema.Negocio;


namespace Demo_Sistema
{
    public partial class FrmUsuario : Form
    {
        private readonly NUsuario negocioUsuario = new NUsuario();
        private readonly NRol negocioRol = new NRol();
        private int idUsuarioSeleccionado = 0;
        public FrmUsuario()
        {
            InitializeComponent();
            dgvUsuariosRegistrados.AutoGenerateColumns = false;
        }

        private void FrmUsuario_Load(object sender, EventArgs e)
        {
            try { CargarRoles(); CargarUsuarios(); LimpiarCampos(); }
            catch (Exception ex) { MostrarError(ex); }

        }

        private void CargarRoles(int idrolActual = 0)
        {
            cmbRol.DataSource = null;
            cmbRol.DisplayMember = "nombre_mostrar";
            cmbRol.ValueMember = "idrol";
            cmbRol.DataSource = negocioRol.ListarParaUsuario(idrolActual);
            cmbRol.SelectedIndex = -1;
        }

        private void CargarUsuarios()
        {
            dgvUsuariosRegistrados.DataSource = negocioUsuario.Listar();
            dgvUsuariosRegistrados.ClearSelection();
            dgvUsuariosRegistrados.CurrentCell = null;
        }

        private void LimpiarCampos()
        {
            idUsuarioSeleccionado = 0;
            txtNombre.Clear();
            cmbTipoDocumento.SelectedIndex = -1;
            txtNumeroDocumento.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            cmbRol.SelectedIndex = -1;
            txtContrasena.Clear();
            txtConfirmarContrasena.Clear();
            chkActivo.Checked = true;
            label7.Visible = true;
            label8.Visible = true;
            lblAyudaContrasena.Text =
                "Use de 12 a 128 caracteres y confirme la contraseña.";
            dgvUsuariosRegistrados.ClearSelection();
            dgvUsuariosRegistrados.CurrentCell = null;
            btnGuardar.Enabled = true;
            btnEditar.Enabled = false;
            btnDesactivar.Enabled = false;
            txtNombre.Focus();
        }
        private Usuario LeerUsuario()
        {
            return new Usuario
            {
                IdUsuario = idUsuarioSeleccionado,
                IdRol = cmbRol.SelectedIndex < 0 ? 0
                    : Convert.ToInt32(cmbRol.SelectedValue),
                Nombre = txtNombre.Text,
                TipoDocumento = cmbTipoDocumento.Text,
                NumeroDocumento = txtNumeroDocumento.Text,
                Direccion = txtDireccion.Text,
                Telefono = txtTelefono.Text,
                Correo = txtCorreo.Text,
                Estado = chkActivo.Checked
            };
        }

        private void GuardarUsuario(bool editar)
        {
            try
            {
                if (editar && idUsuarioSeleccionado <= 0)
                    throw new ArgumentException("Seleccione un usuario.");
                if (!editar && idUsuarioSeleccionado > 0)
                    throw new ArgumentException("Pulse Nuevo o use Editar.");
                Usuario usuario = LeerUsuario();
                int filas = editar
                    ? negocioUsuario.Actualizar(usuario,
                        txtContrasena.Text, txtConfirmarContrasena.Text)
                    : negocioUsuario.Insertar(usuario,
                        txtContrasena.Text, txtConfirmarContrasena.Text);
                if (filas <= 0)
                {
                    MessageBox.Show("No se guardó. El usuario puede no " +
                        "existir o el rol ya no permite activar la cuenta.");
                    return;
                }
                LimpiarCampos();
                MessageBox.Show("Usuario guardado en la base de datos.");
                CargarUsuarios();
                CargarRoles();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void MostrarError(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            string mensaje = ex.Message;
            if (ex is SqlException sql)
                mensaje = sql.Number == 2601 || sql.Number == 2627
                    ? "Ese correo ya pertenece a una cuenta registrada."
                    : "No se completó la operación. Revise la base de datos.";
            MessageBox.Show(mensaje, "Operación no completada",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            try { CargarRoles(); LimpiarCampos(); }
            catch (Exception ex) { MostrarError(ex); }

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarUsuario(false);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            GuardarUsuario(true);
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (idUsuarioSeleccionado <= 0) return;
            if (MessageBox.Show("¿Desea desactivar al usuario seleccionado?",
                "Confirmar", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                if (negocioUsuario.Desactivar(idUsuarioSeleccionado) <= 0)
                {
                    MessageBox.Show("No se cambió la cuenta. Puede no " +
                        "existir o estar ya inactiva.");
                    return;
                }
                LimpiarCampos();
                MessageBox.Show("Usuario desactivado.");
                CargarUsuarios();
                CargarRoles();
            }
            catch (Exception ex) { MostrarError(ex); }

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            try { CargarRoles(); LimpiarCampos(); }
            catch (Exception ex) { MostrarError(ex); }

        }

        private void dgvUsuariosRegistrados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvUsuariosRegistrados.Rows[e.RowIndex].DataBoundItem
                is not DataRowView fila) return;
            try
            {
                int idrol = Convert.ToInt32(fila["idrol"]);
                CargarRoles(idrol);
                cmbRol.SelectedValue = idrol;
                txtNombre.Text = fila["nombre"].ToString();
                cmbTipoDocumento.SelectedItem =
                    fila["tipo_documento"].ToString();
                txtNumeroDocumento.Text = fila["num_documento"].ToString();
                txtDireccion.Text = fila["direccion"].ToString();
                txtTelefono.Text = fila["telefono"].ToString();
                txtCorreo.Text = fila["email"].ToString();
                chkActivo.Checked = Convert.ToBoolean(fila["estado"]);
                txtContrasena.Clear();
                txtConfirmarContrasena.Clear();
                label7.Visible = false;
                label8.Visible = false;
                lblAyudaContrasena.Text = "Al editar, deja ambos campos " +
                    "vacíos para conservar la contraseña.";
                idUsuarioSeleccionado = Convert.ToInt32(fila["idusuario"]);
                btnGuardar.Enabled = false;
                btnEditar.Enabled = true;
                btnDesactivar.Enabled = chkActivo.Checked;
            }
            catch (Exception ex) { MostrarError(ex); }
        }
    }
}
