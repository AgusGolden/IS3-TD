using System;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Domain;
using BLL;

namespace UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Bateria bateria = new Bateria();

                var visual = new SuscriptorVisual();
                var bitacora = new SuscriptorBitacora();

                bateria.AgregarSuscriptor(visual);
                bateria.AgregarSuscriptor(bitacora);

                Console.WriteLine("********** Simulación de Estado de Batería **********\n");

                Console.WriteLine("Conectando batería a la corriente.");
                bateria.CambiarEstadoConexion(true);

                for (int i = 0; i <= 100; i += 20)
                {
                    Console.WriteLine($"\nPresionar una tecla para aumentar carga al {i}%.");
                    Console.ReadKey();
                    bateria.ModificarCarga(i);
                }

                Console.WriteLine("\nPresionar una tecla para simular desconexión.");
                Console.ReadKey();
                bateria.CambiarEstadoConexion(false);

                for (int i = 100; i >= 0; i -= 20)
                {
                    Console.WriteLine($"\nPresionar una tecla para reducir carga al {i}%.");
                    Console.ReadKey();
                    bateria.ModificarCarga(i);
                }

                Console.WriteLine("\n********** Fin de la simulación **********");
                Console.WriteLine("Revisar el archivo de bitácora.");

                Console.WriteLine("\nPresionar una tecla para salir.");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR en ejecución]: {ex.Message}");
            }
        }
    }
}