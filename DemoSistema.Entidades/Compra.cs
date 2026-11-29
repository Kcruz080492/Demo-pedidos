using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSistema.Entidades
{
    public class Compra
    {
        public int IdProveedor { get; init; }
        public string TipoComprobante { get; init; } = string.Empty;
        public string SerieComprobante { get; init; } = string.Empty;
        public string NumComprobante { get; init; } = string.Empty;
        public decimal Impuesto { get; init; }

        public IList<DetalleCompra> Detalles { get; init; } =
            new List<DetalleCompra>();

        public decimal Subtotal => Detalles.Sum(detalle => detalle.Importe);

        public decimal MontoImpuesto => Math.Round(
            Subtotal * Impuesto / 100m, 2, MidpointRounding.AwayFromZero);

        public decimal Total => Subtotal + MontoImpuesto;

    }
}
