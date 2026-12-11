using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SERVICES.Command
{
    public interface ICommand
    {
        void Ejecutar();
        void Deshacer();
    }
}
