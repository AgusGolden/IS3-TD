using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    public class VainillaAgregado : AgregadoDecorator
    {
        public VainillaAgregado(HeladoComponent h) : base(h) { }

        public override double Costo => HeladoBase.Costo + 220;
        public override string Descripcion => HeladoBase.Descripcion + ", Vainilla";
    }
}
