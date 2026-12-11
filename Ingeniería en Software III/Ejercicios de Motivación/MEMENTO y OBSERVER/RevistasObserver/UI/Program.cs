using System;
using System.Text;
using BLL;
using Domain;

namespace UI
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var editorial = new EditorialBLL();
            var ana = new Usuario("Ana");
            var bruno = new Usuario("Bruno");
            var carla = new Usuario("Carla");

            editorial.Suscribir(ana, Categoria.Pesca, Categoria.Humor);
            editorial.Suscribir(bruno, Categoria.Deporte);
            editorial.Suscribir(carla, Categoria.Pesca, Categoria.Deporte, Categoria.Humor);

            Console.WriteLine("> Suscripciones");
            foreach (Revista revista in editorial.Revistas)
                Console.WriteLine($"  {revista.Nombre} ({revista.Categoria}): {revista.CantidadSuscriptores} suscriptor(es)");

            Console.WriteLine();
            Console.WriteLine("> Los editores publican");
            Publicar(editorial, Categoria.Pesca, "Temporada de dorado abierta en el Paraná");
            Publicar(editorial, Categoria.Deporte, "Final del torneo: se define por penales");
            Publicar(editorial, Categoria.Humor, "Las 10 excusas más usadas para no ir al gimnasio");

            Console.WriteLine();
            Console.WriteLine("> Ana se desuscribe de Humor y se publica otra noticia de Humor");
            editorial.Desuscribir(ana, Categoria.Humor);
            Publicar(editorial, Categoria.Humor, "Manual para sobrevivir a un grupo de WhatsApp familiar");

            Console.WriteLine();
            Console.WriteLine("> Notificaciones recibidas en cada celular");
            foreach (Usuario usuario in new[] { ana, bruno, carla })
            {
                Console.WriteLine($"  {usuario.Nombre} ({usuario.Bandeja.Count}):");
                foreach (Noticia noticia in usuario.Bandeja)
                    Console.WriteLine($"    [{noticia.Categoria}] {noticia.Titulo}");
            }

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Publicar(EditorialBLL editorial, Categoria categoria, string titulo)
        {
            int notificados = editorial.Publicar(categoria, titulo);
            Console.WriteLine($"  [{categoria}] \"{titulo}\" -> {notificados} notificado(s)");
        }
    }
}
