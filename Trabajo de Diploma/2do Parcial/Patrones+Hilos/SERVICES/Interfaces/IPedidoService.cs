using SERVICES.Adapter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOMAIN.Entities;
using DOMAIN.Strategy;

namespace SERVICES.Interfaces
{
    public interface IPedidoService
    {
        Pedido CrearPedido(string cliente);
        IEnumerable<Pedido> ListarPedidos();
        void EliminarPedido(Guid id);
        void IniciarProduccion(Guid pedidoId);
        void CancelarProduccion(Guid pedidoId); // detiene hilo y restaura estado
        double CalcularCosto(Guid pedidoId, ICostoStrategy strategy);
        void ExportarPedidos(IExportador exportador, string rutaArchivo);
        void EjecutarProcesoTemplate(Guid pedidoId);
    }
}
