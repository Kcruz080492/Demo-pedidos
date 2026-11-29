using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSistema.Entidades
{
    public class Persona
    {
        public int IdPersona { get; set; }
        public string TipoPersona { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? TipoDocumento { get; set; }
        public string? NumeroDocumento { get; set; }
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }

    }
}
