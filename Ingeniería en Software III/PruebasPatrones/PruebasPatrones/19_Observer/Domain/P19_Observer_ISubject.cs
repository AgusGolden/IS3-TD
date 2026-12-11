using System.Collections.Generic;

namespace PruebasPatrones.P19_Observer.Domain
{
    public interface P19_Observer_ISubject
    {
        void Suscribir(P19_Observer_IObserver observador);
        void Desuscribir(P19_Observer_IObserver observador);
        IList<string> Notificar(P19_Observer_Noticia noticia);
    }
}
