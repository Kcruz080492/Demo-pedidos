using System;
using System.Data;
using System.Net.Mail;
using DemoSistema.Datos;
using DemoSistema.Entidades;


namespace DemoSistema.Negocio
{
    public class NUsuario
    {
        private readonly DUsuarios datos = new DUsuarios();
        public DataTable Listar() => datos.Listar();

        public int Insertar(Usuario usuario, string clave, string confirmar)
        {
            Validar(usuario);
            usuario.Clave = PrepararClave(clave, confirmar, true);
            return datos.Insertar(usuario);
        }

        public int Actualizar(Usuario usuario, string clave, string confirmar)
        {
            ValidarId(usuario.IdUsuario);
            Validar(usuario);
            usuario.Clave = PrepararClave(clave, confirmar, false);
            return datos.Actualizar(usuario);
        }

        public int Desactivar(int idusuario)
        {
            ValidarId(idusuario);
            return datos.Desactivar(idusuario);
        }

        private byte[]? PrepararClave(
            string clave, string confirmar, bool esNuevo)
        {
            if (!esNuevo && clave.Length == 0 && confirmar.Length == 0)
                return null;
            if (clave != confirmar)
                throw new ArgumentException("Las contraseñas no coinciden.");
            return SeguridadClave.CrearHash(clave);
        }

        private void ValidarId(int idusuario)
        {
            if (idusuario <= 0)
                throw new ArgumentException("Seleccione un usuario.");
        }

        private void Validar(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentException("Faltan los datos del usuario.");
            usuario.Nombre = (usuario.Nombre ?? string.Empty).Trim();
            usuario.Correo = (usuario.Correo ?? string.Empty).Trim();
            usuario.TipoDocumento = usuario.TipoDocumento?.Trim();
            usuario.NumeroDocumento = usuario.NumeroDocumento?.Trim();
            usuario.Direccion = usuario.Direccion?.Trim();
            usuario.Telefono = usuario.Telefono?.Trim();
            if (usuario.Nombre.Length == 0 || usuario.Nombre.Length > 100)
                throw new ArgumentException(
                    "Ingrese un nombre de hasta 100 caracteres.");
            if (usuario.Correo.Length > 50 ||
                !MailAddress.TryCreate(usuario.Correo, out var correo) ||
                correo.Address != usuario.Correo)
                throw new ArgumentException("Ingrese un correo válido.");
            if (usuario.IdRol <= 0 ||
                !datos.RolDisponible(usuario.IdRol, usuario.Estado))
                throw new ArgumentException(
                    "Seleccione un rol existente. Para activar una cuenta " +
                    "el rol también debe estar activo.");
            bool tieneTipo = !string.IsNullOrWhiteSpace(usuario.TipoDocumento);
            bool tieneNumero = !string.IsNullOrWhiteSpace(usuario.NumeroDocumento);
            if (tieneTipo != tieneNumero)
                throw new ArgumentException(
                    "Complete tipo y número de documento, o deje ambos vacíos.");
            if (tieneTipo && usuario.TipoDocumento != "DUI" &&
                usuario.TipoDocumento != "NIT" &&
                usuario.TipoDocumento != "Pasaporte")
                throw new ArgumentException("Seleccione un tipo de documento válido.");
            Limite(usuario.TipoDocumento, 20, "tipo de documento");
            Limite(usuario.NumeroDocumento, 20, "número de documento");
            Limite(usuario.Direccion, 70, "dirección");
            Limite(usuario.Telefono, 20, "teléfono");
            foreach (char caracter in usuario.Telefono ?? string.Empty)
                if (!char.IsDigit(caracter) && caracter != '-')
                    throw new ArgumentException("Teléfono: use números y guion.");
        }

        private void Limite(string? valor, int maximo, string campo)
        {
            if ((valor?.Length ?? 0) > maximo)
                throw new ArgumentException(
                    "El campo " + campo + " admite " + maximo + " caracteres.");
        }

        public UsuarioSesion? Autenticar(string correo, string clave)
        {
            correo = (correo ?? string.Empty).Trim();
            if (correo.Length == 0 || correo.Length > 50 ||
                string.IsNullOrEmpty(clave) || clave.Length > 128)
                return null;

            CredencialAcceso? credencial = datos.BuscarParaAcceso(correo);
            if (credencial == null)
                return null;

            if (!credencial.UsuarioActivo || !credencial.RolActivo)
                return null;

            if (!SeguridadClave.Verificar(clave, credencial.ClaveHash))
                return null;

            return new UsuarioSesion
            {
                IdUsuario = credencial.IdUsuario,
                IdRol = credencial.IdRol,
                Nombre = credencial.Nombre,
                Correo = credencial.Correo,
                Rol = credencial.Rol
            };
        }

    }
}
