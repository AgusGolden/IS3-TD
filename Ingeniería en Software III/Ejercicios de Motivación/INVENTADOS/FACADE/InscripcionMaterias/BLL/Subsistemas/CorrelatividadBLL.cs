using System.Collections.Generic;
using System.Linq;
using Domain;

namespace BLL.Subsistemas
{
    /// <summary>Subsistema: plan de estudios y correlatividades.</summary>
    public class CorrelatividadBLL
    {
        public string ValidarCorrelativas(Alumno alumno, Materia materia)
        {
            List<string> faltan = materia.Correlativas.Where(c => !alumno.Aprobo(c)).ToList();
            return faltan.Count == 0
                ? null
                : $"para {materia.Nombre} le falta aprobar {string.Join(", ", faltan)}";
        }
    }
}
