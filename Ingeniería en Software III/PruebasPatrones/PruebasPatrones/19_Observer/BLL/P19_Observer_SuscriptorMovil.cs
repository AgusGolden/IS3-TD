using System;
using PruebasPatrones.P19_Observer.Domain;

namespace PruebasPatrones.P19_Observer.BLL
{
    public class P19_Observer_SuscriptorMovil : P19_Observer_IObserver
    {
        public string NombreUsuario { get; private set; }
    
        public P19_Observer_SuscriptorMovil(string nombreUsuario)
        {
            NombreUsuario = nombreUsuario;
        }
    
        public string Actualizar(P19_Observer_Noticia noticia)
        {
            return $"[Notificación en app de {NombreUsuario}] Nueva noticia en {noticia.Categoria}: '{noticia.Titular}'";
        }
    }
}
