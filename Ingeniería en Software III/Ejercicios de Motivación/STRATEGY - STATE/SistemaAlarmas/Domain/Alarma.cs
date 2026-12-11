using System;
using System.Collections.Generic;

namespace Domain
{
    /// <summary>
    /// Contexto del Strategy. Disparar() ya no tiene un if por abono:
    /// delega en la estrategia que tenga asignada esta instalación.
    /// </summary>
    public class Alarma : IObservadorSensor
    {
        private readonly List<RegistroDisparo> _historial = new List<RegistroDisparo>();
        private IEstrategiaDisparo _estrategia;

        public Alarma(string sitio, long frecuencia, int timbre, IEstrategiaDisparo estrategia)
        {
            if (string.IsNullOrWhiteSpace(sitio))
                throw new ArgumentException("El sitio es obligatorio.", nameof(sitio));
            if (frecuencia <= 0)
                throw new ArgumentOutOfRangeException(nameof(frecuencia), "La frecuencia debe ser mayor a 0.");

            Sitio = sitio;
            Frecuencia = frecuencia;
            Timbre = timbre;
            CambiarEstrategia(estrategia);
        }

        public string Sitio { get; }
        public long Frecuencia { get; }
        public int Timbre { get; }

        public Abono Abono => _estrategia.Abono;

        public IReadOnlyList<RegistroDisparo> Historial => _historial;

        /// <summary>Permite cambiar el algoritmo en tiempo de ejecución (pregunta 2).</summary>
        public void CambiarEstrategia(IEstrategiaDisparo estrategia)
        {
            _estrategia = estrategia ?? throw new ArgumentNullException(nameof(estrategia));
        }

        public void Disparar(Sensor origen)
        {
            if (origen == null)
                throw new ArgumentNullException(nameof(origen));

            string detalle = _estrategia.Disparar(this, origen);
            _historial.Add(new RegistroDisparo(DateTime.Now, Abono, origen.Ubicacion, detalle));
        }
    }
}
