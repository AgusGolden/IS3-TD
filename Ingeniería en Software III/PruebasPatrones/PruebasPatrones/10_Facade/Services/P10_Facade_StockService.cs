using System;
using System.Collections.Generic;

namespace PruebasPatrones.P10_Facade.Services
{
    // Subsistema 1: inventario (simulado en memoria)
    public class P10_Facade_StockService
    {
        private readonly Dictionary<string, int> _stock = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            { "Teclado Mecánico", 5 },
            { "Monitor 27\"", 2 }
        };

        public bool ReservarStock(string producto, int cantidad)
        {
            int disponible;
            _stock.TryGetValue(producto, out disponible);
            if (disponible < cantidad)
            {
                Console.WriteLine($"[Subsistema Stock] Solo hay {disponible} u. de '{producto}' (se pidieron {cantidad}).");
                return false;
            }
            _stock[producto] = disponible - cantidad;
            Console.WriteLine($"[Subsistema Stock] Reservadas {cantidad} u. de '{producto}'. Quedan {_stock[producto]}.");
            return true;
        }

        public void LiberarReserva(string producto, int cantidad)
        {
            int disponible;
            _stock.TryGetValue(producto, out disponible);
            _stock[producto] = disponible + cantidad;
            Console.WriteLine($"[Subsistema Stock] Liberada la reserva de {cantidad} u. de '{producto}'. Quedan {_stock[producto]}.");
        }
    }
}
