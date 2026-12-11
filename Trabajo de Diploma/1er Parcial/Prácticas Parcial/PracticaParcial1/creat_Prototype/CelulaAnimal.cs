using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace creat_Prototype
{
    internal class CelulaAnimal : Celula
    {
        public float velocidadMovimiento { get; set; }

        public override Celula Clonar()
        {
            CelulaAnimal clon = new CelulaAnimal();
            clon.size = this.size;
            clon.velocidadMovimiento = this.velocidadMovimiento;
            return clon;
        }
    }
}
