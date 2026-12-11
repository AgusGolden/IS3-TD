using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.States
{
    public class EstadoCancelado : IPedidoState
    {
        private readonly Pedido _pedido;

        public EstadoCancelado(Pedido pedido)
        {
            _pedido = pedido;
        }

        public string NombreEstado => "Cancelado";

        public void Avanzar() { /* No se puede avanzar */ }

        public void Cancelar() { /* Ya está cancelado */ }
    }
}
