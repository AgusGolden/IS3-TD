using System;
using Domain;

namespace BLL.Historial
{
    /// <summary>Versión 1: un solo memento. Cada estado nuevo pisa al anterior.</summary>
    public class HistorialUltimoEstado : IHistorialEstados
    {
        private IMementoPersonaje _ultimo;

        public bool HayEstadoGuardado => _ultimo != null;

        public void Guardar(IMementoPersonaje memento)
            => _ultimo = memento ?? throw new ArgumentNullException(nameof(memento));

        public IMementoPersonaje Recuperar()
        {
            if (_ultimo == null)
                throw new InvalidOperationException("No hay un estado guardado.");

            IMementoPersonaje memento = _ultimo;
            _ultimo = null;
            return memento;
        }
    }
}
