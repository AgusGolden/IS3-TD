using System;
using PruebasPatrones.P03_FactoryMethod.Domain;

namespace PruebasPatrones.P03_FactoryMethod.BLL
{
    // Creator: contiene la lógica común y delega la instanciación al Factory Method
    public abstract class P03_FactoryMethod_CreadorComprobante
    {
        // Factory Method
        protected abstract P03_FactoryMethod_IComprobante CrearComprobante();
    
        public string ProcesarEmision(decimal monto)
        {
            if (monto <= 0) throw new ArgumentException("El monto debe ser positivo.");
    
            // No sabe qué clase concreta se crea; trabaja contra la interfaz
            P03_FactoryMethod_IComprobante comprobante = CrearComprobante();
            return comprobante.Emitir(monto);
        }
    }
}
