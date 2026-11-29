using System;
using System.Data;
using DemoSistema.Datos;
using DemoSistema.Entidades;

namespace DemoSistema.Negocio
{
    public class NCategoria
    {
        private readonly DCategoria datos = new DCategoria();
        public DataTable Listar() => datos.Listar();
        public int Insertar(Categoria categoria)
        {
            Validar(categoria);
            return datos.Insertar(categoria);
        }
        public int Actualizar(Categoria categoria)
        {
            Validar(categoria);
            ValidarId(categoria.Idcategoria);
            return datos.Actualizar(categoria);
        }
        public int Eliminar(int idcategoria)
        {
            ValidarId(idcategoria);
            return datos.Eliminar(idcategoria);
        }
        private void Validar(Categoria categoria)
        {
            if (categoria == null)
                throw new ArgumentException("Faltan los datos de la categoría.");
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
                throw new ArgumentException("Escribe el nombre de la categoría.");
            categoria.Nombre = categoria.Nombre.Trim();
            categoria.Descripcion = categoria.Descripcion?.Trim();
            if (categoria.Nombre.Length > 50)
                throw new ArgumentException("El nombre admite 50 caracteres.");
            if ((categoria.Descripcion?.Length ?? 0) > 255)
                throw new ArgumentException("La descripción admite 255 caracteres.");
            if (categoria.Estado == null)
                throw new ArgumentException("Indica el estado de la categoría.");
        }
        private void ValidarId(int idcategoria)
        {
            if (idcategoria <= 0)
                throw new ArgumentException("Selecciona una categoría del listado.");
        }
    }
}
