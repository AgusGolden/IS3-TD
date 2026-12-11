using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    public class AlumnoDAL
    {
        private static readonly List<Alumno> _tabla = new List<Alumno>
        {
            new Alumno(1001, "Valentina Ríos", "vrios@alumnos.edu", true, new[] { "PRG1", "MAT1", "ALG" }),
            new Alumno(1002, "Lucas Ferrari", "lferrari@alumnos.edu", true, new[] { "MAT1" }),
            new Alumno(1003, "Camila Ortiz", "cortiz@alumnos.edu", true, new[] { "PRG1", "MAT1" }),
            new Alumno(1004, "Joaquín Medina", "jmedina@alumnos.edu", false, new[] { "PRG1" }),
            new Alumno(1005, "Martina Luna", "mluna@alumnos.edu", true, new[] { "PRG1", "MAT1", "ALG" }),
            new Alumno(1006, "Tomás Vera", "tvera@alumnos.edu", true, new[] { "PRG1", "ALG" }),
        };

        public Alumno Obtener(int legajo) => _tabla.FirstOrDefault(a => a.Legajo == legajo);
    }
}
