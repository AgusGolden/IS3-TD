using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memento
{
    internal class Program
    {
        static Caretaker Caretaker = new Caretaker();
        static void Main(string[] args)
        {
            Persona p = new Persona("P1");
            Caretaker.GuardarMemento(p.SaveToMemento());
            p.Nombre = "P2";
            Caretaker.GuardarMemento(p.SaveToMemento());
            p.RestoreFromMemento(Caretaker.RetornarMemento(0));
            Console.ReadKey();
        }
    }
}
