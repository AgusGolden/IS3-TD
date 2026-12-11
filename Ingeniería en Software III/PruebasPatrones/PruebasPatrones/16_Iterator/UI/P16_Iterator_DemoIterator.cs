using System;
using PruebasPatrones.P16_Iterator.Domain;

namespace PruebasPatrones.P16_Iterator.UI
{
    public static class P16_Iterator_DemoIterator
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 16. ITERATOR (Comportamiento) ===");
    
            var catalogo = new P16_Iterator_CatalogoLibros();
            catalogo.Agregar(new P16_Iterator_Libro { Titulo = "Design Patterns (GoF)", Autor = "Gamma et al." });
            catalogo.Agregar(new P16_Iterator_Libro { Titulo = "Clean Code", Autor = "Robert C. Martin" });
            catalogo.Agregar(new P16_Iterator_Libro { Titulo = "Domain-Driven Design", Autor = "Eric Evans" });
    
            P16_Iterator_IIterador<P16_Iterator_Libro> iterador = catalogo.CrearIterador();
            while (iterador.TieneSiguiente())
            {
                P16_Iterator_Libro libro = iterador.Siguiente();
                Console.WriteLine($"- {libro.Titulo} ({libro.Autor})");
            }
        }
    }
}
