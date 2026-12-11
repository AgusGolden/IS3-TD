using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace creat_Builder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BuilderDirector Herrero = new BuilderDirector();
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("Menú para construir una espada:");
                Console.WriteLine("1. Construir Espada \"Katana\"");
                Console.WriteLine("2. Construir Espada \"Templaria\"");
                Console.WriteLine("3. Salir");
                Console.WriteLine("Seleccione una opción:");

                string opcion = Console.ReadLine();
                switch (opcion)
                {
                    case "1":
                        EspadaKatana ktn = new EspadaKatana();
                        Herrero.Construye(ktn);
                        Espada ktnConstruida = ktn.ObtenerProducto();
                        ktnConstruida.MostrarInfo();
                        break;

                    case "2":
                        EspadaTemplaria tmp = new EspadaTemplaria();
                        Herrero.Construye(tmp);
                        Espada tmpConstruida = tmp.ObtenerProducto();
                        tmpConstruida.MostrarInfo();
                        break;

                    case "3":
                        Console.WriteLine("Saliendo...");
                        continuar = false;
                        break;

                    default:
                        Console.WriteLine("Opcion invalida");
                        break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }
    }
}
