using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.Composite
{
    public class ProductoSimple : IProducto
    {
        public string Nombre { get; }
        public double Costo { get; }

        public ProductoSimple(string nombre, double costo)
        {
            Nombre = nombre;
            Costo = costo;
        }

        public double ObtenerCostoTotal()
        {
            return Costo; // No tiene hijos
        }
    }
}
