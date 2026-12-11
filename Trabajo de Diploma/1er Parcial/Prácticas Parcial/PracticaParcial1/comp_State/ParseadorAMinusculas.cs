using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_State
{
    public class ParseadorAMinusculas : IState
    {
        public void ManejarSolicitud(Parseador p)
        {
            Console.WriteLine(p.Texto.ToLower());
        }

    }
}
