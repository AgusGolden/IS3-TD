using System;
using PruebasPatrones.P04_Builder.BLL;
using PruebasPatrones.P04_Builder.Domain;

namespace PruebasPatrones.P04_Builder.UI
{
    public static class P04_Builder_DemoBuilder
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 04. BUILDER (Creacional) ===");
    
            var director = new P04_Builder_DirectorArmado();
    
            P04_Builder_Computadora gamer = director.ConstruirEquipoCompleto(new P04_Builder_PcGamerBuilder());
            P04_Builder_Computadora oficina = director.ConstruirEquipoCompleto(new P04_Builder_PcOficinaBuilder());
    
            Console.WriteLine(gamer);
            Console.WriteLine(oficina);
        }
    }
}
