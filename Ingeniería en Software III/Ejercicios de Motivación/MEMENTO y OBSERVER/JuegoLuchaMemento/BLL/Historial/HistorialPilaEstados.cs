using System;
using System.Collections.Generic;
using Domain;

namespace BLL.Historial
{
    /// <summary>
    /// Versión 2: una pila de mementos. Cada recuperación vuelve un paso atrás,
    /// y recuperando varias veces se llega de nuevo a la salud inicial (100).
    /// </summary>
    public class HistorialPilaEstados : IHistorialEstados
    {
        private readonly Stack<IMementoPersonaje> _pila = new Stack<IMementoPersonaje>();

        public bool HayEstadoGuardado => _pila.Count > 0;

        public void Guardar(IMementoPersonaje memento)
        {
            if (memento == null)
                throw new ArgumentNullException(nameof(memento));
            _pila.Push(memento);
        }

        public IMementoPersonaje Recuperar()
        {
            if (_pila.Count == 0)
                throw new InvalidOperationException("No hay un estado guardado.");
            return _pila.Pop();
        }
    }
}
