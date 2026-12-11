using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Visitor
{
    internal class VisitorCalcularArea : IVisitor
    {
        public void VisitarCirculo(Circulo c)
        {
            double area = Math.PI * Math.Pow(c.Radio, 2);
            Console.WriteLine($"El area del circulo de radio {c.Radio} es igual a {area}");
        }

        public void VisitarRectangulo(Rectangulo r)
        {
            double area = r.Ancho * r.Alto;
            Console.WriteLine($"El area del rectangulo de ancho {r.Ancho} y de alto {r.Alto} es igual a {area}");
        }

        public void VisitarTriangulo(Triangulo t)
        {
            double area = t.Altura * t.Base;
            Console.WriteLine($"El area del rectangulo de base {t.Base} y de alto {t.Altura} es igual a {area}");
        }
    }
}
