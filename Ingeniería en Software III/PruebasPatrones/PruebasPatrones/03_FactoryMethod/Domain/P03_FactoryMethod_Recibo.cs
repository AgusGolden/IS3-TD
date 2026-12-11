using System;

namespace PruebasPatrones.P03_FactoryMethod.Domain
{
    public class P03_FactoryMethod_Recibo : P03_FactoryMethod_IComprobante
    {
        public string Emitir(decimal monto)
        {
            return $"[Recibo] Emitido por ${monto:N2} (constancia de pago).";
        }
    }
}
