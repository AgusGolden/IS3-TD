using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iterator
{
    public abstract class Iterador
    {
        public abstract void Primero();
        public abstract void Siguiente();
        public abstract bool Termino();
        public abstract Elemento Actual();
    }
}
