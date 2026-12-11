using System;

namespace PruebasPatrones.P09_Decorator.Services
{
    public class P09_Decorator_NotificadorSms : P09_Decorator_INotificador
    {
        public void Enviar(string destinatario, string mensaje)
        {
            Console.WriteLine($"[SMS -> {destinatario}] {mensaje}");
        }
    }
}
