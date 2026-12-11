using AbstractFactory.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactory
{
    public class FabricaFender : Fabrica
    {
        public override Bajo CrearBajo()
        {
            return new BajoFender();
        }

        public override Guitarra CrearGuitarra()
        {
            return new GuitarraFender();
        }
    }
}
