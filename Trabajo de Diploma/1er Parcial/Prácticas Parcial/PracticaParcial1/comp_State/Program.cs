using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace comp_State
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Parseador p = new Parseador(new ParseadorAMayusculas());

            while (true)
            {
                Console.Clear();
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Escribir texto y parsearlo");
                Console.WriteLine("2. Cambiar a Parseador a Mayusculas");
                Console.WriteLine("3. Cambiar a Parseador a Minusculas");
                Console.WriteLine("4. Cambiar a Parseador a Hexadecimal");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opcion: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.Write("Escriba aqui: ");
                        string texto = Console.ReadLine();
                        p.Ejecutar(texto);
                        Console.ReadKey();
                        break;

                    case "2":
                        p.SetEstado(new ParseadorAMayusculas());
                        Console.WriteLine("Parseador cambiado a Parseador a Mayusculas.");
                        Console.ReadKey();
                        break;

                    case "3":
                        p.SetEstado(new ParseadorAMinusculas());
                        Console.WriteLine("Parseador cambiado a Parseador a Minusculas.");
                        Console.ReadKey();
                        break;

                    case "4":
                        p.SetEstado(new ParseadorAHexadecimal());
                        Console.WriteLine("Parseador cambiado a Parseador a Hexadecimal.");
                        Console.ReadKey();
                        break;

                    case "5":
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
