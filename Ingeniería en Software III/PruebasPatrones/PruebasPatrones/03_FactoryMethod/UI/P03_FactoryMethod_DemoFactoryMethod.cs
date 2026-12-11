using System;
using PruebasPatrones.P03_FactoryMethod.BLL;

namespace PruebasPatrones.P03_FactoryMethod.UI
{
    public static class P03_FactoryMethod_DemoFactoryMethod
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 03. FACTORY METHOD (Creacional) ===");
    
            P03_FactoryMethod_CreadorComprobante creador = new P03_FactoryMethod_CreadorFactura();
            Console.WriteLine(creador.ProcesarEmision(15000m));
    
            creador = new P03_FactoryMethod_CreadorRecibo();
            Console.WriteLine(creador.ProcesarEmision(8500m));
        }
    }
}
