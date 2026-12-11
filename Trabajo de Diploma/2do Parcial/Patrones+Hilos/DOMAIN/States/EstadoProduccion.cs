using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.States
{
    public class EstadoProduccion : IPedidoState
    {
        private readonly Pedido _pedido;

        public EstadoProduccion(Pedido pedido)
        {
            _pedido = pedido;
        }

        public string NombreEstado => "En Producción";

        public void Avanzar()
        {
            _pedido.Estado = new EstadoTerminado(_pedido);
        }

        public void Cancelar()
        {
            _pedido.Estado = new EstadoCancelado(_pedido);
        }
    }
}
