using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Banda banda = new Banda();

            banda.Suscribir(new Cliente("Naku"));
            banda.Suscribir(new Cliente("Cruz"));
            banda.Suscribir(new Cliente("Maty"));
            banda.Suscribir(new Cliente("Elias"));
            banda.Suscribir(new Cliente("Facu"));

            banda.Notificar();

            Console.ReadKey();
        }
    }
}
