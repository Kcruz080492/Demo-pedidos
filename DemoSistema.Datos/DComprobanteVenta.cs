using System.Data;
using Microsoft.Data.SqlClient;

namespace DemoSistema.Datos
{
    public sealed class DComprobanteVenta
    {
        public DataTable Obtener(int idOperacion)
        {
            var filas = new DataTable();
            using (SqlConnection conexion = Conexion.CrearConexion())
                using (var comando = new SqlCommand(
                    "dbo.sp_ObtenerComprobanteVenta", conexion))
            using (var adaptador = new SqlDataAdapter(comando))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add ("@IdOperacion", SqlDbType.Int)
                    .Value = idOperacion;
                adaptador.Fill(filas);
            }
            return filas;
        }
    }
}
