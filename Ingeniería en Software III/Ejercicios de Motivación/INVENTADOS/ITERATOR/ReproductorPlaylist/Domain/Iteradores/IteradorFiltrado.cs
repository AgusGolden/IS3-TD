using System;

namespace Domain.Iteradores
{
    /// <summary>
    /// Envuelve a CUALQUIER otro iterador y saltea lo que no cumple el filtro.
    /// Así se combinan: "aleatorio + solo rock + sin explícitas" sin escribir un iterador por combinación.
    /// </summary>
    public sealed class IteradorFiltrado<T> : IIterador<T> where T : class
    {
        private readonly IIterador<T> _interno;
        private readonly Func<T, bool> _filtro;
        private T _proximo;

        public IteradorFiltrado(IIterador<T> interno, Func<T, bool> filtro)
        {
            _interno = interno ?? throw new ArgumentNullException(nameof(interno));
            _filtro = filtro ?? throw new ArgumentNullException(nameof(filtro));
        }

        public bool HaySiguiente()
        {
            while (_proximo == null && _interno.HaySiguiente())
            {
                T candidato = _interno.Siguiente();
                if (_filtro(candidato)) _proximo = candidato;
            }
            return _proximo != null;
        }

        public T Siguiente()
        {
            if (!HaySiguiente()) throw new InvalidOperationException("No hay más elementos que cumplan el filtro.");
            T actual = _proximo;
            _proximo = null;
            return actual;
        }

        public void Reiniciar()
        {
            _proximo = null;
            _interno.Reiniciar();
        }
    }
}
