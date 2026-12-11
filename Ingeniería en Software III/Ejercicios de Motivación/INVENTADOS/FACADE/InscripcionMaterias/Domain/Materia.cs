using System.Collections.Generic;
using System.Linq;

namespace Domain
{
    public class Materia
    {
        public Materia(string codigo, string nombre, params string[] correlativas)
        {
            Codigo = codigo;
            Nombre = nombre;
            Correlativas = correlativas.ToList().AsReadOnly();
        }

        public string Codigo { get; }
        public string Nombre { get; }
        public IReadOnlyList<string> Correlativas { get; }
    }
}
