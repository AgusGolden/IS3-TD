using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_TemplateMethod
{
    public class Piano_Acústico : Instrumento
    {
        public override void AfinarInstrumento()
        {
            Console.WriteLine("Tensando cuerdas de los martillos.");
        }

        public override void ConectarInstrumento()
        {
            Console.WriteLine("Tensando cuerdas de los martillos.");
        }

        public override void ProbarInstrumento()
        {
            Console.WriteLine("Tocando un arpegio de prueba.");
        }
    }
}
