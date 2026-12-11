using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Iterator
{
    internal class Program
    {
        private static Coleccion col = new ColeccionPeliculas();
        private static IteradorPeliculas iterador = (IteradorPeliculas)col.CrearIterador();

        static void Main(string[] args)
        {
            col.Agregar(new Pelicula("Alien", "25/12/79"));
            col.Agregar(new Pelicula("Interstellar", "06/11/14"));
            col.Agregar(new Pelicula("John Wick", "08/01/15"));
            col.Agregar(new Pelicula("Fight Club", "04/11/99"));
            col.Agregar(new Pelicula("Top Gun", "16/04/86"));
            col.Agregar(new Pelicula("Matrix", "10/07/99"));

            bool MostrarPeliculas = true;
            iterador.Primero();
            while (MostrarPeliculas)
            {
                Console.WriteLine(iterador.Actual().Nombre + " " + iterador.Actual().FechaSalida);
                if (iterador.Termino()) { Console.WriteLine("No quedan mas peliculas"); break; }
                iterador.Siguiente();
            }

            Console.ReadKey();

        }
    }
}
