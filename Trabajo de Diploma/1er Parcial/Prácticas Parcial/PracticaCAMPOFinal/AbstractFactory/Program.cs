using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Fabrica FF = new FabricaFender();
            Fabrica FI = new FabricaIbanez();
            Guitarra G;
            Bajo B;


            G = FF.CrearGuitarra();
            Console.WriteLine(G.GetType().ToString());

            G = FI.CrearGuitarra();
            Console.WriteLine(G.GetType().ToString());

            B = FF.CrearBajo();
            Console.WriteLine(B.GetType().ToString());

            B = FI.CrearBajo();
            Console.WriteLine(B.GetType().ToString());

            Console.ReadKey();

        }
    }
}
