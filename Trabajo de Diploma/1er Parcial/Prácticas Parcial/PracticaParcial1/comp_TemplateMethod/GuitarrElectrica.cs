using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_TemplateMethod
{
    public class GuitarrElectrica : Instrumento
    {
        public override void AfinarInstrumento()
        {
            Console.WriteLine("Afinando guitarra electrica.");
        }

        public override void ConectarInstrumento()
        {
            Console.WriteLine("Conectando guitarra electrica al amplificador.");
        }

        public override void ProbarInstrumento()
        {
            Console.WriteLine("Tocando un riff de prueba.");
        }
    }
}
