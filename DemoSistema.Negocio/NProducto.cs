using System;
using System.Data;
using DemoSistema.Datos;
using DemoSistema.Entidades;


namespace DemoSistema.Negocio
{
    public class NProducto
    {
        
        private readonly DProductos datos = new DProductos();
   
        public DataTable Listar() => datos.Listar();

        public int Insertar(Producto producto)
        {
            Validar(producto);
            return datos.Insertar(producto);
        }

        public DataTable ListarPorCategoria(int idCategoria)
        {
            if (idCategoria <= 0)
                throw new ArgumentException(
                    "Seleccione una categoría válida.");

            return datos.ListarPorCategoria(idCategoria);
        }
 
        public int Actualizar(Producto producto)
        {
            Validar(producto);
            ValidarId(producto.IdProducto);
            return datos.Actualizar(producto);
        }

        public int Eliminar(int idproducto)
        {
            ValidarId(idproducto);
            return datos.Eliminar(idproducto);
        }

        private void ValidarId(int idproducto)
        {
            if (idproducto <= 0)
                throw new ArgumentException(
                    "Selecciona un producto del listado.");
        }

        private void Validar(Producto producto)
        {
            if (producto == null)
                throw new ArgumentException(
                    "Faltan los datos del producto.");
            producto.Codigo = producto.Codigo?.Trim();
            producto.Nombre = producto.Nombre.Trim();
            producto.Descripcion = producto.Descripcion?.Trim();

            if (string.IsNullOrWhiteSpace(producto.Codigo))
                throw new ArgumentException(
                    "Escribe el código del producto.");

            if (producto.Codigo.Length > 50)
                throw new ArgumentException(
                    "El código admite 50 caracteres.");

            if (string.IsNullOrWhiteSpace(producto.Nombre))
                throw new ArgumentException(
                    "Escribe el nombre del producto.");

            if (producto.Nombre.Length > 100)
                throw new ArgumentException(
                    "El nombre admite 100 caracteres.");

            if (producto.IdCategoria <= 0)
                throw new ArgumentException(
                    "Selecciona una categoría.");

            if (producto.PrecioVenta <= 0)
                throw new ArgumentException(
                    "El precio debe ser mayor que cero.");

            if (producto.PrecioVenta > 999999999.99m)
                throw new ArgumentException(
                    "El precio supera el límite de la base de datos.");

            if (decimal.Round(producto.PrecioVenta, 2)
                != producto.PrecioVenta)
                throw new ArgumentException(
                    "El precio admite dos decimales.");

            if (producto.Stock < 0)
                throw new ArgumentException(
                    "La existencia no puede ser negativa.");

            if ((producto.Descripcion?.Length ?? 0) > 255)
                throw new ArgumentException(
                    "La descripción admite 255 caracteres.");

            if ((producto.Imagen?.Length ?? 0) > 20)
                throw new ArgumentException(
                    "El nombre de la imagen admite 20 caracteres.");

            if (producto.Estado == null)
                throw new ArgumentException(
                    "Indica el estado del producto.");
        }
    }
}
