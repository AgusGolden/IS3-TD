using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.States
{
    public class EstadoPendiente : IPedidoState
    {
        private readonly Pedido _pedido;

        public EstadoPendiente(Pedido pedido)
        {
            _pedido = pedido;
        }

        public string NombreEstado => "Pendiente";

        public void Avanzar()
        {
            _pedido.Estado = new EstadoProduccion(_pedido);
        }

        public void Cancelar()
        {
            _pedido.Estado = new EstadoCancelado(_pedido);
        }
    }
}
