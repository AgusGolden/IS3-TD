using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL;

namespace UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var ataqueService = new AtaqueService();
            var radar = new RadarService();

            var objetivos = radar.Escanear();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. LISTAR OBJETIVOS");
                Console.WriteLine("2. DISPARAR OBJETIVO");
                Console.WriteLine("3. HISTORIAL DISPAROS");
                Console.WriteLine("4. SALIR");

                var opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        foreach (var o in objetivos)
                            Console.WriteLine($"[{o.Id}] {o.Name} - {o.DistanceKm} km");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Write("Ingrese ID de objetivo: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            var target = objetivos.FirstOrDefault(x => x.Id == id);
                            if (target != null)
                            {
                                var shot = ataqueService.DisparoDesde(target);
                                Console.WriteLine($"Disparo con {disparo.Arma} - Acierto: {disparo.Golpe}");
                            }
                            else
                                Console.WriteLine("Objetivo no encontrado.");
                        }
                        Console.ReadKey();
                        break;

                    case "3":
                        var disparos = ataqueService.GuararDisparo();
                        foreach (var t in disparos)
                        {
                            Console.WriteLine($"Id:{t.Id} -> Objetivo:{t.IdObjetivo} {t.Arma} Golpe:{t.Golpe} ({t.Distancia} km)");
                        }
                        Console.ReadKey();
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Opción inválida.");
                        Console.ReadKey();
                        break;
                }
            }

        }
    }
}