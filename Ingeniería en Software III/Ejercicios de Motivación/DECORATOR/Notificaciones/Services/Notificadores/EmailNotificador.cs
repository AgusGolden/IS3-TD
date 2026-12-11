using System;
using System.Net.Mail;
using System.Text;
using Services.Aspectos;
using Domain;

namespace Services.Notificadores
{
    /// <summary>
    /// Concrete Component: envía por correo con System.Net.Mail. No sabe nada de
    /// encriptación, historial ni prioridad "de negocio": eso lo agregan los decoradores.
    /// Solo traduce la prioridad del mensaje a la del correo.
    /// </summary>
    public class EmailNotificador : INotificador
    {
        private readonly Func<SmtpClient> _crearCliente;
        private readonly string _remitente;

        /// <param name="crearCliente">Cómo construir el cliente SMTP (servidor real, o carpeta de pickup para pruebas).</param>
        public EmailNotificador(Func<SmtpClient> crearCliente, string remitente)
        {
            _crearCliente = crearCliente ?? throw new ArgumentNullException(nameof(crearCliente));
            if (string.IsNullOrWhiteSpace(remitente))
                throw new ArgumentException("El remitente es obligatorio.", nameof(remitente));
            _remitente = remitente;
        }

        public string Canal => "Email";

        [Cronometrado]
        public void Enviar(Mensaje mensaje)
        {
            if (mensaje == null)
                throw new ArgumentNullException(nameof(mensaje));

            using (var correo = new MailMessage(_remitente, mensaje.Destinatario, mensaje.Asunto, mensaje.Cuerpo))
            using (SmtpClient cliente = _crearCliente())
            {
                correo.BodyEncoding = Encoding.UTF8;
                correo.SubjectEncoding = Encoding.UTF8;
                correo.BodyTransferEncoding = System.Net.Mime.TransferEncoding.QuotedPrintable;
                correo.Priority = AMailPriority(mensaje.Prioridad);
                cliente.Send(correo);
            }
        }

        private static MailPriority AMailPriority(Prioridad prioridad)
        {
            switch (prioridad)
            {
                case Prioridad.Alta: return MailPriority.High;
                case Prioridad.Baja: return MailPriority.Low;
                default: return MailPriority.Normal;
            }
        }
    }
}
