using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSistema.Entidades
{
    public class DetalleCompra
    {
        public int IdProducto { get; init; }
        public string NombreProducto { get; init; } = string.Empty;
        public int Cantidad { get; init; }
        public decimal Precio { get; init; }
        public decimal Importe => Cantidad * Precio;

    }
}
