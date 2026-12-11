using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BLL;
using Domain;
using Domain.Iteradores;

namespace UI
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            var catalogo = new CatalogoBLL();
            var reproductor = new ReproductorBLL();

            var playlist = new Playlist("Viaje a la costa");
            foreach (int id in new[] { 3, 8, 15, 16, 23, 42, 57, 61, 77, 90 })
                playlist.Agregar(catalogo.Obtener(id));

            Titulo("Mismo cliente (ReproductorBLL), distintos iteradores");
            Mostrar("En orden", reproductor.Reproducir(playlist.CrearIterador(), 10));
            Mostrar("Aleatorio (semilla 7)", reproductor.Reproducir(playlist.CrearIterador(ModoReproduccion.Aleatorio, 7), 10));
            Mostrar("Aleatorio (semilla 7, otra vez)", reproductor.Reproducir(playlist.CrearIterador(ModoReproduccion.Aleatorio, 7), 10));
            Mostrar("Aleatorio (semilla 99)", reproductor.Reproducir(playlist.CrearIterador(ModoReproduccion.Aleatorio, 99), 10));

            Titulo("Iteradores que envuelven a otros: se combinan sin escribir uno por combinación");
            string genero = playlist.GroupBy(c => c.Genero).OrderByDescending(g => g.Count()).First().Key;
            Mostrar($"Aleatorio + solo {genero}",
                reproductor.Reproducir(new IteradorFiltrado<Cancion>(playlist.CrearIterador(ModoReproduccion.Aleatorio, 7), c => c.Genero == genero), 10));
            Mostrar("En orden + sin explícitas",
                reproductor.Reproducir(new IteradorFiltrado<Cancion>(playlist.CrearIterador(), c => !c.Explicita), 10));
            var repetir = new IteradorRepetir<Cancion>(new IteradorFiltrado<Cancion>(playlist.CrearIterador(), c => c.DuracionSegundos < 240), 3);
            Mostrar("Las de menos de 4 min, repetidas 3 vueltas", reproductor.Reproducir(repetir, 50));
            Mostrar("En orden, cortando a los 20 minutos", reproductor.Reproducir(playlist.CrearIterador(), 50, TimeSpan.FromMinutes(20)));

            Titulo("Dos iteradores sobre la misma playlist avanzan por separado");
            IIterador<Cancion> a = playlist.CrearIterador();
            IIterador<Cancion> b = playlist.CrearIterador();
            a.Siguiente(); a.Siguiente(); a.Siguiente();
            Console.WriteLine($"  a va por: {a.Siguiente()}   b va por: {b.Siguiente()}");

            Titulo("El catálogo de 1.000 canciones se recorre por páginas, solo las que hacen falta");
            var jazzLargos = new IteradorFiltrado<Cancion>(catalogo.CrearIterador(tamanioPagina: 50),
                c => c.Genero == "jazz" && c.DuracionSegundos > 360);
            Mostrar("Primeros 5 temas de jazz de más de 6 min", reproductor.Reproducir(jazzLargos, 5));
            Console.WriteLine($"  Páginas leídas de la base: {catalogo.PaginasLeidas} (de {1000 / 50})");

            Titulo("foreach también funciona: Playlist implementa IEnumerable con yield");
            Console.WriteLine("  " + string.Join(", ", playlist.Select(c => c.Id)));

            Titulo("Modificar la playlist mientras se la recorre (fail-fast)");
            try
            {
                IIterador<Cancion> it = playlist.CrearIterador();
                it.Siguiente();
                playlist.Quitar(15);
                it.Siguiente();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  RECHAZADO con el iterador propio: {ex.Message}");
            }
            try
            {
                foreach (Cancion c in playlist)
                    if (c.Id == 23) playlist.Agregar(catalogo.Obtener(100));
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  RECHAZADO con foreach: {ex.Message}");
            }

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Mostrar(string titulo, IReadOnlyList<Cancion> canciones)
        {
            int segundos = canciones.Sum(c => c.DuracionSegundos);
            Console.WriteLine($"  {titulo,-46} [{canciones.Count} temas, {segundos / 60}:{segundos % 60:00}]");
            Console.WriteLine($"      ids: {string.Join(" ", canciones.Select(c => c.Id))}");
        }

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine($"> {texto}");
        }
    }
}
