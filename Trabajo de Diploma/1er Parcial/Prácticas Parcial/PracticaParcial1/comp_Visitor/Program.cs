using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Visitor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el radio del circulo: ");
            Forma Circulo = new Circulo(Convert.ToDouble(Console.ReadLine()));

            Console.Write("");
            Console.Write("Ingrese la altura del rectangulo: ");
            double altura1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese la anchura del rectangulo: ");
            double altura2 = Convert.ToDouble(Console.ReadLine());
            Forma Rectangulo = new Rectangulo(altura1, altura2);

            Console.Write("");
            Console.Write("Ingrese la altura del triangulo: ");
            double altura1_1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese la anchura de la base del triangulo: ");
            double altura2_2 = Convert.ToDouble(Console.ReadLine());
            Forma Triangulo = new Triangulo(altura1_1, altura2_2);

            bool datosCargados = false;

            VisitorCalcularArea vArea = new VisitorCalcularArea();
            VisitorCalcularPerimetro vPerimetro = new VisitorCalcularPerimetro();

            Console.Clear();

            while (true)
            {
                Console.WriteLine("Datos cargados correctamente!");
                if(datosCargados == true)
                {
                    Console.Clear();
                }
                datosCargados = true;

                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Visitar Circulo y calcular su area");
                Console.WriteLine("2. Visitar Circulo y calcular su perimetro");
                Console.WriteLine("3. Visitar Rectangulo y calcular su area");
                Console.WriteLine("4. Visitar Rectangulo y calcular su perimetro");
                Console.WriteLine("5. Visitar Triangulo y calcular su area");
                Console.WriteLine("6. Visitar Triangulo y calcular su perimetro");
                Console.WriteLine("7. Salir");
                Console.Write("Seleccione una opcion: ");

                string opcion = Console.ReadLine();

                switch(opcion)
                {
                    case "1":
                        Circulo.Aceptar(vArea);
                        Console.ReadKey();
                        break;

                    case "2":
                        Circulo.Aceptar(vPerimetro);
                        Console.ReadKey();
                        break;

                    case "3":
                        Rectangulo.Aceptar(vArea);
                        Console.ReadKey();
                        break;

                    case "4":
                        Rectangulo.Aceptar(vPerimetro);
                        Console.ReadKey();
                        break;

                    case "5":
                        Triangulo.Aceptar(vArea);
                        Console.ReadKey();
                        break;

                    case "6":
                        Triangulo.Aceptar(vPerimetro);
                        Console.ReadKey();
                        break;

                    case "7":
                        return;

                    default:
                        break;

                }
            }
        }
    }
}
