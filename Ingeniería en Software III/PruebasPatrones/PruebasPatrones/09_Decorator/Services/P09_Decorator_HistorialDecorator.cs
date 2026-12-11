using System;

namespace PruebasPatrones.P09_Decorator.Services
{
    public class P09_Decorator_HistorialDecorator : P09_Decorator_NotificadorDecorator
    {
        public P09_Decorator_HistorialDecorator(P09_Decorator_INotificador envuelto) : base(envuelto) { }
    
        public override void Enviar(string destinatario, string mensaje)
        {
            Console.WriteLine($"  [Historial] Registrando envío a {destinatario} ({DateTime.Now:HH:mm:ss})");
            base.Enviar(destinatario, mensaje);
        }
    }
}
