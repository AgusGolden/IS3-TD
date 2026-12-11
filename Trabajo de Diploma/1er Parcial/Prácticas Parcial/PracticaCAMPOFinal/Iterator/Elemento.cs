using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iterator
{
    public abstract class Elemento
    {
        public abstract string Nombre { get; set; }
        public abstract string FechaSalida { get; set; }
    }
}
