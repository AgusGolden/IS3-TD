using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace creat_Prototype
{
    internal class CelulaVegetal : Celula
    {
        public bool TieneCloroplastos { get; set; }

        public override Celula Clonar()
        {
            CelulaVegetal clon = new CelulaVegetal();
            clon.size = this.size;
            clon.TieneCloroplastos = this.TieneCloroplastos;
            return clon;
        }
    }
}
