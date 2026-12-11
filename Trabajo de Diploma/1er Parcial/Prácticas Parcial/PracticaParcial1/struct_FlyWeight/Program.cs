using struct_FlyWeight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_FlyWeight
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<VehiculoConcreto> vehiculosGuardados = new List<VehiculoConcreto>();
            FlyweightFactory factory = new FlyweightFactory();

            bool Ejecutando = true;

            while(Ejecutando)
            {
                Console.Clear();
                Console.WriteLine("1. Agregar Auto");
                Console.WriteLine("2. Listar todos los autos");
                Console.WriteLine("3. Listar tipos de autos");
                Console.WriteLine("4. Buscar por Patente");
                Console.WriteLine("5. Listar por Marca");
                Console.WriteLine("6. Salir");
                Console.WriteLine("");
                Console.Write("Ingrese una opción: ");
                string opcion = Console.ReadLine();
                Console.WriteLine("");
                Console.WriteLine("");
                switch (opcion)
                {
                    case "1":
                        VehiculoFW vfw = new VehiculoFW();
                        VehiculoConcreto vc = new VehiculoConcreto();
                        Console.Write("Ingrese la marca del vehiculo: ");
                        vfw.Marca = Console.ReadLine();

                        Console.Write("Ingrese el modelo del vehiculo: ");
                        vfw.Modelo = Console.ReadLine();

                        Console.Write("Ingrese el color del vehiculo: ");
                        vfw.Color = Console.ReadLine();

                        Console.Write("Ingrese la matricula del vehiculo: ");
                        vc.Matricula = Console.ReadLine();

                        Console.Write("Ingrese el dni del conductor del vehiculo: ");
                        vc.DNIConductor = Convert.ToInt32(Console.ReadLine());

                        vehiculosGuardados.Add(factory.AgregarVehiculo(vfw, vc));
                        break;

                    case "2":
                        foreach (VehiculoConcreto v in vehiculosGuardados)
                        {
                            Console.WriteLine(v.MostrarDatos());
                        }
                        break;

                    case "3":
                        factory.ListarFlyweights();
                        break;

                    case "4":
                        Console.Write("Ingrese la matricula del vehiculo a buscar: ");
                        string matricula = Console.ReadLine();
                        foreach (VehiculoConcreto v in vehiculosGuardados)
                        {
                            if (v.Matricula == matricula) Console.WriteLine(v.MostrarDatos());
                            break;
                        }
                        break;

                    case "5":
                        factory.ListarPorMarca();
                        break;

                    case "6":
                        Ejecutando = false;
                        break;

                    default:
                        break;

                }

                if (Ejecutando)
                {
                    Console.Write("Pulse una tecla para volver al menu");
                    Console.ReadKey();
                }
            }

        }
    }
}



//VehiculoFW vfw1 = new VehiculoFW();
//VehiculoConcreto vc1 = new VehiculoConcreto();
//vfw1.Marca = "Honda";
//vfw1.Modelo = "CRV";
//vfw1.Color = "Blanco";
//vc1.Matricula = "DHR341";
//vc1.DNIConductor = 44937610;
//vehiculosGuardados.Add(factory.AgregarVehiculo(vfw1, vc1));



//VehiculoFW vfw2 = new VehiculoFW();
//VehiculoConcreto vc2 = new VehiculoConcreto();
//vfw2.Marca = "DMC";
//vfw2.Modelo = "Delorean";
//vfw2.Color = "Gris";
//vc2.Matricula = "BTF992";
//vc2.DNIConductor = 44553267;
//vehiculosGuardados.Add(factory.AgregarVehiculo(vfw2, vc2));



//VehiculoFW vfw3 = new VehiculoFW();
//VehiculoConcreto vc3 = new VehiculoConcreto();
//vfw3.Marca = "Honda";
//vfw3.Modelo = "CRV";
//vfw3.Color = "Blanco";
//vc3.Matricula = "KOS189";
//vc3.DNIConductor = 41234567;
//vehiculosGuardados.Add(factory.AgregarVehiculo(vfw3, vc3));