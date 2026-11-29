using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Data;
using DemoSistema.Negocio;
using DemoSistema.Entidades;

namespace Demo_Sistema
{
    public partial class FrmCategoria : Form
    {
        private readonly NCategoria negocioCategoria = new NCategoria();
        private int idCategoriaSeleccionada = 0;

        public FrmCategoria()
        {
            InitializeComponent();
            dgvCategorias.ReadOnly = true;
            dgvCategorias.AllowUserToAddRows = false;
            dgvCategorias.MultiSelect = false;
            dgvCategorias.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        }

        private void CargarCategorias()
        {
            try
            {
                dgvCategorias.DataSource = negocioCategoria.Listar();
                dgvCategorias.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No fue posible actualizar el listado.\n" + ex.Message,
                    "Consulta de categorías",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmCategoria_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            LimpiarCampos();
        }
        private void LimpiarCampos()
        {
            idCategoriaSeleccionada = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
            chkActivo.Checked = true;
            dgvCategorias.ClearSelection();
            txtNombre.Focus();
        }

        private Categoria LeerCategoria()
        {
            return new Categoria
            {
                Idcategoria = idCategoriaSeleccionada,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Estado = chkActivo.Checked
            };
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (idCategoriaSeleccionada > 0)
            {
                MessageBox.Show(
                    "Usa Editar para modificar o Nuevo para registrar.");
                return;
            }

            try
            {
                int filas = negocioCategoria.Insertar(LeerCategoria());

                if (filas != 1)
                {
                    MessageBox.Show("No se confirmó la inserción.");
                    return;
                }

                MessageBox.Show("La categoría se guardó correctamente.");
                CargarCategorias();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvCategorias.Rows[e.RowIndex];
            if (fila.DataBoundItem is not DataRowView registro) return;

            idCategoriaSeleccionada =
                Convert.ToInt32(registro["idcategoria"]);
            txtNombre.Text = Convert.ToString(registro["nombre"]);
            txtDescripcion.Text = Convert.ToString(registro["descripcion"]);
            chkActivo.Checked = registro["estado"] != DBNull.Value
                && Convert.ToBoolean(registro["estado"]);
        }

        private void MostrarError(Exception ex)
        {
            string mensaje;

            if (ex is ArgumentException)
            {
                mensaje = ex.Message;
            }
            else if (ex is SqlException sql &&
                     (sql.Number == 2601 || sql.Number == 2627))
            {
                mensaje = "Ya existe una categoría con ese nombre.";
            }
            else if (ex is SqlException relacion && relacion.Number == 547)
            {
                mensaje = "La operación incumple una restricción de la base de datos. " +
                          "Si intentabas eliminar, revisa los productos asociados.";
            }
            else
            {
                mensaje = "No fue posible completar la operación.\n" + ex.Message;
            }

            MessageBox.Show(
                mensaje,
                "Gestión de categorías",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idCategoriaSeleccionada <= 0)
            {
                MessageBox.Show("Selecciona la categoría que deseas editar.");
                return;
            }

            try
            {
                int filas = negocioCategoria.Actualizar(LeerCategoria());
                if (filas != 1)
                {
                    MessageBox.Show("No se actualizó. El registro podría no existir.");
                    CargarCategorias();
                    LimpiarCampos();
                    return;
                }

                MessageBox.Show("La categoría se actualizó correctamente.");
                CargarCategorias();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
                if (idCategoriaSeleccionada <= 0)
                {
                    MessageBox.Show("Selecciona la categoría que deseas eliminar.");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Deseas eliminar la categoría seleccionada?",
                    "Confirmar eliminación", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (respuesta != DialogResult.Yes) return;

                try
                {
                    int filas = negocioCategoria.Eliminar(idCategoriaSeleccionada);
                    if (filas != 1)
                    {
                        MessageBox.Show("No se eliminó. El registro podría no existir.");
                        CargarCategorias();
                        LimpiarCampos();
                        return;
                    }

                    MessageBox.Show("La categoría se eliminó correctamente.");
                    CargarCategorias();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MostrarError(ex);
                }
        }
    }
}
