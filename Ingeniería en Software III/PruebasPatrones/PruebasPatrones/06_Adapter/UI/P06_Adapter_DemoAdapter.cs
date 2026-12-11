using System;
using PruebasPatrones.P06_Adapter.BLL;
using PruebasPatrones.P06_Adapter.Services;

namespace PruebasPatrones.P06_Adapter.UI
{
    public static class P06_Adapter_DemoAdapter
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 06. ADAPTER (Estructural) ===");
    
            var apiExterna = new P06_Adapter_ApiPagoExterno();
            P06_Adapter_IPasarelaPago adaptador = new P06_Adapter_PagoExternoAdapter(apiExterna);
    
            var cobroBll = new P06_Adapter_CobroBLL(adaptador);
            Console.WriteLine(cobroBll.CobrarServicio("María Gómez", 4500.50m));
        }
    }
}
