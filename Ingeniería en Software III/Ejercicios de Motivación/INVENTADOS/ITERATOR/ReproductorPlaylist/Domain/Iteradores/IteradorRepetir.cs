using System;

namespace Domain.Iteradores
{
    /// <summary>Repite N vueltas el recorrido de otro iterador (modo "repetir lista").</summary>
    public sealed class IteradorRepetir<T> : IIterador<T>
    {
        private readonly IIterador<T> _interno;
        private readonly int _vueltas;
        private int _vueltaActual = 1;

        public IteradorRepetir(IIterador<T> interno, int vueltas)
        {
            if (vueltas < 1) throw new ArgumentException("Al menos una vuelta.");
            _interno = interno ?? throw new ArgumentNullException(nameof(interno));
            _vueltas = vueltas;
        }

        public int VueltaActual => _vueltaActual;

        public bool HaySiguiente()
        {
            if (_interno.HaySiguiente()) return true;
            if (_vueltaActual >= _vueltas) return false;
            _vueltaActual++;
            _interno.Reiniciar();
            return _interno.HaySiguiente();
        }

        public T Siguiente()
        {
            if (!HaySiguiente()) throw new InvalidOperationException("No hay más elementos.");
            return _interno.Siguiente();
        }

        public void Reiniciar()
        {
            _vueltaActual = 1;
            _interno.Reiniciar();
        }
    }
}
