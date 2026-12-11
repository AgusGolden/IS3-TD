namespace Domain
{
    /// <summary>
    /// Component del Decorator: la interfaz común a los canales concretos
    /// (Email, SMS, WhatsApp) y a todos los decoradores.
    /// </summary>
    public interface INotificador
    {
        string Canal { get; }
        void Enviar(Mensaje mensaje);
    }
}
