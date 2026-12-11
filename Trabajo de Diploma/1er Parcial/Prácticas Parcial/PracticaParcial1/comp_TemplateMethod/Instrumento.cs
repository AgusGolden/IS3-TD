using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_TemplateMethod
{
    public abstract class Instrumento
    {
        public void PrepararInstrumento()
        {
            ConectarInstrumento();
            AfinarInstrumento();
            ProbarInstrumento();
        }

        public abstract void ConectarInstrumento();
        public abstract void AfinarInstrumento();
        public abstract void ProbarInstrumento();
    }
}
