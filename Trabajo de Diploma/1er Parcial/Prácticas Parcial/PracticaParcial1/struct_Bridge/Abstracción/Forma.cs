using struct_Bridge.Implementación;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_Bridge.Abstracción
{
    internal abstract class Forma
    {
        protected Color colorDeForma;

        public Forma(Color color)
        {
            colorDeForma = color;
        }

        public abstract void Dibujar();
    }
}
