using System;
using PruebasPatrones.P22_TemplateMethod.BLL;
using PruebasPatrones.P22_TemplateMethod.Domain;

namespace PruebasPatrones.P22_TemplateMethod.UI
{
    public static class P22_TemplateMethod_DemoTemplateMethod
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 22. TEMPLATE METHOD (Comportamiento) ===");
    
            Console.WriteLine("-- Casa de Madera (solo 1 piso, sin sótano, con pintura) --");
            P22_TemplateMethod_ConstructorCasa casaMadera = new P22_TemplateMethod_CasaMadera();
            foreach (string paso in casaMadera.Construir(P22_TemplateMethod_OpcionesCasa.Pintura))
                Console.WriteLine(paso);
    
            Console.WriteLine("-- Casa de Ladrillos (Completa) --");
            P22_TemplateMethod_ConstructorCasa casaLadrillos = new P22_TemplateMethod_CasaLadrillos();
            foreach (string paso in casaLadrillos.Construir(P22_TemplateMethod_OpcionesCasa.Completa))
                Console.WriteLine(paso);
        }
    }
}
