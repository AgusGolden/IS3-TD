using System;
using System.Collections.Generic;
using System.Linq;
using Domain;

namespace DAL
{
    public class ComisionDAL
    {
        private static readonly List<Comision> _tabla = Inicial();

        public Comision Obtener(string codigo) => _tabla.FirstOrDefault(c => c.Codigo == codigo);

        public IReadOnlyList<Comision> ObtenerTodas() => _tabla.ToList();

        private static List<Comision> Inicial()
        {
            var prg2 = new Materia("PRG2", "Programación II", "PRG1");
            var mat2 = new Materia("MAT2", "Análisis Matemático II", "MAT1");
            var bd = new Materia("BD", "Bases de Datos", "PRG1", "ALG");
            var ing = new Materia("ING1", "Inglés I");

            return new List<Comision>
            {
                new Comision("PRG2-A", prg2, DayOfWeek.Monday, new TimeSpan(18, 0, 0), new TimeSpan(21, 0, 0), 30),
                new Comision("PRG2-B", prg2, DayOfWeek.Wednesday, new TimeSpan(9, 0, 0), new TimeSpan(12, 0, 0), 30),
                new Comision("MAT2-A", mat2, DayOfWeek.Monday, new TimeSpan(19, 0, 0), new TimeSpan(22, 0, 0), 25),
                new Comision("BD-A", bd, DayOfWeek.Thursday, new TimeSpan(18, 0, 0), new TimeSpan(21, 0, 0), 2),
                new Comision("ING1-A", ing, DayOfWeek.Friday, new TimeSpan(18, 0, 0), new TimeSpan(20, 0, 0), 40),
            };
        }
    }
}
