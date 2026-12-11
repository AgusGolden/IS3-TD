using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public abstract class Dispositivo
    {
        //a la clase general dispositivo se le crea el voltaje. Puede ser cualquier valor total
        //no se va a instanciar en ningun momento
        public virtual int Voltaje { get; set; } = 0;
    }
}
