using DOMAIN.Entities;
using DOMAIN.Strategy;
using SERVICES.Adapter;
using SERVICES.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SERVICES.Decorators
{
    public abstract class PedidoServiceDecorator : IPedidoService
    {
        protected readonly IPedidoService _service;

        public PedidoServiceDecorator(IPedidoService service)
        {
            _service = service;
        }

        public virtual Pedido CrearPedido(string cliente) => _service.CrearPedido(cliente);

        public virtual IEnumerable<Pedido> ListarPedidos() => _service.ListarPedidos();

        public virtual void EliminarPedido(Guid id) => _service.EliminarPedido(id);

        public virtual void IniciarProduccion(Guid pedidoId) => _service.IniciarProduccion(pedidoId);

        public virtual void CancelarProduccion(Guid pedidoId) => _service.CancelarProduccion(pedidoId);

        public virtual double CalcularCosto(Guid pedidoId, ICostoStrategy strategy) => _service.CalcularCosto(pedidoId, strategy);

        public virtual void ExportarPedidos(IExportador exportador, string rutaArchivo) => _service.ExportarPedidos(exportador, rutaArchivo);

        public virtual void EjecutarProcesoTemplate(Guid pedidoId) => _service.EjecutarProcesoTemplate(pedidoId);
    }
}
