using System;
using System.IO;
using System.Threading;
using Services.Aspectos;
using Domain;

namespace Services.Notificadores
{
    /// <summary>
    /// Concrete Component: API de WhatsApp. Simulado, con una demora de 1 segundo
    /// que emula la latencia de la API (la usa la versión b del punto 2).
    /// </summary>
    public class WhatsAppNotificador : INotificador
    {
        private const int LatenciaSimuladaMs = 1000;
        private readonly TextWriter _salida;

        public WhatsAppNotificador(TextWriter salida)
        {
            _salida = salida ?? throw new ArgumentNullException(nameof(salida));
        }

        public string Canal => "WhatsApp";

        [Cronometrado]
        public void Enviar(Mensaje mensaje)
        {
            if (mensaje == null)
                throw new ArgumentNullException(nameof(mensaje));

            Thread.Sleep(LatenciaSimuladaMs);
            _salida.WriteLine($"    [WhatsApp -> {mensaje.Destinatario}] ({mensaje.Prioridad}) {mensaje.Cuerpo}");
        }
    }
}
