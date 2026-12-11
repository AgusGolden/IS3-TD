using AbstractFactory.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactory
{
    public class FabricaIbanez : Fabrica
    {
        public override Bajo CrearBajo()
        {
            return new BajoIbanez();
        }

        public override Guitarra CrearGuitarra()
        {
            return new GuitarraIbanez();
        }
    }
}
