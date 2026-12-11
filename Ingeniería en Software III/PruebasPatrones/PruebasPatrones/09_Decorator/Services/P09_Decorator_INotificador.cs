using System;

namespace PruebasPatrones.P09_Decorator.Services
{
    // Component
    public interface P09_Decorator_INotificador
    {
        void Enviar(string destinatario, string mensaje);
    }
}
