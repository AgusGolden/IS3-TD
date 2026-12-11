using System.Collections.Generic;
using System.Linq;
using Domain.Componentes;

namespace DAL
{
    /// <summary>Catálogo de componentes en memoria (simula la tabla de productos).</summary>
    public class CatalogoDAL
    {
        private static readonly List<Componente> _tabla = new List<Componente>
        {
            new Procesador("CPU-R5", "Ryzen 5 8600G (6 núcleos, con gráfica)", 260000m, 65, "AM5", true),
            new Procesador("CPU-R7", "Ryzen 7 9700X (8 núcleos)", 420000m, 105, "AM5", false),
            new Procesador("CPU-I5", "Core i5-12400F (6 núcleos)", 190000m, 117, "LGA1700", false),
            new PlacaMadre("MB-A620", "A620M micro-ATX", 140000m, "AM5", TipoMemoria.DDR5, 2),
            new PlacaMadre("MB-X870", "X870 ATX", 390000m, "AM5", TipoMemoria.DDR5, 4),
            new PlacaMadre("MB-B760", "B760M DDR4", 160000m, "LGA1700", TipoMemoria.DDR4, 2),
            new ModuloMemoria("RAM-D5-16", "16 GB DDR5 6000", 85000m, TipoMemoria.DDR5, 16),
            new ModuloMemoria("RAM-D5-32", "32 GB DDR5 6000", 160000m, TipoMemoria.DDR5, 32),
            new ModuloMemoria("RAM-D4-16", "16 GB DDR4 3200", 55000m, TipoMemoria.DDR4, 16),
            new Almacenamiento("SSD-500", "SSD NVMe 500 GB", 60000m, 6, 500, true),
            new Almacenamiento("SSD-2T", "SSD NVMe 2 TB", 180000m, 8, 2000, true),
            new Almacenamiento("HDD-4T", "Disco rígido 4 TB", 120000m, 10, 4000, false),
            new PlacaVideo("GPU-4060", "GeForce RTX 4060 8 GB", 520000m, 115, 8),
            new PlacaVideo("GPU-4080", "GeForce RTX 4080 16 GB", 1650000m, 320, 16),
            new Fuente("PSU-450", "Fuente 450 W 80+ Bronze", 65000m, 450),
            new Fuente("PSU-650", "Fuente 650 W 80+ Gold", 120000m, 650),
            new Fuente("PSU-850", "Fuente 850 W 80+ Gold", 175000m, 850),
            new Gabinete("CASE-MINI", "Gabinete micro-ATX", 55000m, 2),
            new Gabinete("CASE-ATX", "Gabinete ATX con 4 bahías", 110000m, 4),
        };

        public T Obtener<T>(string codigo) where T : Componente
        {
            Componente c = _tabla.FirstOrDefault(x => x.Codigo == codigo);
            if (c == null)
                throw new KeyNotFoundException($"No existe el componente '{codigo}' en el catálogo.");
            if (!(c is T tipado))
                throw new KeyNotFoundException($"'{codigo}' es de la categoría {c.Categoria}: no corresponde a ese paso del armado.");
            return tipado;
        }
    }
}
