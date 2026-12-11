using System;

namespace PruebasPatrones.P03_FactoryMethod.Domain
{
    public class P03_FactoryMethod_Factura : P03_FactoryMethod_IComprobante
    {
        public string Emitir(decimal monto)
        {
            return $"[Factura] Emitida por ${monto:N2} (incluye discriminación de IVA).";
        }
    }
}
