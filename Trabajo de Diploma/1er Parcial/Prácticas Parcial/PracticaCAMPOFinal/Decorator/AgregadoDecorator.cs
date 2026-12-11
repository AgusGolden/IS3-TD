using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    public abstract class AgregadoDecorator : HeladoComponent
    {
        protected HeladoComponent HeladoBase {  get; set; }

        public AgregadoDecorator(HeladoComponent h)
        {
            HeladoBase = h;
        }
    }
}
