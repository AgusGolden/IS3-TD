using System;

namespace Domain
{
    public class RegistroNotificacion
    {
        public RegistroNotificacion(DateTime fecha, string canal, string destinatario, string asunto,
                                    Prioridad prioridad, bool encriptado)
        {
            Fecha = fecha;
            Canal = canal;
            Destinatario = destinatario;
            Asunto = asunto;
            Prioridad = prioridad;
            Encriptado = encriptado;
        }

        public DateTime Fecha { get; }
        public string Canal { get; }
        public string Destinatario { get; }
        public string Asunto { get; }
        public Prioridad Prioridad { get; }
        public bool Encriptado { get; }
    }
}
