using System;
using PruebasPatrones.P10_Facade.Domain;
using PruebasPatrones.P10_Facade.Services;

namespace PruebasPatrones.P10_Facade.BLL
{
    // Facade: simplifica la interacción con múltiples subsistemas en un único método
    public class P10_Facade_CompraFacade
    {
        private readonly P10_Facade_StockService _stock = new P10_Facade_StockService();
        private readonly P10_Facade_PagoService _pago = new P10_Facade_PagoService();
        private readonly P10_Facade_EnvioService _envio = new P10_Facade_EnvioService();
    
        public string FinalizarCompra(P10_Facade_PedidoCompra pedido)
        {
            if (pedido == null) throw new ArgumentNullException(nameof(pedido));
            if (string.IsNullOrWhiteSpace(pedido.Producto)) throw new ArgumentException("El producto es obligatorio.", nameof(pedido));
            if (pedido.Cantidad <= 0) throw new ArgumentOutOfRangeException(nameof(pedido), "La cantidad debe ser positiva.");
            if (pedido.MontoTotal <= 0) throw new ArgumentOutOfRangeException(nameof(pedido), "El monto debe ser positivo.");
            if (string.IsNullOrWhiteSpace(pedido.DireccionEnvio)) throw new ArgumentException("La dirección de envío es obligatoria.", nameof(pedido));
            if (!_stock.ReservarStock(pedido.Producto, pedido.Cantidad))
            {
                return "[Facade] Sin stock disponible.";
            }
    
            if (!_pago.Cobrar(pedido.MontoTotal))
            {
                _stock.LiberarReserva(pedido.Producto, pedido.Cantidad);
                return "[Facade] Pago rechazado. Se liberó la reserva de stock.";
            }
    
            string tracking = _envio.ProgramarDespacho(pedido.DireccionEnvio);
            return $"[Facade] Compra completada con éxito. Código de seguimiento: {tracking}";
        }
    }
}
