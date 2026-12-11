using struct_Bridge.Implementación;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_Bridge.Abstracción
{
    internal class Piramide : Forma
    {
        public Piramide(Color color) : base(color) { }

        public override void Dibujar()
        {
            Console.WriteLine($"Dibujando un Piramide de color {colorDeForma.Pintar()}");
        }
    }
}
