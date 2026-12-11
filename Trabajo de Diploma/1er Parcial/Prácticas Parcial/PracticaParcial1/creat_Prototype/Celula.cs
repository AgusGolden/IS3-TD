using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace creat_Prototype
{
    internal abstract class Celula
    {
        public int size { get; set; }

        public virtual Celula Clonar() { return null; }
    }
}
