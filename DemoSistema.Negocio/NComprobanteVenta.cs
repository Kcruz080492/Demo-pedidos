using System;
using System.Data;
using DemoSistema.Datos;

namespace DemoSistema.Negocio
{
    public sealed class NComprobanteVenta
    {
        private readonly DComprobanteVenta datos = new DComprobanteVenta();
        public DataTable Obtener (int idOperacion)
        {
            if (idOperacion <= 0)
                throw new ArgumentOutOfRangeException(nameof(idOperacion));
            return datos.Obtener (idOperacion);
        }
    }
}
