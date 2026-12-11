using System;

namespace Domain
{
    public class Cancion
    {
        public Cancion(int id, string titulo, string artista, string genero, int duracionSegundos, bool explicita)
        {
            if (duracionSegundos <= 0) throw new ArgumentException("La duración debe ser positiva.");
            Id = id;
            Titulo = titulo;
            Artista = artista;
            Genero = genero;
            DuracionSegundos = duracionSegundos;
            Explicita = explicita;
        }

        public int Id { get; }
        public string Titulo { get; }
        public string Artista { get; }
        public string Genero { get; }
        public int DuracionSegundos { get; }
        public bool Explicita { get; }

        public string Duracion => $"{DuracionSegundos / 60}:{DuracionSegundos % 60:00}";

        public override string ToString() => $"{Titulo} - {Artista}";
    }
}
