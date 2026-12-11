using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memento
{
    public class Caretaker
    {
        List<Memento> mementos = new List<Memento>();

        public void GuardarMemento(Memento M)
        {
            mementos.Add(M);
        }

        public Memento RetornarMemento(int indice)
        {
            return mementos[indice];
        }
    }
}
