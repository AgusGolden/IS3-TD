using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memento
{
    public class Persona
    {
        private string nombre; 
        public Persona(string nNombre) 
        {
            Console.WriteLine($"Creada la persona {nNombre}");
            nombre = nNombre; 
        }

        public Memento SaveToMemento()
        {
            Console.WriteLine($"Guardando el memento {nombre}");
            return new Memento(nombre);
        }

        public void RestoreFromMemento(Memento m)
        {
            Console.WriteLine($"Restaurando memento, cambiando {nombre} por {m.Estado}");
            nombre = m.Estado;
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; Console.WriteLine($"Creada la persona {value}"); }
        }
    }
}
