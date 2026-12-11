using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_Facade
{
    internal class GestorDeReproduccion
    {
        private List<string> canciones = new List<string>();
        private bool reproduciendo = false;
        public bool ReproducirCancion(string Nombre)
        {
            bool existe = canciones.Contains(Nombre);
            if(existe == false)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("(Segundo Plano) La cancion no esta en la lista, pedido de descarga");
                return false;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("(Segundo Plano) Comenzando a reproducir la canción");
                reproduciendo = true;
                return true;
            }
        }

        public void PararCancion()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("(Segundo Plano) Deteniendo la canción actual");
        }

        public bool ReproduciendoCancion()
        {
            return reproduciendo;
        }

        public List<string> ListaCanciones()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("(Segundo Plano) Obteniendo lista de canciones interna");
            return canciones;
        }

        public void AgregarCancionALista(string cancion)
        {
            int indicePunto = cancion.IndexOf('.');
            if (indicePunto != -1)
            {
                cancion = cancion.Substring(0, indicePunto); // Queda solo lo que está antes del punto
            }
            canciones.Add(cancion);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("(Segundo Plano) Se agrego la canción nueva a la lista");
        }

        public void EliminarCancion(string cancion)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("(Segundo Plano) Eliminando canción de descargas");
            canciones.Remove(cancion);
        }

    }
}
