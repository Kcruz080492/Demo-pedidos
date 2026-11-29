using System;
using System.Data;
using System.Net.Mail;
using DemoSistema.Datos;
using DemoSistema.Entidades;


namespace DemoSistema.Negocio
{
    public class NPersona
    {
        private readonly DPersona datos = new DPersona();
        public DataTable Listar() => datos.Listar();

        public int Insertar(Persona persona)
        {
            Validar(persona);
            return datos.Insertar(persona);
        }

        public int Actualizar(Persona persona)
        {
            Validar(persona);
            ValidarId(persona.IdPersona);
            return datos.Actualizar(persona);
        }

        public int Eliminar(int idpersona)
        {
            ValidarId(idpersona);
            return datos.Eliminar(idpersona);
        }

        private void ValidarId(int idpersona)
        {
            if (idpersona <= 0)
                throw new ArgumentException("Seleccione una persona.");
        }

        private void Validar(Persona persona)
        {
            if (persona == null)
                throw new ArgumentException("Faltan los datos de la persona.");
            persona.TipoPersona = persona.TipoPersona.Trim();
            persona.Nombre = persona.Nombre.Trim();
            persona.TipoDocumento = persona.TipoDocumento?.Trim();
            persona.NumeroDocumento = persona.NumeroDocumento?.Trim();
            persona.Direccion = persona.Direccion?.Trim();
            persona.Telefono = persona.Telefono?.Trim();
            persona.Correo = persona.Correo?.Trim();

            if (persona.TipoPersona != "Cliente" &&
                persona.TipoPersona != "Proveedor")
                throw new ArgumentException("Seleccione cliente o proveedor.");
            Requerido(persona.Nombre, 100, "nombre");
            Requerido(persona.TipoDocumento, 20, "tipo de documento");
            if (persona.TipoDocumento != "DUI" &&
                persona.TipoDocumento != "NIT" &&
                persona.TipoDocumento != "Pasaporte")
                throw new ArgumentException("Tipo de documento no válido.");
            Requerido(persona.NumeroDocumento, 20, "número de documento");
            Requerido(persona.Telefono, 20, "teléfono");
            if (persona.Telefono!.Length < 8)
                throw new ArgumentException("Revise el teléfono ingresado.");
            foreach (char caracter in persona.Telefono)
                if (!char.IsDigit(caracter) && caracter != '-')
                    throw new ArgumentException("Teléfono: use números y guion.");
            Limite(persona.Direccion, 70, "dirección");
            Limite(persona.Correo, 50, "correo");
            if (!string.IsNullOrWhiteSpace(persona.Correo) &&
                (!MailAddress.TryCreate(persona.Correo, out var correo) ||
                 correo.Address != persona.Correo))
                throw new ArgumentException("Ingrese un correo válido.");
        }

        private void Requerido(string? valor, int maximo, string campo)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException("Complete el " + campo + ".");
            Limite(valor, maximo, campo);
        }

        private void Limite(string? valor, int maximo, string campo)
        {
            if ((valor?.Length ?? 0) > maximo)
                throw new ArgumentException(
                    "El campo " + campo + " admite " + maximo + " caracteres.");
        }

    }
}
