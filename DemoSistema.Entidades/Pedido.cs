using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSistema.Entidades
{
   public class Pedido
    {
        public int IdCliente { get; set; }
        public int IdUsuario { get; set; }
        public string TipoComprobante { get; set; } = string.Empty;
        public string? SerieComprobante { get; set; }
        public string NumComprobante { get; set; } = string.Empty;
        public decimal ImpuestoPorcentaje { get; set; }
        public List<DetallePedido> Detalles { get; } = new();

        public decimal Subtotal => Detalles.Sum(linea => linea.Importe);
        public decimal MontoImpuesto => Math.Round(
            Subtotal * ImpuestoPorcentaje / 100m, 2,
            MidpointRounding.AwayFromZero);
        public decimal Total => Subtotal + MontoImpuesto;
    }
}
