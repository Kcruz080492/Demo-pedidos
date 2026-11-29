using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace DemoSistema.Negocio
{
    public static class SeguridadClave
    {
        private const int Iteraciones = 600000;
        private const int TamanoSal = 16;
        private const int TamanoHash = 32;
        private const byte Version = 1;

        public static byte[] CrearHash(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave) ||
                clave.Length < 12 || clave.Length > 128)
                throw new ArgumentException(
                    "Use una contraseña de 12 a 128 caracteres.");
            byte[] sal = RandomNumberGenerator.GetBytes(TamanoSal);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                clave, sal, Iteraciones, HashAlgorithmName.SHA256,
                TamanoHash);
            byte[] resultado = new byte[1 + TamanoSal + TamanoHash];
            resultado[0] = Version;
            sal.CopyTo(resultado, 1);
            hash.CopyTo(resultado, 1 + TamanoSal);
            return resultado;

        }
        public static bool Verificar(string clave, byte[] almacenada)
        {
            if (string.IsNullOrEmpty(clave) || clave.Length > 128 ||
                almacenada == null ||
                almacenada.Length != 1 + TamanoSal + TamanoHash ||
                almacenada[0] != Version)
                return false;
            byte[] sal = almacenada.AsSpan(1, TamanoSal).ToArray();
            byte[] calculada = Rfc2898DeriveBytes.Pbkdf2(
                clave, sal, Iteraciones, HashAlgorithmName.SHA256,
                TamanoHash);
            return CryptographicOperations.FixedTimeEquals(
                calculada, almacenada.AsSpan(1 + TamanoSal, TamanoHash));
        }

    }
}
