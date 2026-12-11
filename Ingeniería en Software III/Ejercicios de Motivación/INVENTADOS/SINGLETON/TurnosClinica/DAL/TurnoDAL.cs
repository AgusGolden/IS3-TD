using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    public class TurnoDAL
    {
        private static readonly List<Turno> _tabla = new List<Turno>();

        public int ProximoId() => _tabla.Count == 0 ? 1 : _tabla.Max(t => t.Id) + 1;

        public void Insertar(Turno turno) => _tabla.Add(turno);

        public Turno ObtenerPorId(int id) => _tabla.FirstOrDefault(t => t.Id == id);

        public IEnumerable<Turno> ObtenerPorMedico(string medico)
            => _tabla.Where(t => t.Medico == medico).OrderBy(t => t.Inicio).ToList();
    }
}
