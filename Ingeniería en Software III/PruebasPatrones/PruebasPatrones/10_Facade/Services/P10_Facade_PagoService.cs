using System;

namespace PruebasPatrones.P10_Facade.Services
{
    // Subsistema 2: cobros (simulado: rechaza montos mayores al límite de la tarjeta)
    public class P10_Facade_PagoService
    {
        private const decimal LimiteTarjeta = 200000m;

        public bool Cobrar(decimal monto)
        {
            if (monto > LimiteTarjeta)
            {
                Console.WriteLine($"[Subsistema Pago] Cobro de ${monto:N2} RECHAZADO (supera el límite de ${LimiteTarjeta:N2}).");
                return false;
            }
            Console.WriteLine($"[Subsistema Pago] Cobro de ${monto:N2} aprobado.");
            return true;
        }
    }
}
