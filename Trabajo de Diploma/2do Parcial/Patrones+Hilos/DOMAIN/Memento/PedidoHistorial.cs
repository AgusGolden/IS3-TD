using DOMAIN.Entities;
using DOMAIN.States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.Memento
{
    public class PedidoHistorial
    {
        private readonly Stack<PedidoMemento> _historial = new Stack<PedidoMemento>();

        public void GuardarEstado(Pedido pedido)
        {
            var memento = new PedidoMemento(
                pedido.Id,
                pedido.Cliente,
                pedido.Progreso,
                pedido.Estado.NombreEstado
            );
            _historial.Push(memento);
        }

        public void RestaurarEstado(Pedido pedido)
        {
            if (_historial.Count == 0) return;

            var m = _historial.Pop();
            pedido.Cliente = m.Cliente;
            pedido.Progreso = m.Progreso;

            // Reconstruir el estado
            switch (m.EstadoNombre)
            {
                case "Pendiente":
                    pedido.Estado = new EstadoPendiente(pedido);
                    break;
                case "En Producción":
                    pedido.Estado = new EstadoProduccion(pedido);
                    break;
                case "Terminado":
                    pedido.Estado = new EstadoTerminado(pedido);
                    break;
                case "Cancelado":
                    pedido.Estado = new EstadoCancelado(pedido);
                    break;
            }
        }
    }
}