using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    public class DulceDeLecheAgregado : AgregadoDecorator
    {
        public DulceDeLecheAgregado(HeladoComponent h) : base(h) { }

        public override double Costo => HeladoBase.Costo + 295;
        public override string Descripcion => HeladoBase.Descripcion + ", Dulce de Leche";
    }
}
