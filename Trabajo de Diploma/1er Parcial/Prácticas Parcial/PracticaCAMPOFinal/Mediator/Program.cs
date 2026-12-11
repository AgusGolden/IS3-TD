using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool Controlando = true;
            TorreControl torre = new TorreControl();
            Hangar H1 = new Hangar("H1");
            Hangar H2 = new Hangar("H2");
            Hangar H3 = new Hangar("H3");
            Avion A1 = new Avion("A1");
            Avion A2 = new Avion("A2");
            Avion A3 = new Avion("A3");
            torre.Hangares.Add(H1);
            torre.Hangares.Add(H2);
            torre.Hangares.Add(H3);
            torre.Aviones.Add(A1);
            torre.Aviones.Add(A2);
            torre.Aviones.Add(A3);


            while (Controlando)
            {
                Console.Clear();
                torre.MostrarEstados();

                Console.Write("");
                Console.Write("Elija el codigo de avion a aterrizar: ");
                Avion a = null;
                Hangar h = null;
                string eleccionAvion = Console.ReadLine();
                if (eleccionAvion == "A1") a = A1;
                if (eleccionAvion == "A2") a = A2;
                if (eleccionAvion == "A3") a = A3;

                Console.Write("");
                Console.Write("Elija el codigo de hangar a usar: ");
                eleccionAvion = Console.ReadLine();
                if (eleccionAvion == "H1") h = H1;
                if (eleccionAvion == "H2") h = H2;
                if (eleccionAvion == "H3") h = H3;

                torre.GuardarAvionEnHangar(h, a);
            }
        }
    }
}
