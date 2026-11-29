using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DemoSistema.Entidades;


namespace DemoSistema.Datos
{
    public class DRol
    {
        public DataTable Listar()
        {
            string sql = @"SELECT idrol, nombre, descripcion,
                ISNULL(estado, 0) AS estado
                FROM dbo.rol ORDER BY nombre;";
            return Consultar(sql, 0);
        }

        public DataTable ListarParaUsuario(int idrolActual)
        {
            string sql = @"SELECT idrol, ISNULL(estado, 0) AS estado,
                nombre + CASE WHEN ISNULL(estado, 0) = 0
                THEN ' (inactivo)' ELSE '' END AS nombre_mostrar
                FROM dbo.rol WHERE estado = 1 OR idrol = @idrol
                ORDER BY nombre;";
            return Consultar(sql, idrolActual);
        }

        private DataTable Consultar(string sql, int idrol)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
            {
                comando.Parameters.Add("@idrol", SqlDbType.Int).Value = idrol;
                conexion.Open();
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        public int Insertar(Rol rol)
        {
            string sql = @"INSERT INTO dbo.rol
                (nombre, descripcion, estado)
                VALUES (@nombre, @descripcion, @estado);";
            return Escribir(sql, rol);
        }

        public int Actualizar(Rol rol)
        {
            string sql = @"UPDATE dbo.rol SET nombre = @nombre,
                descripcion = @descripcion, estado = @estado
                WHERE idrol = @idrol AND
                (@estado = 1 OR NOT EXISTS
                  (SELECT 1 FROM dbo.usuario
                   WHERE idrol = @idrol AND estado = 1));";
            return Escribir(sql, rol);
        }

        public int Desactivar(int idrol)
        {
            string sql = @"UPDATE dbo.rol SET estado = 0
                WHERE idrol = @idrol AND estado = 1
                AND NOT EXISTS (SELECT 1 FROM dbo.usuario
                  WHERE idrol = @idrol AND estado = 1);";
            return Escribir(sql, new Rol { IdRol = idrol });
        }

        private int Escribir(string sql, Rol rol)
        {
            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@idrol", SqlDbType.Int)
                    .Value = rol.IdRol;
                comando.Parameters.Add("@nombre", SqlDbType.VarChar, 30)
                    .Value = rol.Nombre;
                comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 255)
                    .Value = string.IsNullOrWhiteSpace(rol.Descripcion)
                        ? DBNull.Value : (object)rol.Descripcion;
                comando.Parameters.Add("@estado", SqlDbType.Bit)
                    .Value = rol.Estado;
                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }

    }
}
