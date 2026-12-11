using System;
using PruebasPatrones.P19_Observer.BLL;
using PruebasPatrones.P19_Observer.Domain;

namespace PruebasPatrones.P19_Observer.UI
{
    public static class P19_Observer_DemoObserver
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 19. OBSERVER (Comportamiento) ===");
    
            var revistaPesca = new P19_Observer_RevistaElectronica("Pesca");
            var revistaDeporte = new P19_Observer_RevistaElectronica("Deporte");
            var revistaHumor = new P19_Observer_RevistaElectronica("Humor");
    
            var juan = new P19_Observer_SuscriptorMovil("Juan");
            var laura = new P19_Observer_SuscriptorMovil("Laura");
    
            revistaPesca.Suscribir(juan);
            revistaDeporte.Suscribir(juan);
            revistaDeporte.Suscribir(laura);
            revistaHumor.Suscribir(laura);
    
            MostrarAvisos(revistaDeporte.PublicarNoticia("Final del torneo nacional este domingo"));
            MostrarAvisos(revistaPesca.PublicarNoticia("Temporada de pejerrey en la laguna"));
    
            Console.WriteLine("-- Juan se desuscribe de Deporte --");
            revistaDeporte.Desuscribir(juan);
            MostrarAvisos(revistaDeporte.PublicarNoticia("Resultados de la fecha"));
        }
    
        private static void MostrarAvisos(System.Collections.Generic.IList<string> avisos)
        {
            foreach (string aviso in avisos)
                Console.WriteLine(aviso);
        }
    }
}
