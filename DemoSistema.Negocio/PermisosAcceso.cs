using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoSistema.Entidades;

namespace DemoSistema.Negocio
{
    public static class PermisosAcceso
    {
        public static bool PuedeAdministrarSeguridad(UsuarioSesion sesion)
        {
            return string.Equals(
                sesion.Rol.Trim(), "Administrador",
                StringComparison.OrdinalIgnoreCase);
        }

    }
}
