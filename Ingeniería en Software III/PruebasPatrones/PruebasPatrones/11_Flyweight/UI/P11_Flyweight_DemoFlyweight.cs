using System;
using System.Collections.Generic;
using PruebasPatrones.P11_Flyweight.BLL;
using PruebasPatrones.P11_Flyweight.Domain;

namespace PruebasPatrones.P11_Flyweight.UI
{
    public static class P11_Flyweight_DemoFlyweight
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 11. FLYWEIGHT (Estructural) ===");
    
            var factory = new P11_Flyweight_ArbolFactory();
            var bosque = new List<P11_Flyweight_Arbol>();
    
            // Simulamos plantar 1000 árboles usando solo 2 tipos compartidos
            for (int i = 0; i < 500; i++)
            {
                bosque.Add(new P11_Flyweight_Arbol(i, i * 2, factory.ObtenerTipoArbol("Pino", "Verde Oscuro", "TexturaPino.png")));
                bosque.Add(new P11_Flyweight_Arbol(i + 10, i * 3, factory.ObtenerTipoArbol("Roble", "Verde Claro", "TexturaRoble.png")));
            }
    
            Console.WriteLine($"Total de árboles plantados en el mapa: {bosque.Count}");
            Console.WriteLine($"Total de objetos TipoArbol creados en RAM: {factory.CantidadTiposEnMemoria}");
            Console.WriteLine(bosque[0].Dibujar());
            Console.WriteLine(bosque[1].Dibujar());
        }
    }
}
