using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator
{
    public class Avion
    {
        public string Matricula { get; set; }
        public string Estado { get; set; }

        public Avion(string nMatricula) 
        {
            Matricula = nMatricula;
            Estado = "En Vuelo";
        }

    }
}
