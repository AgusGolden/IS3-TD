using System.Collections.Generic;
using System.Linq;

namespace Domain
{
    /// <summary>Lo que devuelve la fachada: éxito con comprobantes, o TODOS los motivos de rechazo.</summary>
    public class ResultadoInscripcion
    {
        private ResultadoInscripcion(IEnumerable<string> comprobantes, IEnumerable<string> motivos)
        {
            Comprobantes = comprobantes.ToList().AsReadOnly();
            Motivos = motivos.ToList().AsReadOnly();
        }

        public bool Exitosa => Motivos.Count == 0;
        public IReadOnlyList<string> Comprobantes { get; }
        public IReadOnlyList<string> Motivos { get; }

        public static ResultadoInscripcion Ok(IEnumerable<string> comprobantes)
            => new ResultadoInscripcion(comprobantes, Enumerable.Empty<string>());

        public static ResultadoInscripcion Rechazada(IEnumerable<string> motivos)
            => new ResultadoInscripcion(Enumerable.Empty<string>(), motivos);
    }
}
