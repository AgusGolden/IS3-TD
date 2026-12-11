using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICES.Command
{
    public class CommandInvoker
    {
        private readonly Stack<ICommand> _historial = new Stack<ICommand>();

        public void Ejecutar(ICommand cmd)
        {
            cmd.Ejecutar();
            _historial.Push(cmd);
        }

        public void DeshacerUltimo()
        {
            if (_historial.Count == 0) return;

            var cmd = _historial.Pop();
            cmd.Deshacer();
        }
    }
}
