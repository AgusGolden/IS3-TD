using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_Facade
{
    internal class DescargadorDeAudio
    {
        public string DescargarCancion(string cancionADescargar, string calidad)
        {
            //Imaginemos que aca se busca una canción en un servidor
            if (calidad == "Normal")
            {
                cancionADescargar = cancionADescargar + ".mp3";
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("(Segundo Plano) Descargando canción en .mp3");
            }
            if (calidad == "Excelente") { cancionADescargar = cancionADescargar + ".flac"; Console.WriteLine("(Segundo Plano) Descargando canción en .flac"); }

            return cancionADescargar;
        }
    }
}
