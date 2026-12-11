using System.Collections.Generic;

namespace PruebasPatrones.P19_Observer.Domain
{
    public class P19_Observer_RevistaElectronica : P19_Observer_ISubject
    {
        private readonly List<P19_Observer_IObserver> _suscriptores = new List<P19_Observer_IObserver>();
        public string Categoria { get; private set; }
    
        public P19_Observer_RevistaElectronica(string categoria)
        {
            Categoria = categoria;
        }
    
        public void Suscribir(P19_Observer_IObserver observador)
        {
            if (observador == null) throw new System.ArgumentNullException(nameof(observador));
            if (!_suscriptores.Contains(observador))
                _suscriptores.Add(observador);
        }
    
        public void Desuscribir(P19_Observer_IObserver observador)
        {
            _suscriptores.Remove(observador);
        }
    
        public IList<string> PublicarNoticia(string titular)
        {
            var noticia = new P19_Observer_Noticia { Categoria = Categoria, Titular = titular };
            return Notificar(noticia);
        }
    
        public IList<string> Notificar(P19_Observer_Noticia noticia)
        {
            var avisos = new List<string>();
            foreach (P19_Observer_IObserver suscriptor in _suscriptores)
            {
                avisos.Add(suscriptor.Actualizar(noticia));
            }
            return avisos;
        }
    }
}
