using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Command
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Robot robot = new Robot();
            var adelante = new AdelanteCommand(robot);
            var derecha = new DerechaCommand(robot);
            var izquierda = new IzquierdaCommand(robot);
            ControlRemoto control = new ControlRemoto();

            while (true)
            {
                #region MENU
                Console.Clear();

                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Mover robot adelante");
                Console.WriteLine("2. Mover robot a la izquierda");
                Console.WriteLine("3. Mover robot a la derecha");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opcion: ");

                string input = Console.ReadLine();
                #endregion

                switch (input)
                {
                    case "1":
                        control.SetComando(adelante);
                        control.Accionar();
                        Console.ReadKey();
                        break;

                    case "2":
                        control.SetComando(izquierda);
                        control.Accionar();
                        Console.ReadKey();
                        break;

                    case "3":
                        control.SetComando(derecha);
                        control.Accionar();
                        Console.ReadKey();
                        break;

                    case "4":
                        Console.WriteLine("Saliendo...");
                        Console.ReadKey();
                        return;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;

                }



            }
        }
    }
}
