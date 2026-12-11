using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    public class FrambuesaAgregado : AgregadoDecorator
    {
        public FrambuesaAgregado(HeladoComponent h) : base(h) { }

        public override double Costo => HeladoBase.Costo + 233;
        public override string Descripcion => HeladoBase.Descripcion + ", Frambuesa";
    }
}
