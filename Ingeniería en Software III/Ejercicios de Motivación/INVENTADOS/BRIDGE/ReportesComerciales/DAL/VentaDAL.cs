using System;
using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    public class VentaDAL
    {
        private static readonly List<Venta> _tabla = new List<Venta>
        {
            new Venta(new DateTime(2026, 11, 3), "Carla", "YER-1K", 30, 4500m),
            new Venta(new DateTime(2026, 11, 4), "Carla", "MAT-CAL", 4, 12500m),
            new Venta(new DateTime(2026, 11, 7), "Nico", "CAF-500", 10, 8200m),
            new Venta(new DateTime(2026, 11, 12), "Nico", "ALF-12", 15, 9400m),
            new Venta(new DateTime(2026, 11, 15), "Bruno", "DUL-400", 25, 2900m),
            new Venta(new DateTime(2026, 11, 18), "Carla", "GAL-3", 40, 2100m),
            new Venta(new DateTime(2026, 11, 21), "Bruno", "YER-1K", 12, 4500m),
            new Venta(new DateTime(2026, 11, 26), "Nico", "MAT-CAL", 2, 12500m),
            new Venta(new DateTime(2026, 12, 2), "Carla", "CAF-500", 6, 8200m),   // fuera de noviembre
        };

        public IReadOnlyList<Venta> ObtenerEntre(DateTime desde, DateTime hasta)
            => _tabla.Where(v => v.Fecha >= desde.Date && v.Fecha <= hasta.Date).ToList();
    }
}
