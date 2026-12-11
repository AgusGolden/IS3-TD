using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod
{
    public class FabricaINTEL : Fabrica
    {
        public override Componente CrearComponente(string Tipo)
        {
            if (Tipo == "Grafica")
            {
                return new Grafica("Intel");
            }
            if (Tipo == "Procesador")
            {
                return new Procesador("Intel");
            }
            return null;
        }
    }
}
