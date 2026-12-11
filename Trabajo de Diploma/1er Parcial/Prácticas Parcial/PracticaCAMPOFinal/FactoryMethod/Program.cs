using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod
{
    internal class Program
    {
        private static Fabrica fabrica;
        private static Componente componente;
        static void Main(string[] args)
        {
            fabrica = new FabricaAMD();
            componente = fabrica.CrearComponente("Procesador");
            componente.Mostrar();
            componente = fabrica.CrearComponente("Grafica");
            componente.Mostrar();

            Console.WriteLine("");

            fabrica = new FabricaINTEL();
            componente = fabrica.CrearComponente("Procesador");
            componente.Mostrar();
            componente = fabrica.CrearComponente("Grafica");
            componente.Mostrar();

            Console.ReadKey();  

        }
    }
}
