using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Visitor
{
    public interface IVisitor
    {
        void VisitarCirculo(Circulo c);
        void VisitarRectangulo(Rectangulo r);
        void VisitarTriangulo(Triangulo t);
    }
}
