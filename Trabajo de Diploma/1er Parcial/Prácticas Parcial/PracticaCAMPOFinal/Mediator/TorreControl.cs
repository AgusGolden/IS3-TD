using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator
{
    public class TorreControl
    {
        public List<Hangar> Hangares = new List<Hangar>();
        public List<Avion> Aviones = new List<Avion>();


        public void GuardarAvionEnHangar(Hangar h, Avion a)
        {
            h.AvionGuardado= a;
            a.Estado = "Estacionado";
        }

        public void MostrarEstados()
        {
            foreach (Hangar h in Hangares) Console.WriteLine(h.Codigo+": "+h.Estado);
            Console.WriteLine();
            foreach (Avion a in Aviones) Console.WriteLine(a.Matricula + ": " + a.Estado);
        }
    }
}
