using System;
using System.Collections.Generic;
using System.Linq;
using PruebasPatrones.P24_Repository.Domain;

namespace PruebasPatrones.P24_Repository.BLL
{
    // Reglas de negocio. Recibe el repositorio por constructor (inyección de dependencias):
    // depende de la INTERFAZ, nunca de "Memoria" o "Archivo".
    public class P24_Repository_ProductoBLL
    {
        private readonly P24_Repository_IProductoRepository _repositorio;

        public P24_Repository_ProductoBLL(P24_Repository_IProductoRepository repositorio)
        {
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        }

        public string Alta(int id, string nombre, decimal precio)
        {
            if (_repositorio.BuscarPorId(id) != null)
                return $"No se dio de alta: ya existe el producto #{id}.";
            var producto = new P24_Repository_Producto(id, nombre, precio);
            _repositorio.Agregar(producto);
            return "Alta: " + producto;
        }

        // Regla de negocio de ejemplo: un aumento no puede superar el 50%
        public string AumentarPrecio(int id, decimal porcentaje)
        {
            if (porcentaje <= 0 || porcentaje > 50)
                return "El aumento debe estar entre 0% y 50%.";
            P24_Repository_Producto producto = _repositorio.BuscarPorId(id);
            if (producto == null)
                return $"No existe el producto #{id}.";
            producto.Precio = Math.Round(producto.Precio * (1 + porcentaje / 100m), 2);
            _repositorio.Actualizar(producto);
            return $"Aumento de {porcentaje}%: " + producto;
        }

        public string Baja(int id)
        {
            return _repositorio.Eliminar(id) ? $"Baja del producto #{id}." : $"No existe el producto #{id}.";
        }

        public IList<P24_Repository_Producto> Listar()
        {
            return _repositorio.ListarTodos().OrderBy(p => p.Id).ToList();
        }

        public decimal ValorTotalCatalogo()
        {
            return _repositorio.ListarTodos().Sum(p => p.Precio);
        }
    }
}
