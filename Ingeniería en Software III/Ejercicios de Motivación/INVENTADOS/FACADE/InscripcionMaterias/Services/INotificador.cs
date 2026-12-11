namespace Services
{
    public interface INotificador
    {
        void Enviar(string destinatario, string asunto, string cuerpo);
    }
}
