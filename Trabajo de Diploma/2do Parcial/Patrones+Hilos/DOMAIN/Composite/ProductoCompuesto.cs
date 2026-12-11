using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.Composite
{
    public class ProductoCompuesto : IProducto
    {
        public string Nombre { get; }
        public double Costo { get; } // Costo base del ensamblaje (opcional)
        private readonly List<IProducto> _componentes = new List<IProducto>();

        public ProductoCompuesto(string nombre, double costoBase = 0)
        {
            Nombre = nombre;
            Costo = costoBase;
        }

        public void AgregarComponente(IProducto prod)
        {
            _componentes.Add(prod);
        }

        public void QuitarComponente(IProducto prod)
        {
            _componentes.Remove(prod);
        }

        public double ObtenerCostoTotal()
        {
            return Costo + _componentes.Sum(p => p.ObtenerCostoTotal());
        }

        public IEnumerable<IProducto> ObtenerComponentes() => _componentes;
    }
}
