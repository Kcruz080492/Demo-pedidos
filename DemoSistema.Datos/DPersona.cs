using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DemoSistema.Entidades;


namespace DemoSistema.Datos
{
    public class DPersona
    {
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();
            string sql = @"SELECT idpersona, tipo_persona, nombre,
                tipo_documento, num_documento, direccion,
                telefono, email FROM dbo.persona
                ORDER BY idpersona;";
            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
            {
                conexion.Open();
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        public int Insertar(Persona persona)
        {
            string sql = @"INSERT INTO dbo.persona
                (tipo_persona, nombre, tipo_documento,
                 num_documento, direccion, telefono, email)
                VALUES (@tipo_persona, @nombre, @tipo_documento,
                 @num_documento, @direccion, @telefono, @email);";
            return Ejecutar(sql, persona, false);
        }

        public int Actualizar(Persona persona)
        {
            string sql = @"UPDATE dbo.persona SET
                tipo_persona = @tipo_persona, nombre = @nombre,
                tipo_documento = @tipo_documento,
                num_documento = @num_documento,
                direccion = @direccion, telefono = @telefono,
                email = @email WHERE idpersona = @idpersona;";
            return Ejecutar(sql, persona, true);
        }

        public int Eliminar(int idpersona)
        {
            string sql = @"DELETE FROM dbo.persona
                WHERE idpersona = @idpersona;";
            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.Add("@idpersona", SqlDbType.Int)
                    .Value = idpersona;
                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }

        private int Ejecutar(string sql, Persona persona, bool incluirId)
        {
            using (SqlConnection conexion = Conexion.CrearConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                if (incluirId)
                    comando.Parameters.Add("@idpersona", SqlDbType.Int)
                        .Value = persona.IdPersona;
                AgregarParametros(comando, persona);
                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }

        private void AgregarParametros(SqlCommand comando, Persona persona)
        {
            comando.Parameters.Add("@tipo_persona", SqlDbType.VarChar, 20)
                .Value = persona.TipoPersona;
            comando.Parameters.Add("@nombre", SqlDbType.VarChar, 100)
                .Value = persona.Nombre;
            comando.Parameters.Add("@tipo_documento", SqlDbType.VarChar, 20)
                .Value = ValorOpcional(persona.TipoDocumento);
            comando.Parameters.Add("@num_documento", SqlDbType.VarChar, 20)
                .Value = ValorOpcional(persona.NumeroDocumento);
            comando.Parameters.Add("@direccion", SqlDbType.VarChar, 70)
                .Value = ValorOpcional(persona.Direccion);
            comando.Parameters.Add("@telefono", SqlDbType.VarChar, 20)
                .Value = ValorOpcional(persona.Telefono);
            comando.Parameters.Add("@email", SqlDbType.VarChar, 50)
                .Value = ValorOpcional(persona.Correo);
        }

        private object ValorOpcional(string? valor)
        {
            return string.IsNullOrWhiteSpace(valor)
                ? DBNull.Value : (object)valor;
        }
    }

}
