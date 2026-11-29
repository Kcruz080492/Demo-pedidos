
using DemoSistema.Entidades;
using DemoSistema.Negocio;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Demo_Sistema
{
    public partial class FrmProducto : Form
    {
        //2-Objetos y variables del formulario
        private readonly NProducto negocioProducto = new NProducto();
        private readonly NCategoria negocioCategoria = new NCategoria();

        private int idProductoSeleccionado = 0;

        // Nombre de la imagen que ya está guardado en la BD.
        private string? nombreImagenActual;

        // Imagen elegida por el usuario, pendiente de guardar.
        private string? rutaImagenSeleccionada;

        private readonly string carpetaImagenes = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "DemoSistema",
            "ImagenesProductos");

        //3 Constructor de fomulario
        public FrmProducto()
        {
            InitializeComponent();

            dgvProductos.AutoGenerateColumns = false;
            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.MultiSelect = false;
            dgvProductos.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

            // Utilizamos las columnas que ya existen en el diseñador.
            dgvProductos.Columns["Codigo"].DataPropertyName = "codigo";
            dgvProductos.Columns["Nombre"].DataPropertyName = "nombre";
            dgvProductos.Columns["Descripcion"].DataPropertyName = "descripcion";
            dgvProductos.Columns["Categoria"].DataPropertyName = "categoria";
            dgvProductos.Columns["Precio"].DataPropertyName = "precio_venta";
            dgvProductos.Columns["Existencia"].DataPropertyName = "stock";
            dgvProductos.Columns["Activo"].DataPropertyName = "estado";

            dgvProductos.Columns["Precio"]
                .DefaultCellStyle.Format = "N2";

            dgvProductos.Columns["Activo"]
                .DefaultCellStyle.NullValue = false;

            txtCodigo.MaxLength = 50;
            txtNombre.MaxLength = 100;
            txtDescripcion.MaxLength = 255;

            // Límites compatibles con decimal(11,2) e integer.
            nudPrecio.Maximum = 999999999.99m;
            nudStock.Maximum = int.MaxValue;

            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.Items.Clear();

            // Este evento aún no estaba conectado en el diseñador.
            btnCancelar.Click += btnCancelar_Click;

            btnGuardar.Enabled = false;
            btnEliminar.Enabled = false;

        }

        //4
        private void FrmProducto_Load(object sender, EventArgs e)
        {
            try
            {
                CargarCategorias();
                CargarFiltroCategorias();
                CargarProductos();
                LimpiarCampos();

                btnGuardar.Enabled = true;
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        //5
        private void CargarCategorias()
        {
            cboCategoria.DisplayMember = "nombre";
            cboCategoria.ValueMember = "idcategoria";
            cboCategoria.DataSource = negocioCategoria.Listar();
            cboCategoria.SelectedIndex = -1;
        }

        //6
        private void CargarProductos()
        {
            DataTable tabla = negocioProducto.Listar();

            dgvProductos.DataSource = tabla;
            // El listado general muestra todas las categorías.
            cboFiltroCategoria.SelectedIndex = -1;

            dgvProductos.ClearSelection();
            dgvProductos.CurrentCell = null;
        }

        //7
        private void txtCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar)
                && !char.IsLetterOrDigit(e.KeyChar)
                && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        //8
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show(
                    "Ingrese el código del producto.",
                    "Dato obligatorio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtCodigo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show(
                    "Ingrese el nombre del producto.",
                    "Dato obligatorio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNombre.Focus();
                return false;
            }

            if (cboCategoria.SelectedIndex == -1 || cboCategoria.SelectedValue == null)
            {
                MessageBox.Show(
                    "Seleccione una categoría.",
                    "Dato obligatorio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cboCategoria.Focus();
                return false;
            }

            if (nudPrecio.Value <= 0)
            {
                MessageBox.Show(
                    "El precio debe ser mayor que cero.",
                    "Precio no válido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                nudPrecio.Focus();
                return false;
            }

            if (nudStock.Value < 0)
            {
                MessageBox.Show(
                    "La existencia no puede ser un valor negativo.",
                    "Existencia no válida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                nudStock.Focus();
                return false;
            }

            return true;
        }

        //9
        private void btnGuardar_Click(object sender, EventArgs e)
        {

            if (!ValidarCampos())
            {
                return;//detiene la ejecución del evento.
            }

            string? imagenNueva = null;
            bool guardadoEnBd = false;

            try
            {
                Producto producto = new Producto
                {
                    IdProducto = idProductoSeleccionado,
                    IdCategoria = Convert.ToInt32(cboCategoria.SelectedValue),
                    Codigo = txtCodigo.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    PrecioVenta = nudPrecio.Value,
                    Stock = Convert.ToInt32(nudStock.Value),
                    Estado = chkActivo.Checked,
                    Imagen = nombreImagenActual
                };

                if (rutaImagenSeleccionada != null)
                {
                    imagenNueva = GuardarImagenSeleccionada();
                    producto.Imagen = imagenNueva;
                }

                bool esNuevo = idProductoSeleccionado == 0;

                int filas = esNuevo
                    ? negocioProducto.Insertar(producto)
                    : negocioProducto.Actualizar(producto);

                if (filas == 0)
                {
                    MessageBox.Show(
                        "No se guardaron cambios. El producto podría "
                        + "haber sido eliminado por otro usuario.");

                    return;
                }

                guardadoEnBd = true;

                // Restablecemos el formulario antes de recargar.
                LimpiarCampos();

                MessageBox.Show(
                    esNuevo
                        ? "Producto registrado correctamente."
                        : "Producto actualizado correctamente.",
                    "Operación completada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                try
                {
                    CargarProductos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Los cambios se guardaron, pero no fue posible "
                        + "actualizar el listado.\n\n" + ex.Message,
                        "Listado pendiente de actualizar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }

            finally
            {
                // Si SQL rechazó la operación, quitamos la copia nueva.
                if (!guardadoEnBd && imagenNueva != null)
                {
                    try
                    {
                        File.Delete(
                            Path.Combine(carpetaImagenes, imagenNueva));
                    }
                    catch
                    {
                        // No ocultar el error original del guardado.
                    }
                }
            }
        }

        //10
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvProductos.Rows[e.RowIndex];

            if (fila.DataBoundItem is not DataRowView registro)
                return;

            try
            {
                // Evita conservar un ID anterior si falla la lectura.
                idProductoSeleccionado = 0;
                btnEliminar.Enabled = false;

                txtCodigo.Text = registro["codigo"].ToString() ?? "";
                txtNombre.Text = registro["nombre"].ToString() ?? "";
                txtDescripcion.Text =
                    registro["descripcion"].ToString() ?? "";

                cboCategoria.SelectedValue =
                    Convert.ToInt32(registro["idcategoria"]);

                nudPrecio.Value =
                    Convert.ToDecimal(registro["precio_venta"]);

                nudStock.Value =
                    Convert.ToDecimal(registro["stock"]);

                chkActivo.Checked =
                    registro["estado"] != DBNull.Value
                    && Convert.ToBoolean(registro["estado"]);

                nombreImagenActual =
                    registro["imagen"] == DBNull.Value
                        ? null
                        : registro["imagen"].ToString();

                rutaImagenSeleccionada = null;

                MostrarImagen(
                    string.IsNullOrWhiteSpace(nombreImagenActual)
                        ? null
                        : Path.Combine(
                            carpetaImagenes, nombreImagenActual));

                // Se asigna al terminar de cargar el registro.
                idProductoSeleccionado =
                    Convert.ToInt32(registro["idproducto"]);

                btnGuardar.Text = "Actualizar";
                btnEliminar.Enabled = true;
            }
            catch (Exception ex)
            {
                LimpiarCampos();
                MostrarError(ex);
            }

        }

        //11
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado <= 0)
            {
                MessageBox.Show(
                    "Seleccioe el producto que desea eliminar",
                    "Producto no seleccionado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            DialogResult respuesta = MessageBox.Show(
                $"¿Desea eliminar el producto {txtNombre.Text}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;
            try
            {
                int filas = negocioProducto.Eliminar(
                    idProductoSeleccionado);

                if (filas == 0)
                {
                    MessageBox.Show(
                        "El producto ya no existe en la base de datos.");
                    LimpiarCampos();
                    CargarProductos();
                    return;
                }

                LimpiarCampos();

                MessageBox.Show(
                    "El producto fue eliminado correctamente",
                    "Eliminacion completada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                try
                {
                    CargarProductos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                           "El producto se eliminó, pero no fue posible "
                           + "actualizar el listado.\n\n" + ex.Message,
                           "Listado pendiente de actualizar",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        //12
        private void btnSeleccionarImagen_Click(object sender, EventArgs e)
        {
            ofdImagenProducto.Title = "Seleccione una imagen del producto";
            ofdImagenProducto.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";
            ofdImagenProducto.Multiselect = false;
            ofdImagenProducto.CheckFileExists = true;

            if (ofdImagenProducto.ShowDialog() != DialogResult.OK)
                return;
            try
            {
                MostrarImagen(ofdImagenProducto.FileName);
                rutaImagenSeleccionada =
                ofdImagenProducto.FileName;
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }

        //13
        private void MostrarImagen(string? ruta)
        {
            Image? imagenNueva = null;

            if (!string.IsNullOrWhiteSpace(ruta) && File.Exists(ruta))
            {
                // La copia evita mantener bloqueado el archivo original.
                using (Image original = Image.FromFile(ruta))
                {
                    imagenNueva = new Bitmap(original);
                }
            }
            Image? anterior = pbImagenProducto.Image;
            pbImagenProducto.Image = imagenNueva;
            anterior?.Dispose();
        }

        //14
        private string GuardarImagenSeleccionada()
        {
            Directory.CreateDirectory(carpetaImagenes);

            // 16 caracteres + ".png" = 20 caracteres.
            string nombre = Guid.NewGuid()
                .ToString("N")
                .Substring(0, 16) + ".png";

            string destino = Path.Combine(carpetaImagenes, nombre);

            using (Image original =
                Image.FromFile(rutaImagenSeleccionada!))
            using (Bitmap copia = new Bitmap(original))
            {
                copia.Save(destino, ImageFormat.Png);
            }

            return nombre;
        }

        //15
        private void LimpiarCampos()
        {
            idProductoSeleccionado = 0;
            nombreImagenActual = null;
            rutaImagenSeleccionada = null;

            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();

            cboCategoria.SelectedIndex = -1;
            nudPrecio.Value = 0;
            nudStock.Value = 0;
            chkActivo.Checked = true;

            MostrarImagen(null);

            dgvProductos.ClearSelection();
            dgvProductos.CurrentCell = null;

            btnGuardar.Text = "Guardar";
            btnEliminar.Enabled = false;

            txtCodigo.Focus();
        }

        private bool ConfirmarCambioDeListado()
        {
            bool hayDatosEnFormulario =
                idProductoSeleccionado > 0 ||
                !string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                !string.IsNullOrWhiteSpace(txtNombre.Text) ||
                !string.IsNullOrWhiteSpace(txtDescripcion.Text) ||
                cboCategoria.SelectedIndex >= 0 ||
                nudPrecio.Value != 0 ||
                nudStock.Value != 0 ||
                !chkActivo.Checked ||
                rutaImagenSeleccionada != null;

            if (!hayDatosEnFormulario)
                return true;

            DialogResult respuesta = MessageBox.Show(
                "Al cambiar el listado se limpiarán los campos del producto. "
                + "Los cambios que no haya guardado se descartarán.\n\n"
                + "¿Desea continuar?",
                "Cambiar listado",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            return respuesta == DialogResult.Yes;
        }

        //16
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            try
            {
                LimpiarCampos();

                // Incluye categorías creadas desde otro formulario.
                CargarCategorias();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }
        }
        //17
        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        //18
        private void MostrarError(Exception ex)
        {
            string mensaje;

            if (ex is SqlException sql && sql.Number == 547)
            {
                mensaje =
                    "No se pudo completar la operación porque existen "
                    + "datos relacionados. Verifique que la categoría "
                    + "exista y que el producto no tenga compras "
                    + "o pedidos asociados.";
            }
            else if (ex is SqlException duplicado
                && (duplicado.Number == 2601
                    || duplicado.Number == 2627))
            {
                mensaje =
                    "Ya existe un registro con un valor que debe ser "
                    + "único. Revise el nombre del producto.";
            }
            else
            {
                mensaje = ex.Message;
            }

            MessageBox.Show(
                mensaje,
                "No se pudo completar la operación",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        //19
        private void CargarFiltroCategorias()
        {
            cboFiltroCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroCategoria.DisplayMember = "nombre";
            cboFiltroCategoria.ValueMember = "idcategoria";
            cboFiltroCategoria.DataSource = negocioCategoria.Listar();
            cboFiltroCategoria.SelectedIndex = -1;
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void cboFiltroCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnFiltrarCategoria_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboFiltroCategoria.SelectedIndex < 0 ||
                    cboFiltroCategoria.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Seleccione una categoría para filtrar.");

                    return;
                }

                if (!ConfirmarCambioDeListado())
                    return;

                int idCategoria = Convert.ToInt32(
                    cboFiltroCategoria.SelectedValue);

                // Consultamos antes de limpiar los campos.
                DataTable tabla =
                    negocioProducto.ListarPorCategoria(idCategoria);

                dgvProductos.DataSource = tabla;

                // Restablece el identificador y los campos del producto.
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }

        }

        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ConfirmarCambioDeListado())
                    return;

                CargarProductos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MostrarError(ex);
            }

        }
    }
}