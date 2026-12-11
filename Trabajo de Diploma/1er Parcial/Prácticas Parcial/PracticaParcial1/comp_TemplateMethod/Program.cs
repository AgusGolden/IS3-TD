using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_TemplateMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Instrumento inst = null;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Preparar guitarra");
                Console.WriteLine("2. Preparar piano");
                Console.WriteLine("3. Preparar bateria");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opcion: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        inst = new GuitarrElectrica();
                        inst.PrepararInstrumento();
                        Console.ReadKey();
                        break;

                    case "2":
                        inst = new Piano_Acústico();
                        inst.PrepararInstrumento();
                        Console.ReadKey();
                        break;

                    case "3":
                        inst = new Bateria();
                        inst.PrepararInstrumento();
                        Console.ReadKey();
                        break;

                    case "4":
                        Console.WriteLine("Saliendo...");
                        return;

                    default:
                        Console.WriteLine("Opcion Invalida.");
                        break;
                }
            }
        }
    }
}
