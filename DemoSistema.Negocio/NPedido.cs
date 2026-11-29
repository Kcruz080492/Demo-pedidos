using System;
using System.Collections.Generic;
using System.Data;
using DemoSistema.Datos;
using DemoSistema.Entidades;

namespace DemoSistema.Negocio
{
    public class NPedido
    {
        private const decimal MaxImporte = 999999999.99m;
        private readonly DPedido datos = new DPedido();

        public DataTable ListarClientes() => datos.ListarClientes();

        public DataTable ListarPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            if (fechaInicio.Date > fechaFin.Date)
                throw new ArgumentException(
                    "La fecha inicial no puede ser posterior a la fecha final.");

            return datos.ListarPorFecha(fechaInicio.Date, fechaFin.Date);
        }

        public int Registrar(Pedido pedido)
        {
            if (pedido.IdCliente <= 0 || pedido.IdUsuario <= 0)
                throw new InvalidOperationException(
                    "Seleccione un cliente y verifique la sesión activa.");
            if (string.IsNullOrWhiteSpace(pedido.TipoComprobante)
                || pedido.TipoComprobante.Length > 20
                || (pedido.SerieComprobante?.Length ?? 0) > 7
                || string.IsNullOrWhiteSpace(pedido.NumComprobante)
                || pedido.NumComprobante.Length > 10)
                throw new InvalidOperationException(
                    "Revise el tipo, la serie y el número del comprobante.");
            if (!DecimalValido(pedido.ImpuestoPorcentaje, 99.99m))
                throw new InvalidOperationException(
                    "El impuesto debe estar entre 0 y 99.99, con dos decimales.");
            if (pedido.Detalles.Count == 0)
                throw new InvalidOperationException("Agregue al menos un producto.");
            HashSet<int> productos = new HashSet<int>();
            foreach (DetallePedido linea in pedido.Detalles)
            {
                if (linea.IdProducto <= 0 || linea.Cantidad <= 0
                    || !DecimalValido(linea.Precio, MaxImporte) || linea.Precio == 0
                    || !DecimalValido(linea.Descuento, MaxImporte)
                    || linea.Importe < 0)
                    throw new InvalidOperationException(
                        "Revise la cantidad, el precio y el descuento de cada línea.");
                if (!productos.Add(linea.IdProducto))
                    throw new InvalidOperationException(
                        "Cada producto debe aparecer una vez en el pedido.");
            }
            if (pedido.Total > MaxImporte)
                throw new InvalidOperationException(
                    "El total supera el importe que admite la base de datos.");

            return datos.Registrar(pedido);
        }

        private static bool DecimalValido(decimal valor, decimal maximo)
        {
            return valor >= 0 && valor <= maximo
                && decimal.Round(valor, 2) == valor;
        }

    }
}
