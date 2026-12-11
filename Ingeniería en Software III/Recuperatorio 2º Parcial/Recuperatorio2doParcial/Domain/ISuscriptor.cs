using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public interface ISuscriptor
    {
        void Notificar(bool conectado, int carga, int tiempoCarga, int tiempoUso);
    }
}