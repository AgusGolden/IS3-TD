using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Visitor
{
    public class Circulo : Forma
    {
        public double Radio {  get; private set; }

        public Circulo(double radio)
        {
            Radio = radio;
        }

        public override void Aceptar(IVisitor visitante)
        {
            visitante.VisitarCirculo(this);
        }
    }
}
