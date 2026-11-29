using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoSistema.Datos;
using DemoSistema.Entidades;


namespace DemoSistema.Negocio;

public class NCompra
{
    private const decimal MaximoImporte = 999999999.99m;
    private readonly DCompra datos = new DCompra();

    public int Registrar(Compra compra, UsuarioSesion sesion)
    {
        if (sesion.IdUsuario <= 0)
            throw new InvalidOperationException("Se requiere una sesión válida.");

        if (compra.IdProveedor <= 0)
            throw new ArgumentException("Seleccione un proveedor.");

        if (compra.TipoComprobante != "Factura" &&
            compra.TipoComprobante != "Ticket")
            throw new ArgumentException("Seleccione el tipo de comprobante.");

        if (string.IsNullOrWhiteSpace(compra.NumComprobante) ||
            compra.NumComprobante.Length > 10 ||
            compra.SerieComprobante.Length > 7)
        {
            throw new ArgumentException(
                "Revise la serie y el número del comprobante.");
        }

        if (compra.Impuesto < 0m || compra.Impuesto > 99.99m ||
            decimal.Round(compra.Impuesto, 2) != compra.Impuesto)
        {
            throw new ArgumentException("Revise el porcentaje de impuesto.");
        }

        if (compra.Detalles.Count == 0)
            throw new ArgumentException("Agregue al menos un producto.");

        foreach (DetalleCompra detalle in compra.Detalles)
        {
            if (detalle.IdProducto <= 0 || detalle.Cantidad <= 0 ||
                detalle.Precio <= 0m || detalle.Precio > MaximoImporte ||
                decimal.Round(detalle.Precio, 2) != detalle.Precio)
            {
                throw new ArgumentException(
                    "Cada producto requiere cantidad y precio válidos.");
            }
        }

        int productosDistintos = compra.Detalles
            .Select(detalle => detalle.IdProducto).Distinct().Count();

        if (productosDistintos != compra.Detalles.Count)
            throw new ArgumentException("Cada producto debe aparecer una vez.");

        if (compra.Total > MaximoImporte)
            throw new ArgumentException("El total supera el límite permitido.");

        return datos.Registrar(compra, sesion.IdUsuario);
    }
}
