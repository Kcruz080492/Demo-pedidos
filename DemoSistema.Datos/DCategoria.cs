using DemoSistema.Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoSistema.Datos
{
    public class DCategoria
    {
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();

            string sql = @"SELECT idcategoria, nombre, descripcion, estado
                   FROM categoria
                   ORDER BY idcategoria;";

            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
            {
                conexion.Open();
                adaptador.Fill(tabla);
            }

            return tabla;
        }

        public int Insertar(Categoria categoria)
        {
            string sql = @"INSERT INTO categoria (nombre, descripcion, estado)
                   VALUES (@nombre, @descripcion, @estado);";

            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@nombre", SqlDbType.VarChar, 50)
                    .Value = categoria.Nombre;

                SqlParameter descripcion = comando.Parameters.Add(
                    "@descripcion", SqlDbType.VarChar, 255);

                if (string.IsNullOrWhiteSpace(categoria.Descripcion))
                {
                    descripcion.Value = DBNull.Value;
                }
                else
                {
                    descripcion.Value = categoria.Descripcion;
                }

                comando.Parameters.Add("@estado", SqlDbType.Bit)
                     .Value = (object?)categoria.Estado ?? DBNull.Value;

                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }
        public int Actualizar(Categoria categoria)
        {
            string sql = @"UPDATE categoria
        SET nombre = @nombre, descripcion = @descripcion,
            estado = @estado
        WHERE idcategoria = @idcategoria;";

            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@idcategoria", SqlDbType.Int)
                    .Value = categoria.Idcategoria;
                comando.Parameters.Add("@nombre", SqlDbType.VarChar, 50)
                    .Value = categoria.Nombre;
                comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 255)
                    .Value = string.IsNullOrWhiteSpace(categoria.Descripcion)
                        ? DBNull.Value : (object)categoria.Descripcion;
                comando.Parameters.Add("@estado", SqlDbType.Bit)
                    .Value = (object?)categoria.Estado ?? DBNull.Value;
                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }

        public int Eliminar(int idcategoria)
        {
            string sql = "DELETE FROM categoria WHERE idcategoria = @idcategoria;";
            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@idcategoria", SqlDbType.Int)
                    .Value = idcategoria;
                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }

    }
}
