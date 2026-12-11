using System;

namespace PruebasPatrones.P09_Decorator.Services
{
    // Decorator base: implementa P09_Decorator_INotificador y envuelve otro P09_Decorator_INotificador
    public abstract class P09_Decorator_NotificadorDecorator : P09_Decorator_INotificador
    {
        protected readonly P09_Decorator_INotificador Envuelto;
    
        protected P09_Decorator_NotificadorDecorator(P09_Decorator_INotificador envuelto)
        {
            Envuelto = envuelto ?? throw new System.ArgumentNullException(nameof(envuelto));
        }
    
        public virtual void Enviar(string destinatario, string mensaje)
        {
            Envuelto.Enviar(destinatario, mensaje);
        }
    }
}
