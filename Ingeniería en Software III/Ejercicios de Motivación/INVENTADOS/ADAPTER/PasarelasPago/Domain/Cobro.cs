using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain
{
    /// <summary>Lo que se guarda: la solicitud, cada intento (pasarela por pasarela) y el resultado final.</summary>
    public class Cobro
    {
        private readonly List<ResultadoCobro> _intentos = new List<ResultadoCobro>();

        public Cobro(int id, SolicitudCobro solicitud, DateTime fecha)
        {
            Id = id;
            Solicitud = solicitud;
            Fecha = fecha;
        }

        public int Id { get; }
        public SolicitudCobro Solicitud { get; }
        public DateTime Fecha { get; }
        public IReadOnlyList<ResultadoCobro> Intentos => _intentos;
        public ResultadoCobro Final => _intentos.LastOrDefault();
        public bool Aprobado => Final != null && Final.Aprobado;

        public void RegistrarIntento(ResultadoCobro resultado)
        {
            if (Aprobado)
                throw new InvalidOperationException($"El cobro {Id} ya está aprobado.");
            _intentos.Add(resultado);
        }
    }
}
