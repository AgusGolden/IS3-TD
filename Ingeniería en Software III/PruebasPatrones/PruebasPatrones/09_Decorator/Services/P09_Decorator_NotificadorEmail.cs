using System;

namespace PruebasPatrones.P09_Decorator.Services
{
    // ConcreteComponent
    public class P09_Decorator_NotificadorEmail : P09_Decorator_INotificador
    {
        public void Enviar(string destinatario, string mensaje)
        {
            Console.WriteLine($"[Email -> {destinatario}] {mensaje}");
        }
    }
}
