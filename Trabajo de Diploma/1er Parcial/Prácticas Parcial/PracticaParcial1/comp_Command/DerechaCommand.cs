using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Command
{
    public class DerechaCommand : ICommand
    {
        private readonly Robot r;

        public DerechaCommand(Robot nRobot)
        {
            r = nRobot;
        }

        public void Execute() => r.IrDerecha();
    }
}
