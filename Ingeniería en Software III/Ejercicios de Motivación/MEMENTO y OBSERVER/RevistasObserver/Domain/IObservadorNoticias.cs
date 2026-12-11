namespace Domain
{
    /// <summary>Observer: cualquiera que quiera enterarse de las noticias nuevas.</summary>
    public interface IObservadorNoticias
    {
        void Notificar(Noticia noticia);
    }
}
