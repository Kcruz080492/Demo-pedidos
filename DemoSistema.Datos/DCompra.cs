using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DemoSistema.Entidades;
using Microsoft.Data.SqlClient;


namespace DemoSistema.Datos
{
    public class DCompra
    {
        public int Registrar(Compra compra, int idUsuario)
        {
            using SqlConnection conexion = Conexion.CrearConexion();
            conexion.Open();

            using SqlTransaction transaccion = conexion.BeginTransaction();
            try
            {
                int idCompra = InsertarCabecera(compra, idUsuario,
                    conexion, transaccion);

                foreach (DetalleCompra detalle in compra.Detalles
                    .OrderBy(linea => linea.IdProducto))
                {
                    GuardarDetalle(idCompra, detalle, conexion, transaccion);
                }

                transaccion.Commit();
                return idCompra;
            }
            catch
            {
                try
                {
                    if (transaccion.Connection != null)
                        transaccion.Rollback();
                }
                catch (SqlException)
                {
                    // Se conserva el error que originó el fallo.
                }
                catch (InvalidOperationException)
                {
                    // La transacción o la conexión ya terminó.
                }

                throw;
            }
        }

        private static int InsertarCabecera(Compra compra, int idUsuario,
            SqlConnection conexion, SqlTransaction transaccion)
        {
            const string sql = @"
            INSERT INTO dbo.compra
                (idproveedor, idusuario, tipo_comprobante,
                 serie_comprobante, num_comprobante, fecha,
                 impuesto, total, estado)
            OUTPUT INSERTED.idcompra
            SELECT p.idpersona, @idusuario, @tipo, @serie, @numero,
                   GETDATE(), @impuesto, @total, 'Recibido'
            FROM dbo.persona AS p WITH (HOLDLOCK)
            WHERE p.idpersona = @idproveedor
              AND p.tipo_persona = 'Proveedor';";

            using SqlCommand comando = new SqlCommand(sql, conexion, transaccion);
            comando.Parameters.Add("@idproveedor", SqlDbType.Int)
                .Value = compra.IdProveedor;
            comando.Parameters.Add("@idusuario", SqlDbType.Int)
                .Value = idUsuario;
            comando.Parameters.Add("@tipo", SqlDbType.VarChar, 20)
                .Value = compra.TipoComprobante;
            comando.Parameters.Add("@serie", SqlDbType.VarChar, 7)
                .Value = string.IsNullOrWhiteSpace(compra.SerieComprobante)
                    ? (object)DBNull.Value
                    : compra.SerieComprobante;
            comando.Parameters.Add("@numero", SqlDbType.VarChar, 10)
                .Value = compra.NumComprobante;
            AgregarDecimal(comando, "@impuesto", 4, compra.Impuesto);
            AgregarDecimal(comando, "@total", 11, compra.Total);

            if (comando.ExecuteScalar() is not int idCompra)
                throw new InvalidOperationException(
                    "La persona seleccionada ya no es un proveedor válido.");

            return idCompra;
        }

        private static void GuardarDetalle(int idCompra, DetalleCompra detalle,
            SqlConnection conexion, SqlTransaction transaccion)
        {
            const string sqlStock = @"
            UPDATE dbo.producto
            SET stock = stock + @cantidad
            OUTPUT INSERTED.idproducto
            WHERE idproducto = @idproducto AND estado = 1;";

            using SqlCommand stock = new SqlCommand(sqlStock, conexion, transaccion);
            stock.Parameters.Add("@cantidad", SqlDbType.Int).Value = detalle.Cantidad;
            stock.Parameters.Add("@idproducto", SqlDbType.Int)
                .Value = detalle.IdProducto;

            if (stock.ExecuteScalar() is not int)
                throw new InvalidOperationException(
                    $"El producto {detalle.NombreProducto} ya no está activo.");

            const string sqlDetalle = @"
            INSERT INTO dbo.detalle_compra
                (idcompra, idproducto, cantidad, precio)
            VALUES (@idcompra, @idproducto, @cantidad, @precio);";

            using SqlCommand linea = new SqlCommand(sqlDetalle, conexion, transaccion);
            linea.Parameters.Add("@idcompra", SqlDbType.Int).Value = idCompra;
            linea.Parameters.Add("@idproducto", SqlDbType.Int)
                .Value = detalle.IdProducto;
            linea.Parameters.Add("@cantidad", SqlDbType.Int).Value = detalle.Cantidad;
            AgregarDecimal(linea, "@precio", 11, detalle.Precio);
            linea.ExecuteNonQuery();
        }

        private static void AgregarDecimal(SqlCommand comando, string nombre,
            byte precision, decimal valor)
        {
            SqlParameter parametro = comando.Parameters.Add(nombre, SqlDbType.Decimal);
            parametro.Precision = precision;
            parametro.Scale = 2;
            parametro.Value = valor;
        }
    }
}
