using DAL;
using Domain;

namespace BLL.Subsistemas
{
    /// <summary>Subsistema: datos y estado académico del alumno.</summary>
    public class LegajoBLL
    {
        private readonly AlumnoDAL _dal = new AlumnoDAL();

        public Alumno Obtener(int legajo) => _dal.Obtener(legajo);

        public string ValidarRegular(Alumno alumno)
            => alumno.Activo ? null : $"el legajo {alumno.Legajo} no es alumno regular";
    }
}
