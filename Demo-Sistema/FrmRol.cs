using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DemoSistema.Entidades;
using DemoSistema.Negocio;


namespace Demo_Sistema
{
    public partial class FrmRol : Form
    {
        private readonly NRol negocioRol = new NRol();
        private int idRolSeleccionado = 0;

        public FrmRol()
        {
            InitializeComponent();
            dgvRoles.AutoGenerateColumns = false;


        }

        private void FrmRol_Load(object sender, EventArgs e)
        {
            try { CargarRoles(); LimpiarCampos(); }
            catch (Exception ex) { MostrarError(ex); }

        }

        private void CargarRoles()
        {
            dgvRoles.DataSource = negocioRol.Listar();
            dgvRoles.ClearSelection();
            dgvRoles.CurrentCell = null;
        }

        private void LimpiarCampos()
        {
            idRolSeleccionado = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
            chkActivo.Checked = true;
            dgvRoles.ClearSelection();
            dgvRoles.CurrentCell = null;
            btnGuardar.Enabled = true;
            btnEditar.Enabled = false;
            btnDesactivar.Enabled = false;
            txtNombre.Focus();
        }
        private void GuardarRol(bool editar)
        {
            try
            {
                if (editar && idRolSeleccionado <= 0)
                    throw new ArgumentException("Seleccione un rol.");
                if (!editar && idRolSeleccionado > 0)
                    throw new ArgumentException("Pulse Nuevo o use Editar.");
                Rol rol = new Rol
                {
                    IdRol = idRolSeleccionado,
                    Nombre = txtNombre.Text,
                    Descripcion = txtDescripcion.Text,
                    Estado = chkActivo.Checked
                };
                int filas = editar ? negocioRol.Actualizar(rol)
                                   : negocioRol.Insertar(rol);
                if (filas <= 0)
                {
                    MessageBox.Show("No se modificó el rol. Puede no existir " +
                        "o tener usuarios activos que impiden desactivarlo.");
                    return;
                }
                LimpiarCampos();
                MessageBox.Show("El rol fue guardado en la base de datos.");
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
                    ? "Ese nombre de rol ya está registrado."
                    : "No se completó la operación. Revise la base de datos.";
            MessageBox.Show(mensaje, "Operación no completada",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarRol(false);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            GuardarRol(true);
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (idRolSeleccionado <= 0) return;
            if (MessageBox.Show("¿Desea desactivar el rol seleccionado?",
                "Confirmar", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                if (negocioRol.Desactivar(idRolSeleccionado) <= 0)
                {
                    MessageBox.Show("No se desactivó. Revise si el rol ya " +
                        "está inactivo o tiene usuarios activos asignados.");
                    return;
                }
                LimpiarCampos();
                MessageBox.Show("Rol desactivado.");
                CargarRoles();
            }
            catch (Exception ex) { MostrarError(ex); }

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dgvRoles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvRoles.Rows[e.RowIndex].DataBoundItem
                is not DataRowView fila) return;
            idRolSeleccionado = Convert.ToInt32(fila["idrol"]);
            txtNombre.Text = fila["nombre"].ToString();
            txtDescripcion.Text = fila["descripcion"].ToString();
            chkActivo.Checked = Convert.ToBoolean(fila["estado"]);
            btnGuardar.Enabled = false;
            btnEditar.Enabled = true;
            btnDesactivar.Enabled = chkActivo.Checked;

        }
    }
}
