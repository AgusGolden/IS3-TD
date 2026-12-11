using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_Proxy
{
    internal class Banco
    {
        private float Dinero = 45038;
        public float ConsultarSaldo()
        {
            return Dinero;
        }
        public float ConsultarPrevisionDeSaldo()
        {
            return (float)(Dinero * 1.07);
        }
    }
}
