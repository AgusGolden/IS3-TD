using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Command
{
    public class AdelanteCommand :  ICommand
    {
        private readonly Robot r;

        public AdelanteCommand(Robot nRobot)
        {
            r = nRobot;
        }

        public void Execute() => r.IrAdelante();
    }
}
