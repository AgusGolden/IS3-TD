using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.Composite
{
    public interface IProducto
    {
        string Nombre { get; }
        double Costo { get; } // Costo individual
        double ObtenerCostoTotal(); // Costo calculado (composite o individual)
    }
}
