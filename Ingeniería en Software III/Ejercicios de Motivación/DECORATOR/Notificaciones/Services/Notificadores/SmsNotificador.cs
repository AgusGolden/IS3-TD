using System;
using System.IO;
using Domain;

namespace Services.Notificadores
{
    /// <summary>
    /// Concrete Component: SMS. Simulado (no hay un proveedor contratado):
    /// escribe lo que se enviaría en la salida que le pasen.
    /// </summary>
    public class SmsNotificador : INotificador
    {
        private readonly TextWriter _salida;

        public SmsNotificador(TextWriter salida)
        {
            _salida = salida ?? throw new ArgumentNullException(nameof(salida));
        }

        public string Canal => "SMS";

        public void Enviar(Mensaje mensaje)
        {
            if (mensaje == null)
                throw new ArgumentNullException(nameof(mensaje));

            _salida.WriteLine($"    [SMS -> {mensaje.Destinatario}] ({mensaje.Prioridad}) {mensaje.Cuerpo}");
        }
    }
}
