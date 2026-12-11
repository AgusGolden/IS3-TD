using PruebasPatrones.P09_Decorator.Services;

namespace PruebasPatrones.P09_Decorator.BLL
{
    public class P09_Decorator_NotificacionBLL
    {
        public void RestablecerPassword(string emailDestino, string codigoRecuperacion, P09_Decorator_INotificador notificador)
        {
            if (string.IsNullOrWhiteSpace(emailDestino)) throw new System.ArgumentException("El destinatario es obligatorio.", nameof(emailDestino));
            if (string.IsNullOrWhiteSpace(codigoRecuperacion)) throw new System.ArgumentException("El código es obligatorio.", nameof(codigoRecuperacion));
            if (notificador == null) throw new System.ArgumentNullException(nameof(notificador));
            notificador.Enviar(emailDestino, "Tu código de recuperación es: " + codigoRecuperacion);
        }
    }
}
