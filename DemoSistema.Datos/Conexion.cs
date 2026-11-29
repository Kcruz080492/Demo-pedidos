using System;
using System.Configuration;
using Microsoft.Data.SqlClient;
using System.IO;


namespace DemoSistema.Datos
{
    public static class Conexion
    {
        public static SqlConnection CrearConexion()
        {
            string ruta = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "App.config");

            if (!File.Exists(ruta))
            {
                throw new InvalidOperationException(
                    "Falta App.config en la carpeta de salida.");
            }

            var mapa = new ExeConfigurationFileMap();
            mapa.ExeConfigFilename = ruta;
            var archivo = ConfigurationManager.OpenMappedExeConfiguration(
                mapa, ConfigurationUserLevel.None);
            var configuracion = archivo.ConnectionStrings
                .ConnectionStrings["ConexionBD"];

            if (configuracion == null ||
                string.IsNullOrWhiteSpace(configuracion.ConnectionString))
            {
                throw new InvalidOperationException(
                    "No se encontró la configuración ConexionBD.");
            }

            return new SqlConnection(configuracion.ConnectionString);
        }
    }
}
