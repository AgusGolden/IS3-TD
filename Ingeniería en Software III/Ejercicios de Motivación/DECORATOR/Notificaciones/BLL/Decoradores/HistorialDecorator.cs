using System;
using Domain;

namespace BLL.Decoradores
{
    /// <summary>
    /// Registra el envío en el historial. Registra DESPUÉS de delegar:
    /// si el envío falla, no queda un registro de algo que no salió.
    /// </summary>
    public class HistorialDecorator : NotificadorDecorator
    {
        private readonly IHistorialNotificacionesRepository _historial;

        public HistorialDecorator(INotificador interno, IHistorialNotificacionesRepository historial) : base(interno)
        {
            _historial = historial ?? throw new ArgumentNullException(nameof(historial));
        }

        public override void Enviar(Mensaje mensaje)
        {
            if (mensaje == null)
                throw new ArgumentNullException(nameof(mensaje));

            base.Enviar(mensaje);
            _historial.Agregar(new RegistroNotificacion(DateTime.Now, Canal, mensaje.Destinatario,
                                                        mensaje.Asunto, mensaje.Prioridad, mensaje.Encriptado));
        }
    }
}
