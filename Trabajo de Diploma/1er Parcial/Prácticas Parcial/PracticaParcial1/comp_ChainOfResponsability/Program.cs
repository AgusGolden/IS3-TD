using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_ChainOfResponsability
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var f1 = new FiltroEspeciales();
            var f2 = new FiltroNumeros();
            var f3 = new FiltroLongitud();
            f1.SetProximo(f2);
            f2.SetProximo(f3);

            bool ejecutando = true;

            while(ejecutando)
            {
                Console.Clear();
                Console.Write("Ingrese una cadena para pasar por el filtro verificador: ");
                string t = Console.ReadLine();

                f1.Filtrar(t);

                Console.Write("Toque cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}
