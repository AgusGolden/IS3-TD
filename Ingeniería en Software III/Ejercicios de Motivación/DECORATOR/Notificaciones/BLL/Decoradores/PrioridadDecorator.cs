using System;
using Domain;

namespace BLL.Decoradores
{
    /// <summary>Asigna la prioridad de entrega del mensaje.</summary>
    public class PrioridadDecorator : NotificadorDecorator
    {
        private readonly Prioridad _prioridad;

        public PrioridadDecorator(INotificador interno, Prioridad prioridad) : base(interno)
        {
            _prioridad = prioridad;
        }

        public override void Enviar(Mensaje mensaje)
        {
            if (mensaje == null)
                throw new ArgumentNullException(nameof(mensaje));

            base.Enviar(mensaje.ConPrioridad(_prioridad));
        }
    }
}
