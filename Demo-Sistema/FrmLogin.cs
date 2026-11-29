using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using Microsoft.Data.SqlClient;
using DemoSistema.Entidades;
using DemoSistema.Negocio;


namespace Demo_Sistema
{
    public partial class FrmLogin : Form
    {
        private readonly NUsuario negocioUsuario = new NUsuario();
        public FrmLogin()
        {
            InitializeComponent();
            label1.Text = "Correo";
            txtUsuario.MaxLength = 50;
            txtContrasena.MaxLength = 128;
            AcceptButton = BtnIngresar;
        }

        private async void BtnIngresar_Click(object sender, EventArgs e)
        {
            string correo = txtUsuario.Text.Trim();
            string clave = txtContrasena.Text;


            if (string.IsNullOrWhiteSpace(correo))
            {
                MessageBox.Show(
                    "Ingrese su correo.","Campo obligatorio", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }

            //Luego validar la contraseña
            if (string.IsNullOrWhiteSpace(clave))
            {
                MessageBox.Show(
                    "Debe de ingresar la contraseña.", "Campo obligatorio",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtContrasena.Focus();
                return;
            }
            BtnIngresar.Enabled = false;
            UseWaitCursor = true;
            UsuarioSesion? sesion;
            try
            {
                // Se copian los textos antes de salir del hilo de la interfaz.
                sesion = await Task.Run(
                    () => negocioUsuario.Autenticar(correo, clave));
            }
            catch (Exception ex) when (
                ex is SqlException ||
                ex is ConfigurationErrorsException ||
                ex is InvalidOperationException)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                MessageBox.Show(
                    "No fue posible consultar el acceso. " +
                    "Revise la conexión y la configuración del sistema.",
                    "Acceso no disponible", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            finally
            {
                clave = string.Empty;
                txtContrasena.Clear();
                UseWaitCursor = false;
                BtnIngresar.Enabled = true;
            }

            // Si se cerró el login mientras se consultaba, no abrir otra ventana.
            if (IsDisposed || Disposing)
                return;

            if (sesion == null)
            {
                MessageBox.Show(
                    "No fue posible iniciar sesión. " +
                    "Verifique sus credenciales o consulte al administrador.",
                    "Acceso denegado", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtContrasena.Focus();
                return;
            }

            using (FrmPrincipal principal = new FrmPrincipal(sesion))
            {
                Hide();
                DialogResult resultado = principal.ShowDialog();
                if (resultado == DialogResult.Abort)
                {
                    Close();
                    return;
                }
            }

            // La próxima autenticación creará otra sesión y otro FrmPrincipal.
            txtUsuario.Clear();
            txtContrasena.Clear();
            Show();
            txtUsuario.Focus();
        }
    }
}
