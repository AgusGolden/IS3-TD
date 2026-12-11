using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Command
{
    public class IzquierdaCommand : ICommand
    {
        private readonly Robot r;

        public IzquierdaCommand(Robot nRobot)
        {
            r = nRobot;
        }

        public void Execute() => r.IrIzquierda();
    }
}
