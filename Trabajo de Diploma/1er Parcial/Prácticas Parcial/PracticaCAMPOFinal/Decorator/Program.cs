using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decorator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool comprando = true;

            while (comprando) 
            {
                Console.WriteLine("Seleccione su helado:");
                Console.WriteLine("     1. Helado 1/2 KG");
                Console.WriteLine("     2. Helado 1 KG");
                Console.WriteLine("     3. Helado 2 KG");

                char opcion = Console.ReadKey().KeyChar;
                HeladoComponent h = null;
                if (!opcion.Equals('1') && !opcion.Equals('2') && !opcion.Equals('3')) { break; }
                if (opcion == '1') { h = new Helado1I2KG(); }
                if (opcion == '2') { h = new Helado1KG(); }
                if (opcion == '3') { h = new Helado2KG(); }

                bool eligiendo = true;

                while (eligiendo)
                {
                    Console.Clear();
                    Console.WriteLine("Seleccione su helado:");
                    Console.WriteLine("     1. Chocolate");
                    Console.WriteLine("     2. Dulce de Leche");
                    Console.WriteLine("     3. Vainilla");
                    Console.WriteLine("     4. Frambuesa");
                    Console.WriteLine("     0. Terminar");


                    opcion = Console.ReadKey().KeyChar;
                    if (!opcion.Equals('1') && !opcion.Equals('2') && !opcion.Equals('3') && !opcion.Equals('4')) { break; }
                    if (opcion == '1') { h = new ChocolateAgregado(h); }
                    if (opcion == '2') { h = new DulceDeLecheAgregado(h); }
                    if (opcion == '3') { h = new VainillaAgregado(h); }
                    if (opcion == '4') { h = new FrambuesaAgregado(h); }
                }

                Console.WriteLine("");
                Console.WriteLine("");
                Console.WriteLine($"{h.Costo} // {h.Descripcion}");
                Console.ReadKey();
            }
        }
    }
}
