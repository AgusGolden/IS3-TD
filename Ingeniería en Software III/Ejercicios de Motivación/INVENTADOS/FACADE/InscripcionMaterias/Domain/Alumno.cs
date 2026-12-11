using System.Collections.Generic;

namespace Domain
{
    public class Alumno
    {
        private readonly HashSet<string> _aprobadas;

        public Alumno(int legajo, string nombre, string email, bool activo, IEnumerable<string> materiasAprobadas)
        {
            Legajo = legajo;
            Nombre = nombre;
            Email = email;
            Activo = activo;
            _aprobadas = new HashSet<string>(materiasAprobadas);
        }

        public int Legajo { get; }
        public string Nombre { get; }
        public string Email { get; }
        public bool Activo { get; }

        public bool Aprobo(string codigoMateria) => _aprobadas.Contains(codigoMateria);
    }
}
