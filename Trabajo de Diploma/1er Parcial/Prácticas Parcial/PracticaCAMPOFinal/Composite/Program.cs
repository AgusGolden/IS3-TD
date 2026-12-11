using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Creo la carpeta principal
            Carpeta c1 = new Carpeta("Juegos"); 

            //Añado el ARCHIVO Elden Ring a la CARPETA Juegos
            c1.files.Add(new Archivo("Elden Ring"));

            //Creo la CARPETA MinecraftArchivos
            Carpeta c2 = new Carpeta("MinecraftArchivos");
            //La añado a la CARPETA Juegos
            c1.files.Add(c2);

            //Creo la CARPETA Mods
            Carpeta c3 = new Carpeta("Mods");
            //La añado a la CARPETA MinecraftArchivos
            c2.files.Add(c3);

            //Añado el ARCHIVO Distant Horizons a la CARPETA Mods
            c3.files.Add(new Archivo("Distant Horizons"));
            //Añado el ARCHIVO Create a la CARPETA Mods
            c3.files.Add(new Archivo("Create"));
            //Añado el ARCHIVO Minecraft.exe a la CARPETA MinecraftArchivos
            c2.files.Add(new Archivo("Minecraft.exe"));

            //Creo la CARPETA Skyrim
            Carpeta c4 = new Carpeta("Skyrim");
            //La añado a la CARPETA Juegos
            c1.files.Add(c4);

            //Añado el ARCHIVO Saint Drac a la CARPETA Skyrim
            c4.files.Add(new Archivo("Saint Drac"));
            //Añado el ARCHIVO Immersive Armors a la CARPETA Skyrim
            c4.files.Add(new Archivo("Immersive Armors"));

            //Escribo el nombre del primer archivo
            Console.WriteLine(c1.Nombre);
            //Muestro todos los archivos de la CARPETA Juegos
            c1.LeerArchivos(c1);



            Console.ReadKey();
        }
    }
}
