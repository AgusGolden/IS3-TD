using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{
    public class Banda
    {
        List<IObserver> clientes = new List<IObserver>();

        public void Suscribir(IObserver c)
        {
            clientes.Add(c);
        }

        public void Desuscribir(IObserver c)
        {
            clientes.Remove(c);
        }

        public void Notificar()
        {
            foreach(IObserver C in clientes)
            {
                C.Actualizar();
            }
        }
    }
}
