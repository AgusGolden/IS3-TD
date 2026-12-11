using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_ChainOfResponsability
{
    public abstract class Filtrador
    {
        protected Filtrador proxFiltro;

        public void SetProximo(Filtrador f) => proxFiltro = f;

        public abstract void Filtrar(string texto);
    }
}
