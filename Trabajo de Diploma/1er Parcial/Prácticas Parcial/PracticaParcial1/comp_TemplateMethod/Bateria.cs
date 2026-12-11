using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_TemplateMethod
{
    public class Bateria : Instrumento
    {
        public override void AfinarInstrumento()
        {
            Console.WriteLine("Afinando paneles.");
        }

        public override void ConectarInstrumento()
        {
            Console.WriteLine("Conectando microfonos.");
        }

        public override void ProbarInstrumento()
        {
            Console.WriteLine("Probando fills.");
        }
    }
}
