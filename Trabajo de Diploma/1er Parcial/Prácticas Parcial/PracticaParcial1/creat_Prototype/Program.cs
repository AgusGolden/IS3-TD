using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace creat_Prototype
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AdminPrototipos admin = new AdminPrototipos();
            List<Celula> list = new List<Celula>();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Menú de clonación de celulas:");
                Console.WriteLine("1. Clonar Celula Animal Rapida");
                Console.WriteLine("2. Clonar Celula Animal Lenta");
                Console.WriteLine("3. Clonar Celula Vegetal Con Cloroplastos");
                Console.WriteLine("4. Clonar Celula Vegetal Sin Cloroplastos");
                Console.WriteLine("5. Contar Cantidad de celulas clonadas");
                Console.WriteLine("6. Salir");
                Console.WriteLine("Seleccione una opción:");

                string opcion = Console.ReadLine();
                switch (opcion)
                {
                    case "1":
                        list.Add(admin.ClonarPrototipo("CelulaAnimalRapida"));
                        Console.WriteLine("Celula Animal Rapida Clonada");
                        break;

                    case "2":
                        list.Add(admin.ClonarPrototipo("CelulaAnimalLenta"));
                        Console.WriteLine("Celula Animal Lenta Clonada");
                        break;

                    case "3":
                        list.Add(admin.ClonarPrototipo("CelulaVegetalConCloroplastos"));
                        Console.WriteLine("Celula Vegetal Con Cloroplastos Clonada");
                        break;

                    case "4":
                        list.Add(admin.ClonarPrototipo("CelulaVegetalSinCloroplastos"));
                        Console.WriteLine("Celula Vegetal Sin Cloroplastos Clonada");
                        break;

                    case "5":
                        Console.WriteLine($"Actualmente hay {list.Count} celulas");
                        break;

                }

                Console.ReadKey();
            }
        }
    }
}
