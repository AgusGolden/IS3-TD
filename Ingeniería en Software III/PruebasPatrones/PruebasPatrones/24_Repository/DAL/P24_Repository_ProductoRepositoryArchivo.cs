using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PruebasPatrones.P24_Repository.Domain;

namespace PruebasPatrones.P24_Repository.DAL
{
    // Implementación 2: archivo de texto (los datos sobreviven entre ejecuciones).
    // Misma interfaz que la de memoria: la BLL no nota la diferencia.
    public class P24_Repository_ProductoRepositoryArchivo : P24_Repository_IProductoRepository
    {
        private readonly string _ruta;

        public P24_Repository_ProductoRepositoryArchivo(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta)) throw new ArgumentException("La ruta es obligatoria.", nameof(ruta));
            _ruta = ruta;
        }

        public void Agregar(P24_Repository_Producto producto)
        {
            if (producto == null) throw new ArgumentNullException(nameof(producto));
            List<P24_Repository_Producto> productos = Leer();
            if (productos.Any(p => p.Id == producto.Id)) throw new InvalidOperationException($"Ya existe el producto #{producto.Id}.");
            productos.Add(producto);
            Guardar(productos);
        }

        public P24_Repository_Producto BuscarPorId(int id)
        {
            return Leer().FirstOrDefault(p => p.Id == id);
        }

        public IList<P24_Repository_Producto> ListarTodos()
        {
            return Leer();
        }

        public void Actualizar(P24_Repository_Producto producto)
        {
            if (producto == null) throw new ArgumentNullException(nameof(producto));
            List<P24_Repository_Producto> productos = Leer();
            int indice = productos.FindIndex(p => p.Id == producto.Id);
            if (indice < 0) throw new KeyNotFoundException($"No existe el producto #{producto.Id}.");
            productos[indice] = producto;
            Guardar(productos);
        }

        public bool Eliminar(int id)
        {
            List<P24_Repository_Producto> productos = Leer();
            bool eliminado = productos.RemoveAll(p => p.Id == id) > 0;
            if (eliminado) Guardar(productos);
            return eliminado;
        }

        private List<P24_Repository_Producto> Leer()
        {
            if (!File.Exists(_ruta)) return new List<P24_Repository_Producto>();
            return File.ReadAllLines(_ruta)
                       .Where(l => !string.IsNullOrWhiteSpace(l))
                       .Select(P24_Repository_ProductoMapper.DesdeLinea)
                       .ToList();
        }

        private void Guardar(IEnumerable<P24_Repository_Producto> productos)
        {
            File.WriteAllLines(_ruta, productos.Select(P24_Repository_ProductoMapper.ALinea));
        }
    }
}
