using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    public class Helado1KG : HeladoComponent
    {
        public override double Costo => 2850;
        public override string Descripcion => "Helado de 1 KG";
    }
}
