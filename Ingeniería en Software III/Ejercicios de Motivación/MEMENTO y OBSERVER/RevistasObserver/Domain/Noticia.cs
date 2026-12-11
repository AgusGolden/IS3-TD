using System;

namespace Domain
{
    public class Noticia
    {
        public Noticia(Categoria categoria, string titulo, DateTime fechaPublicacion)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("El título es obligatorio.", nameof(titulo));

            Categoria = categoria;
            Titulo = titulo;
            FechaPublicacion = fechaPublicacion;
        }

        public Categoria Categoria { get; }
        public string Titulo { get; }
        public DateTime FechaPublicacion { get; }
    }
}
