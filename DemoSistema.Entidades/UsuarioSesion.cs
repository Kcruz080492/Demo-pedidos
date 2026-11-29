using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSistema.Entidades
{
    public class UsuarioSesion
    {
        public int IdUsuario { get; init; }
        public int IdRol { get; init; }
        public string Nombre { get; init; } = string.Empty;
        public string Correo { get; init; } = string.Empty;
        public string Rol { get; init; } = string.Empty;

    }
}
