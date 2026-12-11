using System.Collections.Generic;
using System.Linq;
using DAL;
using Domain;

namespace BLL.Subsistemas
{
    /// <summary>Subsistema: horarios. Además de lo ya inscripto, considera lo que se está pidiendo junto.</summary>
    public class HorarioBLL
    {
        private readonly InscripcionDAL _inscripciones = new InscripcionDAL();

        public IEnumerable<string> ValidarSuperposicion(int legajo, IList<Comision> pedidas)
        {
            List<Comision> actuales = _inscripciones.ObtenerPorAlumno(legajo).Select(i => i.Comision).ToList();

            foreach (Comision nueva in pedidas)
            {
                foreach (Comision ya in actuales.Where(nueva.SeSuperponeCon))
                    yield return $"{nueva.Codigo} ({nueva.Horario}) se superpone con {ya.Codigo}, en la que ya está inscripto";
                foreach (Comision otra in pedidas.TakeWhile(c => c != nueva).Where(nueva.SeSuperponeCon))
                    yield return $"{nueva.Codigo} y {otra.Codigo} se superponen entre sí";
            }
        }

        public IEnumerable<string> ValidarMateriaRepetida(int legajo, IList<Comision> pedidas)
        {
            List<Comision> actuales = _inscripciones.ObtenerPorAlumno(legajo).Select(i => i.Comision).ToList();
            foreach (Comision nueva in pedidas)
            {
                Comision ya = actuales.FirstOrDefault(c => c.Materia.Codigo == nueva.Materia.Codigo);
                if (ya != null)
                    yield return $"ya está inscripto en {nueva.Materia.Nombre} ({ya.Codigo})";
            }
            foreach (var grupo in pedidas.GroupBy(c => c.Materia.Codigo).Where(g => g.Count() > 1))
                yield return $"pide {grupo.Count()} comisiones de {grupo.First().Materia.Nombre}";
        }
    }
}
