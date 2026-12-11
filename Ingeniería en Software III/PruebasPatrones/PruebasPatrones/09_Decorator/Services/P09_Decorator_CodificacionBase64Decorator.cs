using System;

namespace PruebasPatrones.P09_Decorator.Services
{
    // ConcreteDecorators
    public class P09_Decorator_CodificacionBase64Decorator : P09_Decorator_NotificadorDecorator
    {
        public P09_Decorator_CodificacionBase64Decorator(P09_Decorator_INotificador envuelto) : base(envuelto) { }
    
        public override void Enviar(string destinatario, string mensaje)
        {
            string codificado = "[BASE64:" + Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(mensaje)) + "]";
            base.Enviar(destinatario, codificado);
        }
    }
}
