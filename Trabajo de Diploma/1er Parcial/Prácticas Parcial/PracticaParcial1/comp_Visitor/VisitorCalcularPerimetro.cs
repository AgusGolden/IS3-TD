using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Visitor
{
    internal class VisitorCalcularPerimetro : IVisitor
    {
        public void VisitarCirculo(Circulo c)
        {
            double perimetro = 2 * Math.PI * c.Radio;
            Console.WriteLine($"El perimetro del circulo de radio {c.Radio} es igual a {perimetro}");
        }

        public void VisitarRectangulo(Rectangulo r)
        {
            double perimetro = 2 * (r.Alto + r.Ancho);
            Console.WriteLine($"El perimetro del rectangulo de ancho {r.Ancho} y de alto {r.Alto} es igual a {perimetro}");
        }

        public void VisitarTriangulo(Triangulo t)
        {
            double perimetro = t.Base + t.Altura + Math.Sqrt(Math.Pow(t.Base, 2) + Math.Pow(t.Altura, 2));
            Console.WriteLine($"El perimetro del rectangulo de base {t.Base} y de alto {t.Altura} es igual a {perimetro}");
        }
    }
}
