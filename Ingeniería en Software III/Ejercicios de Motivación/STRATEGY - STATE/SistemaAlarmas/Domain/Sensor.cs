using System;
using System.Collections.Generic;

namespace Domain
{
    /// <summary>Sujeto observado. Cuando detecta un evento, avisa a todas sus alarmas.</summary>
    public class Sensor
    {
        private readonly List<IObservadorSensor> _observadores = new List<IObservadorSensor>();

        public Sensor(string ubicacion)
        {
            if (string.IsNullOrWhiteSpace(ubicacion))
                throw new ArgumentException("La ubicación del sensor es obligatoria.", nameof(ubicacion));

            Ubicacion = ubicacion;
        }

        public string Ubicacion { get; }

        public void Suscribir(IObservadorSensor observador)
        {
            if (observador == null)
                throw new ArgumentNullException(nameof(observador));
            if (!_observadores.Contains(observador))
                _observadores.Add(observador);
        }

        public void Desuscribir(IObservadorSensor observador) => _observadores.Remove(observador);

        public void DetectarEvento()
        {
            // Copia defensiva: un observador podría desuscribirse mientras se notifica.
            foreach (IObservadorSensor observador in _observadores.ToArray())
                observador.Disparar(this);
        }
    }
}
