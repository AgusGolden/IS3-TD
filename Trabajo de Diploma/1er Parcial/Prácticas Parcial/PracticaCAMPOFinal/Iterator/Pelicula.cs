using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iterator
{
    public class Pelicula : Elemento
    {
        public override string Nombre { get ; set; }
        public override string FechaSalida { get; set; }

        public Pelicula(string n, string f)
        {
            Nombre = n;
            FechaSalida = f;
        }
    }
}
