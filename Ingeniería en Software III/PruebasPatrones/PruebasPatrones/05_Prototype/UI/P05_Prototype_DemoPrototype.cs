using System;
using PruebasPatrones.P05_Prototype.BLL;
using PruebasPatrones.P05_Prototype.Domain;

namespace PruebasPatrones.P05_Prototype.UI
{
    public static class P05_Prototype_DemoPrototype
    {
        public static void Ejecutar()
        {
            Console.WriteLine("=== 05. PROTOTYPE (Creacional) ===");

            // 1. Se registran figuras "modelo" ya configuradas
            var catalogo = new P05_Prototype_CatalogoFiguras();
            var circuloOriginal = new P05_Prototype_Circulo
            {
                Color = "Rojo", PosX = 0, PosY = 0, Radio = 10,
                Estilo = new P05_Prototype_Estilo { GrosorBorde = 1, TipoLinea = "continua" }
            };
            catalogo.Registrar("circulo-base", circuloOriginal);
            catalogo.Registrar("rect-base", new P05_Prototype_Rectangulo { Color = "Azul", PosX = 5, PosY = 5, Ancho = 20, Alto = 10, Estilo = new P05_Prototype_Estilo { GrosorBorde = 2, TipoLinea = "punteada" } });
            catalogo.Registrar("triangulo-base", new P05_Prototype_Triangulo { Color = "Amarillo", PosX = 1, PosY = 1, Base = 6, Altura = 4, Estilo = new P05_Prototype_Estilo { GrosorBorde = 1, TipoLinea = "continua" } });

            // 2. El cliente pide copias por clave, sin saber qué clase concreta recibe
            Console.WriteLine("-- Clones obtenidos del catálogo --");
            foreach (string clave in new[] { "circulo-base", "rect-base", "triangulo-base" })
                Console.WriteLine("Clon de " + clave + ": " + catalogo.Duplicar(clave));

            // 3. Copia profunda (Clonar): modificar el clon NO afecta al original
            Console.WriteLine("-- Copia profunda --");
            P05_Prototype_Figura copia = catalogo.Duplicar("circulo-base");
            copia.PosX = 50;
            copia.Color = "Verde";
            copia.Estilo.GrosorBorde = 5;
            Console.WriteLine("Original: " + circuloOriginal);
            Console.WriteLine("Copia:    " + copia);
            Console.WriteLine("¿Mismo objeto?: " + ReferenceEquals(circuloOriginal, copia) +
                              " | ¿Comparten Estilo?: " + ReferenceEquals(circuloOriginal.Estilo, copia.Estilo));

            // 4. Copia superficial: el Estilo queda compartido, así que cambiar el clon cambia el original
            Console.WriteLine("-- Copia superficial (lo que hay que evitar si hay referencias) --");
            P05_Prototype_Figura superficial = circuloOriginal.ClonarSuperficial();
            superficial.Estilo.GrosorBorde = 9;
            Console.WriteLine("Original: " + circuloOriginal + "   <- ¡cambió sin tocarlo!");
            Console.WriteLine("¿Comparten Estilo?: " + ReferenceEquals(circuloOriginal.Estilo, superficial.Estilo));
        }
    }
}
