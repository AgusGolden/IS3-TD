using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.Observer
{
    public interface ISujetoPedido
    {
        void Suscribir(IObserverPedido observer);
        void Desuscribir(IObserverPedido observer);
        void Notificar();
    }
}
