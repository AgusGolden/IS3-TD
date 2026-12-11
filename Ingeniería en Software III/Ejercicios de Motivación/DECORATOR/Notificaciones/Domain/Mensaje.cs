using System;

namespace Domain
{
    /// <summary>
    /// Mensaje a enviar. Es inmutable: cada decorador que necesita cambiarlo
    /// (encriptar, asignar prioridad) obtiene una copia modificada con ConCuerpo/ConPrioridad,
    /// así ningún decorador altera el mensaje que recibió otro.
    /// </summary>
    public class Mensaje
    {
        public Mensaje(string destinatario, string asunto, string cuerpo)
            : this(destinatario, asunto, cuerpo, Prioridad.Normal, encriptado: false)
        {
        }

        private Mensaje(string destinatario, string asunto, string cuerpo, Prioridad prioridad, bool encriptado)
        {
            if (string.IsNullOrWhiteSpace(destinatario))
                throw new ArgumentException("El destinatario es obligatorio.", nameof(destinatario));
            if (string.IsNullOrWhiteSpace(cuerpo))
                throw new ArgumentException("El cuerpo del mensaje es obligatorio.", nameof(cuerpo));

            Destinatario = destinatario;
            Asunto = asunto ?? string.Empty;
            Cuerpo = cuerpo;
            Prioridad = prioridad;
            Encriptado = encriptado;
        }

        public string Destinatario { get; }
        public string Asunto { get; }
        public string Cuerpo { get; }
        public Prioridad Prioridad { get; }
        public bool Encriptado { get; }

        public Mensaje ConCuerpo(string cuerpo, bool encriptado)
            => new Mensaje(Destinatario, Asunto, cuerpo, Prioridad, encriptado);

        public Mensaje ConPrioridad(Prioridad prioridad)
            => new Mensaje(Destinatario, Asunto, Cuerpo, prioridad, Encriptado);
    }
}
