using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memento
{
    public class Memento
    {
        private string estado;
        public Memento() { }

        public Memento(string nEstado) { estado = nEstado; }

        public string Estado
        {
            get { return estado; }
        }
    }
}
