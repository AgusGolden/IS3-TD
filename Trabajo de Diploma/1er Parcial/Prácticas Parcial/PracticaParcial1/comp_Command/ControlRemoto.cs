using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_Command
{
    public class ControlRemoto
    {
        private ICommand comando;

        public void SetComando(ICommand c) => comando = c;

        public void Accionar() => comando.Execute();
    }
}
