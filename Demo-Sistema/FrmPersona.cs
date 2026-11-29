using System;
using System.Data;
using DemoSistema.Entidades;
using DemoSistema.Negocio;
using Microsoft.Data.SqlClient;


namespace Demo_Sistema
{
    public partial class FrmPersona : Form
    {
    private readonly NPersona negocioPersona = new NPersona();
    private int idPersonaSeleccionada = 0;
        public FrmPersona()
        {
            InitializeComponent();
            dgvPersonas.AutoGenerateColumns = false;
            dgvPersonas.ReadOnly = true;
            dgvPersonas.AllowUserToAddRows = false;
            dgvPersonas.MultiSelect = false;
            dgvPersonas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            colTipoPersona.DataPropertyName = "tipo_persona";
            colNombre.DataPropertyName = "nombre";
            colTipoDocumento.DataPropertyName = "tipo_documento";
            colNumeroDocumento.DataPropertyName = "num_documento";
            colDireccion.DataPropertyName = "direccion";
            colTelefono.DataPropertyName = "telefono";
            colCorreo.DataPropertyName = "email";
            txtNombre.MaxLength = 100;
            txtNumeroDocumento.MaxLength = 20;
            txtDireccion.MaxLength = 70;
            txtTelefono.MaxLength = 20;
            txtCorreo.MaxLength = 50;
            cmbTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void FrmPersona_Load(object sender, EventArgs e)
        {
            try
            {
                CargarPersonas();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }

        }

        private void LimpiarCampos()
        {
            idPersonaSeleccionada = 0;
            rdbCliente.Checked = true;
            txtNombre.Clear();
            cmbTipoDocumento.SelectedIndex = -1;
            txtNumeroDocumento.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();

            dgvPersonas.ClearSelection();
            dgvPersonas.CurrentCell = null;
            btnGuardar.Enabled = true;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            txtNombre.Focus();
        }

        private string ObtenerTipoPersona()
        {
            if (rdbCliente.Checked)
            {
                return "Cliente";
            }

            if (rdbProveedor.Checked)
            {
                return "Proveedor";
            }

            return string.Empty;
        }

        private bool ValidarCampos()
        {
            if (!rdbCliente.Checked && !rdbProveedor.Checked)
            {
                MessageBox.Show(
                    "Seleccione el tipo de persona.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                rdbCliente.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show(
                    "Ingrese el nombre o razón social.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (cmbTipoDocumento.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Seleccione el tipo de documento.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbTipoDocumento.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNumeroDocumento.Text))
            {
                MessageBox.Show(
                    "Ingrese el número de documento.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNumeroDocumento.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show(
                    "Ingrese el número de teléfono.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtCorreo.Text) &&
                (!txtCorreo.Text.Contains("@") ||
                 !txtCorreo.Text.Contains(".")))
            {
                MessageBox.Show(
                    "Ingrese un correo electrónico válido.",
                    "Formato incorrecto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtCorreo.Focus();
                return false;
            }

            return true;
        }

        private void dgvPersonas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           if (e.RowIndex < 0) return;
           if (dgvPersonas.Rows[e.RowIndex].DataBoundItem
           is not DataRowView fila) return;

            string tipoPersona = fila["tipo_persona"].ToString() ?? string.Empty;
            rdbCliente.Checked = tipoPersona == "Cliente";
            rdbProveedor.Checked = tipoPersona == "Proveedor";
            txtNombre.Text = fila["nombre"].ToString();
            cmbTipoDocumento.SelectedItem = fila["tipo_documento"].ToString();
            txtNumeroDocumento.Text = fila["num_documento"].ToString();
            txtDireccion.Text = fila["direccion"].ToString();
            txtTelefono.Text = fila["telefono"].ToString();
            txtCorreo.Text = fila["email"].ToString();
            idPersonaSeleccionada = Convert.ToInt32(fila["idpersona"]);
            btnGuardar.Enabled = false;
            btnEditar.Enabled = true;
            btnEliminar.Enabled = true;
            btnCancelar.Enabled = true;

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idPersonaSeleccionada <= 0)
            {
                MessageBox.Show("Seleccione la persona que desea editar.");
                return;
            }
            if (!ValidarCampos()) return;
            try
            {
                int filas = negocioPersona.Actualizar(LeerPersona());
                if (filas <= 0)
                {
                    MessageBox.Show("El registro ya no existe. Vuelva a abrir Persona.");
                    return;
                }
                LimpiarCampos();
                MessageBox.Show("La persona fue actualizada en la base de datos.");
                CargarPersonas();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idPersonaSeleccionada <= 0)
            {
                MessageBox.Show("Seleccione la persona que desea eliminar.");
                return;
            }
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar la persona seleccionada?",
                "Confirmar eliminación", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;
            try
            {
                int filas = negocioPersona.Eliminar(idPersonaSeleccionada);
                if (filas <= 0)
                {
                    MessageBox.Show("El registro ya no existe. Vuelva a abrir Persona.");
                    return;
                }
                LimpiarCampos();
                MessageBox.Show("La persona fue eliminada de la base de datos.");
                CargarPersonas();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }

        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            bool esControl = char.IsControl(e.KeyChar);
            bool esNumero = char.IsDigit(e.KeyChar);
            bool esGuion = e.KeyChar == '-';

            if (!esControl && !esNumero && !esGuion)
            {
                e.Handled = true;
            }

        }

        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (idPersonaSeleccionada > 0)
            {
                MessageBox.Show("Use Editar o pulse Nuevo para otro registro.");
                return;
            }
            if (!ValidarCampos()) return;
            try
            {
                int filas = negocioPersona.Insertar(LeerPersona());
                if (filas <= 0)
                {
                    MessageBox.Show("No se insertó la persona.");
                    return;
                }
                LimpiarCampos();
                MessageBox.Show("La persona fue guardada en la base de datos.");
                CargarPersonas();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }

        }
        private void CargarPersonas()
        {
            dgvPersonas.DataSource = negocioPersona.Listar();
            dgvPersonas.ClearSelection();
            dgvPersonas.CurrentCell = null;
        }

        private Persona LeerPersona()
        {
            return new Persona
            {
                IdPersona = idPersonaSeleccionada,
                TipoPersona = ObtenerTipoPersona(),
                Nombre = txtNombre.Text.Trim(),
                TipoDocumento = cmbTipoDocumento.Text,
                NumeroDocumento = txtNumeroDocumento.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Correo = txtCorreo.Text.Trim()
            };
        }

        private void MostrarError(Exception ex)
        {
            string mensaje = ex.Message;
            if (ex is SqlException sql)
            {
                if (sql.Number == 547)
                    mensaje = "No puede eliminar esta persona porque tiene " +
                        "compras o pedidos relacionados.";
                else if (sql.Number == 2601 || sql.Number == 2627)
                    mensaje = "Un dato ya existe y debe ser único.";
                else
                    mensaje = "No fue posible completar la operación. " +
                        "Revise la conexión y el esquema de la base.";
            }
            System.Diagnostics.Debug.WriteLine(ex);
            MessageBox.Show(mensaje, "Operación no completada",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


    }
}
