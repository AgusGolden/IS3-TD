using System.Collections.Generic;

namespace PruebasPatrones.P19_Observer.Domain
{
    public interface P19_Observer_IObserver
    {
        string Actualizar(P19_Observer_Noticia noticia);
    }
}
