using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Visitor
{
    public abstract class Forma
    {
        public abstract void Aceptar(IVisitor visitante);
    }
}
