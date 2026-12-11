using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Visitor
{
    public class Rectangulo : Forma
    {
        public Rectangulo(double alt, double anch) 
        {
            Ancho = anch;
            Alto = alt;
        }
        public double Ancho { get; private set; }
        public double Alto { get; private set; }

        public override void Aceptar(IVisitor visitante)
        {
            visitante.VisitarRectangulo(this);
        }
    }
}
