using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod
{
    public abstract class Componente
    {
        public string Name { get; set; }
        
        public string Marca { get; set; }

        public void Mostrar()
        {
            Console.WriteLine($"{Name} {Marca}");
        }
    }
}
