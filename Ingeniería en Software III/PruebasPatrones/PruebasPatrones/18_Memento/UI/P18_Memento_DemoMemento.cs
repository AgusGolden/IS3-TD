using System;
using PruebasPatrones.P18_Memento.BLL;
using PruebasPatrones.P18_Memento.Domain;

namespace PruebasPatrones.P18_Memento.UI
{
    public static class P18_Memento_DemoMemento
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 18. MEMENTO (Comportamiento) ===");
    
            var luchador = new P18_Memento_Personaje("Scorpion", 8);
            var historial = new P18_Memento_HistorialSaludCaretaker();
    
            // Guardamos estado inicial (100)
            historial.GuardarCheckpoint(luchador);
            Console.WriteLine(luchador.RecibirGolpe(P18_Memento_TipoGolpe.Fuerte));     // 80
            Console.WriteLine(luchador.RecibirGolpe(P18_Memento_TipoGolpe.Intermedio)); // 70
    
            // Guardamos segundo checkpoint (70)
            historial.GuardarCheckpoint(luchador);
            Console.WriteLine(luchador.RecibirGolpe(P18_Memento_TipoGolpe.Fuerte));     // 50
            Console.WriteLine(luchador.RecibirGolpe(P18_Memento_TipoGolpe.Debil));      // 45
    
            // Recuperamos múltiples estados hacia atrás
            Console.WriteLine(historial.RecuperarUltimoCheckpoint(luchador)); // Vuelve a 70
            Console.WriteLine(historial.RecuperarUltimoCheckpoint(luchador)); // Vuelve a 100
        }
    }
}
