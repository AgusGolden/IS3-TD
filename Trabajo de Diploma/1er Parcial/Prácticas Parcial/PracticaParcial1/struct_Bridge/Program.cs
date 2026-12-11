using struct_Bridge.Abstracción;
using struct_Bridge.Implementación;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_Bridge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nForma = "";
            string nColor = "";
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Menú de pintado de objetos");
                Console.WriteLine("1. Elegir Cubo");
                Console.WriteLine("2. Elegir Esfera");
                Console.WriteLine("3. Elegir Piramide");
                Console.WriteLine("4. Elegir color Rojo");
                Console.WriteLine("5. Elegir color Amarillo");
                Console.WriteLine("6. Elegir color Indigo");
                Console.WriteLine("7. Generar forma");
                Console.WriteLine("8. Salir");
                Console.WriteLine("");
                Console.WriteLine($"Forma Elegida: {nForma}");
                Console.WriteLine($"Forma Elegida: {nColor}");
                Console.WriteLine("");
                Console.WriteLine("Seleccione una opción:");

                string opcion = Console.ReadLine();
                switch (opcion)
                {
                    case "1":
                        nForma = "Cubo";
                        break;

                    case "2":
                        nForma = "Esfera";
                        break;

                    case "3":
                        nForma = "Piramide";
                        break;

                    case "4":
                        nColor = "Rojo";
                        break;

                    case "5":
                        nColor = "Amarillo";
                        break;

                    case "6":
                        nColor = "Indigo";
                        break;

                    case "7":
                        Color selectedColor = null;
                        Forma selectedForma = null;
                        if (nColor == "Rojo") { selectedColor = new Rojo(); }
                        if (nColor == "Amarillo") { selectedColor = new Amarillo(); }
                        if (nColor == "Indigo") { selectedColor = new Indigo(); }
                        if (nForma == "Cubo") { selectedForma = new Cubo(selectedColor); }
                        if (nForma == "Esfera") { selectedForma = new Esfera(selectedColor); }
                        if (nForma == "Piramide") { selectedForma = new Piramide(selectedColor); }

                        if(selectedColor != null && selectedForma != null)
                        {
                            selectedForma.Dibujar();
                            selectedForma = null;
                            nForma = "";
                            selectedColor = null;
                            nColor = "";
                        }
                        else
                        {
                            Console.WriteLine("Falta seleccionar uno o los dos elementos.");
                        }

                        Console.ReadKey();
                        break;

                    case "8":
                        return;

                    default:
                        Console.WriteLine("Opcion ingresada inexistente");
                        break;
                }
            }
        }
    }
}
