using System;
using System.Data;
using DemoSistema.Datos;
using DemoSistema.Entidades;


namespace DemoSistema.Negocio
{
    public class NRol
    {
        private readonly DRol datos = new DRol();
        public DataTable Listar() => datos.Listar();

        public DataTable ListarParaUsuario(int idrolActual = 0)
        {
            if (idrolActual < 0)
                throw new ArgumentException("El identificador no es válido.");
            return datos.ListarParaUsuario(idrolActual);
        }

        public int Insertar(Rol rol)
        {
            Validar(rol);
            return datos.Insertar(rol);
        }

        public int Actualizar(Rol rol)
        {
            Validar(rol);
            ValidarId(rol.IdRol);
            return datos.Actualizar(rol);
        }

        public int Desactivar(int idrol)
        {
            ValidarId(idrol);
            return datos.Desactivar(idrol);
        }

        private void ValidarId(int idrol)
        {
            if (idrol <= 0)
                throw new ArgumentException("Seleccione un rol del listado.");
        }

        private void Validar(Rol rol)
        {
            if (rol == null)
                throw new ArgumentException("Faltan los datos del rol.");
            rol.Nombre = (rol.Nombre ?? string.Empty).Trim();
            rol.Descripcion = rol.Descripcion?.Trim();
            if (rol.Nombre.Length == 0 || rol.Nombre.Length > 30)
                throw new ArgumentException(
                    "Ingrese un nombre de rol de hasta 30 caracteres.");
            if ((rol.Descripcion?.Length ?? 0) > 255)
                throw new ArgumentException(
                    "La descripción admite 255 caracteres.");
        }

    }
}
