using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer
{
    public class Cliente : IObserver
    {
        public string Nombre { get; set; }  
        public Cliente(string n) { Nombre = n; }
        
        public void Actualizar()
        {
            Console.WriteLine($"{Nombre}: Me llegó la notificación");
        }
    }
}
