using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.States
{
    public interface IPedidoState
    {
        void Avanzar();
        void Cancelar();
        string NombreEstado { get; }
    }
}
