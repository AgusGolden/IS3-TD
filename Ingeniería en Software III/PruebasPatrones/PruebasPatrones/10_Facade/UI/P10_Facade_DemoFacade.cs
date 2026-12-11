using System;
using PruebasPatrones.P10_Facade.BLL;
using PruebasPatrones.P10_Facade.Domain;

namespace PruebasPatrones.P10_Facade.UI
{
    public static class P10_Facade_DemoFacade
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 10. FACADE (Estructural) ===");

            // La UI solo conoce la fachada: no sabe que existen Stock, Pago y Envío
            var facade = new P10_Facade_CompraFacade();

            Console.WriteLine("-- Compra 1: todo sale bien --");
            Console.WriteLine(facade.FinalizarCompra(Pedido("Teclado Mecánico", 1, 85000m)));

            Console.WriteLine("-- Compra 2: el pago se rechaza y la fachada deshace la reserva --");
            Console.WriteLine(facade.FinalizarCompra(Pedido("Monitor 27\"", 2, 640000m)));

            Console.WriteLine("-- Compra 3: no hay stock suficiente, ni siquiera se intenta cobrar --");
            Console.WriteLine(facade.FinalizarCompra(Pedido("Monitor 27\"", 3, 150000m)));
        }

        private static P10_Facade_PedidoCompra Pedido(string producto, int cantidad, decimal monto)
        {
            return new P10_Facade_PedidoCompra
            {
                Producto = producto,
                Cantidad = cantidad,
                MontoTotal = monto,
                DireccionEnvio = "Av. Corrientes 1234, CABA"
            };
        }
    }
}
