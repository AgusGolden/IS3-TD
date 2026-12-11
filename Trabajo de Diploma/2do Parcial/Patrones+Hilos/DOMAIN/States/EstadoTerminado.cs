using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.States
{
    public class EstadoTerminado : IPedidoState
    {
        private readonly Pedido _pedido;

        public EstadoTerminado(Pedido pedido)
        {
            _pedido = pedido;
        }

        public string NombreEstado => "Terminado";

        public void Avanzar() { /* No avanza más */ }

        public void Cancelar() { /* No se puede cancelar */ }
    }
}
