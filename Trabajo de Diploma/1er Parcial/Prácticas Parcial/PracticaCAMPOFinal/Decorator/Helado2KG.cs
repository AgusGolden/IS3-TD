using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    public class Helado2KG : HeladoComponent
    {
        public override double Costo => 4200;
        public override string Descripcion => "Helado de 2 KG";
    }
}
