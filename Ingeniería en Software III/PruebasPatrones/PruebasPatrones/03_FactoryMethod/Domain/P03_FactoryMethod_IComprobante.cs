using System;

namespace PruebasPatrones.P03_FactoryMethod.Domain
{
    public interface P03_FactoryMethod_IComprobante
    {
        string Emitir(decimal monto);
    }
}
