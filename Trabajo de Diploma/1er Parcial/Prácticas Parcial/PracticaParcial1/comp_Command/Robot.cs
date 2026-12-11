using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Command
{
    public class Robot
    {

        private string mov = "Moviendo Robot hacia ";
        public void IrAdelante()
        {
            Console.WriteLine(mov + "ADELANTE");
        }

        public void IrIzquierda()
        {
            Console.WriteLine(mov + "IZQUIERDA");
        }

        public void IrDerecha()
        {
            Console.WriteLine(mov + "DERECHA");
        }
    }
}
