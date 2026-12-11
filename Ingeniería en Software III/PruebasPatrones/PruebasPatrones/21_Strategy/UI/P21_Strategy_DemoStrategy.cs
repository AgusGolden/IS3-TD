using System;
using PruebasPatrones.P21_Strategy.BLL;
using PruebasPatrones.P21_Strategy.Domain;

namespace PruebasPatrones.P21_Strategy.UI
{
    public static class P21_Strategy_DemoStrategy
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 21. STRATEGY (Comportamiento) ===");
    
            var sensor = new P21_Strategy_Sensor();
            var alarma = new P21_Strategy_Alarma(440, 1, new P21_Strategy_DisparoBasico());
    
            Console.WriteLine(sensor.DetectarMovimiento(alarma));
    
            Console.WriteLine("-- Cliente cambia a Abono Plus --");
            alarma.CambiarEstrategia(new P21_Strategy_DisparoPlus());
            Console.WriteLine(sensor.DetectarMovimiento(alarma));
    
            Console.WriteLine("-- Cliente cambia dinámicamente a Abono Lujo --");
            alarma.CambiarEstrategia(new P21_Strategy_DisparoLujo());
            Console.WriteLine(sensor.DetectarMovimiento(alarma));
        }
    }
}
