using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_Facade
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Facade fachada = new Facade();
            string cancion = "";
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Clear();
                Console.WriteLine("Menú de musica");
                Console.WriteLine("1. Elegir canción");
                Console.WriteLine("2. Play/Stop");
                Console.WriteLine("3. Eliminar canción de descargas");
                Console.WriteLine("");
                Console.WriteLine("Canción Actual: "+cancion);

                string opcion = Console.ReadLine();
                switch (opcion)
                {
                    case "1":
                        Console.Write("Escriba el nombre de la canción: ");
                        cancion = Console.ReadLine();
                        break;

                    case "2":
                        fachada.AlternarReproduccion(cancion);
                        Console.ReadKey();
                        break;

                    case "3":
                        fachada.EliminarCancionDePlaylist(cancion);
                        Console.ReadKey();
                        break;
                }

            }
        }
    }
}

