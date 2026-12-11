using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    public class ProductoDAL
    {
        private static readonly List<Producto> _tabla = new List<Producto>
        {
            new Producto("YER-1K", "Yerba 1 kg", 12, 20, 2900m),
            new Producto("CAF-500", "Café molido 500 g", 45, 15, 5200m),
            new Producto("ALF-12", "Alfajores x12", 8, 10, 6100m),
            new Producto("DUL-400", "Dulce de leche 400 g", 30, 12, 1850m),
            new Producto("GAL-3", "Galletitas x3", 5, 25, 1400m),
            new Producto("MAT-CAL", "Mate de calabaza", 18, 5, 7800m),
        };

        public IReadOnlyList<Producto> ObtenerTodos() => _tabla.ToList();

        public Producto ObtenerPorCodigo(string codigo) => _tabla.FirstOrDefault(p => p.Codigo == codigo);
    }
}
