using System;

namespace PruebasPatrones.P09_Decorator.Services
{
    public class P09_Decorator_PrioridadAltaDecorator : P09_Decorator_NotificadorDecorator
    {
        public P09_Decorator_PrioridadAltaDecorator(P09_Decorator_INotificador envuelto) : base(envuelto) { }
    
        public override void Enviar(string destinatario, string mensaje)
        {
            base.Enviar(destinatario, "[PRIORIDAD ALTA] " + mensaje);
        }
    }
}
