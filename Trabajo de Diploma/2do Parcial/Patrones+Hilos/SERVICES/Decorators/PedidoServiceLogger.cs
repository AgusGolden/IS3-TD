using SERVICES.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOMAIN.Strategy;
using SERVICES.Adapter;
using DOMAIN.Entities;

namespace SERVICES.Decorators
{
    public class PedidoServiceLogger : PedidoServiceDecorator
    {
        public PedidoServiceLogger(IPedidoService wrapped) : base(wrapped) { }

        public override Pedido CrearPedido(string cliente)
        {
            Console.WriteLine($"[LOG] Pedido creado por {cliente} en {DateTime.Now}");
            return base.CrearPedido(cliente);
        }

        public override void EliminarPedido(Guid id)
        {
            Console.WriteLine($"[LOG] Pedido {id} eliminado.");
            base.EliminarPedido(id);
        }

        public override void IniciarProduccion(Guid pedidoId)
        {
            Console.WriteLine($"[LOG] Producción iniciada para Pedido {pedidoId}");
            base.IniciarProduccion(pedidoId);
        }

        public override void EjecutarProcesoTemplate(Guid pedidoId)
        {
            Console.WriteLine($"[LOGGER] Ejecutando Template Method para pedido {pedidoId}");
            base.EjecutarProcesoTemplate(pedidoId);
        }

        public override void CancelarProduccion(Guid pedidoId)
        {
            Console.WriteLine($"[LOG] Producción cancelada para Pedido {pedidoId}");
            base.CancelarProduccion(pedidoId);
        }

        public override double CalcularCosto(Guid pedidoId, ICostoStrategy strategy)
        {
            var costo = base.CalcularCosto(pedidoId, strategy);
            Console.WriteLine($"[LOG] Costo calculado para Pedido {pedidoId}: {costo}");
            return costo;
        }
    }
}