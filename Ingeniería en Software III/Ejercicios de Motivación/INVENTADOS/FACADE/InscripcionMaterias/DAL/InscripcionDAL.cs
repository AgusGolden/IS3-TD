using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    public class InscripcionDAL
    {
        private static readonly List<Inscripcion> _tabla = new List<Inscripcion>();

        public void Insertar(Inscripcion inscripcion) => _tabla.Add(inscripcion);

        public bool Eliminar(int legajo, string codigoComision)
            => _tabla.RemoveAll(i => i.Legajo == legajo && i.Comision.Codigo == codigoComision) > 0;

        public IReadOnlyList<Inscripcion> ObtenerPorAlumno(int legajo) => _tabla.Where(i => i.Legajo == legajo).ToList();

        public IReadOnlyList<Inscripcion> ObtenerTodas() => _tabla.ToList();
    }
}
