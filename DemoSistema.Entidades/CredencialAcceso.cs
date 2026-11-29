using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSistema.Entidades
{
    public class CredencialAcceso
    {
        public int IdUsuario { get; set; }
        public int IdRol { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public byte[] ClaveHash { get; set; } = Array.Empty<byte>();
        public bool UsuarioActivo { get; set; }
        public bool RolActivo { get; set; }

    }
}
