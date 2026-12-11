using System.Collections.Generic;

namespace Services
{
    /// <summary>Simula el envío de mails: los deja en una bandeja de salida para poder mostrarlos.</summary>
    public class NotificadorEmailSimulado : INotificador
    {
        private readonly List<string> _enviados = new List<string>();

        public IReadOnlyList<string> Enviados => _enviados;

        public void Enviar(string destinatario, string asunto, string cuerpo)
            => _enviados.Add($"{destinatario} | {asunto} | {cuerpo}");
    }
}
