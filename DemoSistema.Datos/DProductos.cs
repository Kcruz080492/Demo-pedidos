using System;
using System.Data;
using DemoSistema.Entidades;
using Microsoft.Data.SqlClient;

namespace DemoSistema.Datos
{
    public class DProductos
    {
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(
                "dbo.sp_ListarProductos", conexion))
            using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
            {
                comando.CommandType = CommandType.StoredProcedure;
                conexion.Open();
                adaptador.Fill(tabla);
            }

            return tabla;

        }

        public DataTable ListarPorCategoria(int idCategoria)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(
                "dbo.sp_ListarProductosPorCategoria", conexion))
            using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add(
                    "@idcategoria", SqlDbType.Int).Value = idCategoria;
                conexion.Open();
                adaptador.Fill(tabla);
            }

            return tabla;
        }



        public int Insertar(Producto producto)
        {
            string sql = @"
                INSERT INTO producto
                (idcategoria, codigo, nombre, precio_venta, 
                 stock, descripcion, imagen, estado)
                 
                VALUES
                (@idcategoria, @codigo, @nombre, @precio_venta, 
                    @stock, @descripcion, @imagen, @estado);";

            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))

            {
                AgregarParametros(comando, producto);

                conexion.Open();
                return comando.ExecuteNonQuery();
            }

        }

        public int Actualizar(Producto producto)
        {
            string sql = @"
                UPDATE producto
                SET idcategoria = @idcategoria,
                    codigo = @codigo,
                    nombre = @nombre,
                    precio_venta = @precio_venta,
                    stock = @stock,
                    descripcion = @descripcion,
                    imagen = @imagen,
                    estado = @estado
                WHERE idproducto = @idproducto;";

            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@idproducto", SqlDbType.Int)
                    .Value = producto.IdProducto;

                AgregarParametros(comando, producto);

                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }

        public int Eliminar(int idproducto)
        {
            string sql = @"
                DELETE FROM producto
                WHERE idproducto = @idproducto;";

            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@idproducto", SqlDbType.Int)
                    .Value = idproducto;

                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }

        private void AgregarParametros(
           SqlCommand comando, Producto producto)
        {
            comando.Parameters.Add("@idcategoria", SqlDbType.Int)
                .Value = producto.IdCategoria;

            comando.Parameters.Add("@codigo", SqlDbType.VarChar, 50)
                .Value = string.IsNullOrWhiteSpace(producto.Codigo)
                    ? DBNull.Value : (object)producto.Codigo;

            comando.Parameters.Add("@nombre", SqlDbType.VarChar, 100)
                .Value = producto.Nombre;
            SqlParameter precio = comando.Parameters.Add(
           "@precio_venta", SqlDbType.Decimal);

            precio.Precision = 11;
            precio.Scale = 2;
            precio.Value = producto.PrecioVenta;

            comando.Parameters.Add("@stock", SqlDbType.Int)
                .Value = producto.Stock;

            comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 255)
                .Value = string.IsNullOrWhiteSpace(producto.Descripcion)
                    ? DBNull.Value : (object)producto.Descripcion;
            comando.Parameters.Add("@imagen", SqlDbType.VarChar, 20)
                 .Value = string.IsNullOrWhiteSpace(producto.Imagen)
                    ? DBNull.Value : (object)producto.Imagen;

            comando.Parameters.Add("@estado", SqlDbType.Bit)
                .Value = (object?)producto.Estado ?? DBNull.Value;

        }
    }
}