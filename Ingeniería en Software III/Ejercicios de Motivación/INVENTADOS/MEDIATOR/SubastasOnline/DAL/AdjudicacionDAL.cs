using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    public class AdjudicacionDAL
    {
        private static readonly List<Lote> _tabla = new List<Lote>();

        public void Insertar(Lote lote) => _tabla.Add(lote);

        public IReadOnlyList<Lote> ObtenerTodas() => _tabla.ToList();
    }
}
