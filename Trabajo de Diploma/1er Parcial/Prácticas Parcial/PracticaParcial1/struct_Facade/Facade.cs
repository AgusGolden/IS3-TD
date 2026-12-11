using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_Facade
{
    internal class Facade
    {
        GestorDeReproduccion gestor = new GestorDeReproduccion();
        DescargadorDeAudio descargador = new DescargadorDeAudio();
        BuscadorDeMusica buscador = new BuscadorDeMusica();

        public void AlternarReproduccion(string Nombre)
        {
            if(gestor.ReproduciendoCancion() == false)
            {
                if(buscador.EncontrarCancion(gestor.ListaCanciones(), Nombre))
                {
                    gestor.ReproducirCancion(Nombre);
                }
                else
                {
                    gestor.AgregarCancionALista(descargador.DescargarCancion(Nombre, "Excelente"));
                    gestor.ReproducirCancion(Nombre);
                }
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Reproduciendo "+Nombre);
            }
            else
            {
                gestor.PararCancion();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Parando Reproducción");
            }
        }

        public void EliminarCancionDePlaylist(string Nombre)
        {
            gestor.EliminarCancion("Nombre");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Se eliminó la canción deseada");
        }

    }
}
