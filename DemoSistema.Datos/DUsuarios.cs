using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DemoSistema.Entidades;


namespace DemoSistema.Datos
{
    public class DUsuarios
    {
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();
            string sql = @"SELECT u.idusuario, u.idrol, u.nombre,
                u.tipo_documento, u.num_documento, u.direccion,
                u.telefono, u.email, r.nombre AS rol,
                ISNULL(u.estado, 0) AS estado
                FROM dbo.usuario u INNER JOIN dbo.rol r
                ON r.idrol = u.idrol ORDER BY u.idusuario;";
            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
            {
                conexion.Open();
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        public bool RolDisponible(int idrol, bool usuarioActivo)
        {
            string sql = @"SELECT COUNT(*) FROM dbo.rol
                WHERE idrol = @idrol AND
                (estado = 1 OR @activo = 0);";
            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@idrol", SqlDbType.Int).Value = idrol;
                comando.Parameters.Add("@activo", SqlDbType.Bit)
                    .Value = usuarioActivo;
                conexion.Open();
                return Convert.ToInt32(comando.ExecuteScalar()) == 1;
            }
        }

        public int Insertar(Usuario usuario)
        {
            string sql = @"INSERT INTO dbo.usuario
                (idrol, nombre, tipo_documento, num_documento,
                 direccion, telefono, email, clave, estado)
                SELECT @idrol, @nombre, @tipo_documento,
                 @num_documento, @direccion, @telefono, @email,
                 @clave, @estado WHERE EXISTS
                (SELECT 1 FROM dbo.rol WHERE idrol = @idrol
                 AND (estado = 1 OR @estado = 0));";
            return Escribir(sql, usuario);
        }

        public int Actualizar(Usuario usuario)
        {
            string cambioClave = usuario.Clave == null
                ? string.Empty : ", clave = @clave";
            string sql = @"UPDATE dbo.usuario SET idrol = @idrol,
                nombre = @nombre, tipo_documento = @tipo_documento,
                num_documento = @num_documento, direccion = @direccion,
                telefono = @telefono, email = @email, estado = @estado"
                + cambioClave + @" WHERE idusuario = @idusuario
                AND EXISTS (SELECT 1 FROM dbo.rol
                WHERE idrol = @idrol AND (estado = 1 OR @estado = 0));";
            return Escribir(sql, usuario);
        }

        private int Escribir(string sql, Usuario usuario)
        {
            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@idusuario", SqlDbType.Int)
                    .Value = usuario.IdUsuario;
                comando.Parameters.Add("@idrol", SqlDbType.Int)
                    .Value = usuario.IdRol;
                comando.Parameters.Add("@nombre", SqlDbType.VarChar, 100)
                    .Value = usuario.Nombre;
                comando.Parameters.Add("@tipo_documento", SqlDbType.VarChar, 20)
                    .Value = ValorOpcional(usuario.TipoDocumento);
                comando.Parameters.Add("@num_documento", SqlDbType.VarChar, 20)
                    .Value = ValorOpcional(usuario.NumeroDocumento);
                comando.Parameters.Add("@direccion", SqlDbType.VarChar, 70)
                    .Value = ValorOpcional(usuario.Direccion);
                comando.Parameters.Add("@telefono", SqlDbType.VarChar, 20)
                    .Value = ValorOpcional(usuario.Telefono);
                comando.Parameters.Add("@email", SqlDbType.VarChar, 50)
                    .Value = usuario.Correo;
                comando.Parameters.Add("@estado", SqlDbType.Bit)
                    .Value = usuario.Estado;
                if (usuario.Clave != null)
                    comando.Parameters.Add("@clave", SqlDbType.VarBinary, -1)
                        .Value = usuario.Clave;
                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }

        public int Desactivar(int idusuario)
        {
            string sql = @"UPDATE dbo.usuario SET estado = 0
                WHERE idusuario = @idusuario AND estado = 1;";
            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@idusuario", SqlDbType.Int)
                    .Value = idusuario;
                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }

        private object ValorOpcional(string? valor)
        {
            return string.IsNullOrWhiteSpace(valor)
                ? DBNull.Value : (object)valor;
        }

        public CredencialAcceso? BuscarParaAcceso(string correo)
        {
            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(
                "dbo.usp_Usuario_BuscarParaAcceso", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@correo", SqlDbType.VarChar, 50)
                    .Value = correo;
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (!lector.Read())
                        return null;

                    CredencialAcceso credencial = new CredencialAcceso
                    {
                        IdUsuario = (int)lector["idusuario"],
                        IdRol = (int)lector["idrol"],
                        Nombre = (string)lector["nombre"],
                        Correo = (string)lector["email"],
                        Rol = (string)lector["rol"],
                        ClaveHash = (byte[])lector["clave"],
                        UsuarioActivo = (bool)lector["usuario_activo"],
                        RolActivo = (bool)lector["rol_activo"]
                    };

                    // Si hubiera dos cuentas, no elegimos una al azar.
                    if (lector.Read())
                        throw new InvalidOperationException(
                            "El correo identifica más de una cuenta.");

                    return credencial;
                }
            }
        }

    }
}
