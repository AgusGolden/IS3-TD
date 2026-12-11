using System;
using System.Collections.Generic;
using System.Linq;
using PruebasPatrones.P24_Repository.Domain;

namespace PruebasPatrones.P24_Repository.DAL
{
    // Implementación 1: lista en RAM (se pierde al cerrar el programa)
    public class P24_Repository_ProductoRepositoryMemoria : P24_Repository_IProductoRepository
    {
        private readonly List<P24_Repository_Producto> _productos = new List<P24_Repository_Producto>();

        public void Agregar(P24_Repository_Producto producto)
        {
            if (producto == null) throw new ArgumentNullException(nameof(producto));
            if (BuscarPorId(producto.Id) != null) throw new InvalidOperationException($"Ya existe el producto #{producto.Id}.");
            _productos.Add(producto);
        }

        public P24_Repository_Producto BuscarPorId(int id)
        {
            return _productos.FirstOrDefault(p => p.Id == id);
        }

        public IList<P24_Repository_Producto> ListarTodos()
        {
            return _productos.ToList();   // copia: nadie modifica la lista interna desde afuera
        }

        public void Actualizar(P24_Repository_Producto producto)
        {
            if (producto == null) throw new ArgumentNullException(nameof(producto));
            int indice = _productos.FindIndex(p => p.Id == producto.Id);
            if (indice < 0) throw new KeyNotFoundException($"No existe el producto #{producto.Id}.");
            _productos[indice] = producto;
        }

        public bool Eliminar(int id)
        {
            return _productos.RemoveAll(p => p.Id == id) > 0;
        }
    }
}
