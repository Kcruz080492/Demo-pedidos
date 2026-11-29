using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSistema.Entidades
{
    public class Categoria
    {
        public int Idcategoria { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public bool? Estado { get; set; } = true;
    }
}
