using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_Facade
{
    internal class BuscadorDeMusica
    {
        public bool EncontrarCancion(List<string> listaCanciones, string cancionABuscar)
        {
            foreach(string c in listaCanciones)
            {
                if (c == cancionABuscar)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("(Segundo Plano) Se encontro la canción buscada");
                    return true; 
                }
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("(Segundo Plano) No se encontro la canción buscada. Procediendo a descarga");
            return false;
        }
    }
}
