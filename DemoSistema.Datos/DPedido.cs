using System;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using DemoSistema.Entidades;

namespace DemoSistema.Datos
{
    public class DPedido
    {
        public DataTable ListarPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            using SqlConnection conexion = Conexion.CrearConexion();
            using SqlCommand comando = new SqlCommand(
                "dbo.sp_ListarPedidosPorFecha", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@fecha_inicio", SqlDbType.DateTime).Value =
                fechaInicio.Date;
            comando.Parameters.Add("@fecha_fin", SqlDbType.DateTime).Value =
                fechaFin.Date;
            using SqlDataAdapter adaptador = new SqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            return tabla;
        }

        public DataTable ListarClientes()
        {
            const string sql = @"SELECT idpersona, nombre
                FROM dbo.persona
                WHERE tipo_persona = 'Cliente'
                ORDER BY nombre, idpersona;";

            using SqlConnection conexion = Conexion.CrearConexion();
            using SqlCommand comando = new SqlCommand(sql, conexion);
            using SqlDataAdapter adaptador = new SqlDataAdapter(comando);
            DataTable tabla = new DataTable();
            conexion.Open();
            adaptador.Fill(tabla);
            return tabla;
        }

        public int Registrar(Pedido pedido)
        {
            using SqlConnection conexion = Conexion.CrearConexion();
            conexion.Open();
            using SqlTransaction transaccion = conexion.BeginTransaction();

            try
            {
                int idPedido = RegistrarCabecera(pedido, conexion, transaccion);
                foreach (DetallePedido linea in pedido.Detalles)
                    RegistrarDetalle(idPedido, linea, conexion, transaccion);

                transaccion.Commit();
                return idPedido;
            }

            catch (SqlException ex) when (EsErrorDeStock(ex))
            {
                RevertirSiSigueActiva(transaccion);
                throw new InvalidOperationException(
                    "Las existencias ya no alcanzan para completar el pedido.", ex);
            }
            catch
            {
                RevertirSiSigueActiva(transaccion);
                throw;
            }
        }
        private static bool EsErrorDeStock(SqlException error)
        {
            return error.Errors.Cast<SqlError>().Any(mensaje =>
                mensaje.Number == 50000 &&
                mensaje.Message.Contains("Stock insuficiente",
                    StringComparison.OrdinalIgnoreCase));
        }

        private static void RevertirSiSigueActiva(SqlTransaction transaccion)
        {
            try
            {
                if (transaccion.Connection != null)
                    transaccion.Rollback();
            }
            catch (InvalidOperationException)
            {
                // La transacción puede haberse revertido en SQL Server.
            }
            catch (SqlException)
            {
                // Se conserva el error original al salir del registro.

            }
        }
        private static int RegistrarCabecera(Pedido pedido,
            SqlConnection conexion, SqlTransaction transaccion)
        {
            using SqlCommand comando = new SqlCommand(
                "dbo.sp_RegistrarPedidoCabecera", conexion, transaccion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@idcliente", SqlDbType.Int).Value =
                pedido.IdCliente;
            comando.Parameters.Add("@idusuario", SqlDbType.Int).Value =
                pedido.IdUsuario;
            comando.Parameters.Add("@tipo_comprobante", SqlDbType.VarChar, 20)
                .Value = pedido.TipoComprobante;
            comando.Parameters.Add("@serie_comprobante", SqlDbType.VarChar, 7)
                .Value = (object?)pedido.SerieComprobante ?? DBNull.Value;
            comando.Parameters.Add("@num_comprobante", SqlDbType.VarChar, 10)
                .Value = pedido.NumComprobante;
            AgregarDecimal(comando, "@impuesto", 4, pedido.ImpuestoPorcentaje);
            AgregarDecimal(comando, "@total", 11, pedido.Total);

            SqlParameter salida = comando.Parameters.Add(
                "@idpedido_generado", SqlDbType.Int);
            salida.Direction = ParameterDirection.Output;
            comando.ExecuteNonQuery();
            if (salida.Value is int idPedido && idPedido > 0)
                return idPedido;
            throw new InvalidOperationException(
                "SQL Server no devolvió el identificador del pedido.");
        }

        private static void RegistrarDetalle(int idPedido, DetallePedido linea,
            SqlConnection conexion, SqlTransaction transaccion)
        {
            using SqlCommand comando = new SqlCommand(
                "dbo.sp_RegistrarDetallePedido", conexion, transaccion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add("@idpedido", SqlDbType.Int).Value = idPedido;
            comando.Parameters.Add("@idproducto", SqlDbType.Int).Value =
                linea.IdProducto;
            comando.Parameters.Add("@cantidad", SqlDbType.Int).Value =
                linea.Cantidad;
            AgregarDecimal(comando, "@precio", 11, linea.Precio);
            AgregarDecimal(comando, "@descuento", 11, linea.Descuento);
            comando.ExecuteNonQuery();
        }

        private static void AgregarDecimal(SqlCommand comando, string nombre,
            byte precision, decimal valor)
        {
            SqlParameter parametro = comando.Parameters.Add(
                nombre, SqlDbType.Decimal);
            parametro.Precision = precision;
            parametro.Scale = 2;
            parametro.Value = valor;
        }

    }
}

