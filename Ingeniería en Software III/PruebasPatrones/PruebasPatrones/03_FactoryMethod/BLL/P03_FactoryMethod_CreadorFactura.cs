using System;
using PruebasPatrones.P03_FactoryMethod.Domain;

namespace PruebasPatrones.P03_FactoryMethod.BLL
{
    public class P03_FactoryMethod_CreadorFactura : P03_FactoryMethod_CreadorComprobante
    {
        protected override P03_FactoryMethod_IComprobante CrearComprobante()
        {
            return new P03_FactoryMethod_Factura();
        }
    }
}
