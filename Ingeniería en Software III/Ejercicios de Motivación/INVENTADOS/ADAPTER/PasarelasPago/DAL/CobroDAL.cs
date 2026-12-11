using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    public class CobroDAL
    {
        private static readonly List<Cobro> _tabla = new List<Cobro>();

        public int ProximoId() => _tabla.Count + 1;

        public void Insertar(Cobro cobro) => _tabla.Add(cobro);

        public IReadOnlyList<Cobro> ObtenerTodos() => _tabla.OrderBy(c => c.Id).ToList();
    }
}
