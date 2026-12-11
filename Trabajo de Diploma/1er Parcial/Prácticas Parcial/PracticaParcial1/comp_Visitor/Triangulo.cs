using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Visitor
{
    public class Triangulo : Forma
    {
        public double Base { get; private set; }
        public double Altura { get; private set; }

        public Triangulo(double @base, double altura)
        {
            Base = @base;
            Altura = altura;
        }

        public override void Aceptar(IVisitor visitante)
        {
            visitante.VisitarTriangulo(this);
        }
    }
}
