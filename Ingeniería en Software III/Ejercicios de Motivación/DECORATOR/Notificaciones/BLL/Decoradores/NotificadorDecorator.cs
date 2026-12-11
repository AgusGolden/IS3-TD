using System;
using Domain;

namespace BLL.Decoradores
{
    /// <summary>
    /// Decorator base: implementa INotificador y envuelve a otro INotificador
    /// (un canal concreto u otro decorador). Por defecto solo delega.
    /// </summary>
    public abstract class NotificadorDecorator : INotificador
    {
        protected NotificadorDecorator(INotificador interno)
        {
            Interno = interno ?? throw new ArgumentNullException(nameof(interno));
        }

        protected INotificador Interno { get; }

        public string Canal => Interno.Canal;

        public virtual void Enviar(Mensaje mensaje) => Interno.Enviar(mensaje);
    }
}
