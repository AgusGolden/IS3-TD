using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator
{
    public class Hangar
    {
        public string Codigo { get; set; }
        public string Estado { get; set; }
        public Avion AvionEnHangar { get; set; }

        public Hangar(string nCod) 
        {
            Codigo = nCod;
            Estado = "Vacio";
        }

        public Avion AvionGuardado 
        {
            get { return AvionEnHangar; }
            set 
            {
                if (value == null) { Estado = "Vacio"; }
                if (value != null) { Estado = "Lleno"; }

                AvionEnHangar = value;
            }
        }
    }
}
