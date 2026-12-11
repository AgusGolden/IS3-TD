using System;
using System.Collections.Generic;
using System.Linq;
using Domain;

namespace BLL
{
    /// <summary>
    /// Casos de uso de la empresa de medios: suscribir, desuscribir y publicar.
    /// Administra las tres revistas activas, una por categoría.
    /// </summary>
    public class EditorialBLL
    {
        private readonly Dictionary<Categoria, Revista> _revistas;

        public EditorialBLL()
        {
            _revistas = new[]
            {
                new Revista("Aguas Abiertas", Categoria.Pesca),
                new Revista("Tribuna", Categoria.Deporte),
                new Revista("La Carcajada", Categoria.Humor)
            }.ToDictionary(r => r.Categoria);
        }

        public IEnumerable<Revista> Revistas => _revistas.Values;

        public void Suscribir(Usuario usuario, params Categoria[] categorias)
        {
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario));
            if (categorias == null || categorias.Length == 0)
                throw new ArgumentException("Hay que elegir al menos una categoría.", nameof(categorias));

            foreach (Categoria categoria in categorias.Distinct())
            {
                Revista revista = Obtener(categoria);
                if (!revista.EstaSuscripto(usuario))
                    revista.Suscribir(usuario);
            }
        }

        public void Desuscribir(Usuario usuario, Categoria categoria) => Obtener(categoria).Desuscribir(usuario);

        /// <summary>Publica una noticia nueva y devuelve a cuántos suscriptores les llegó.</summary>
        public int Publicar(Categoria categoria, string titulo)
        {
            var noticia = new Noticia(categoria, titulo, DateTime.Now);
            return Obtener(categoria).Publicar(noticia);
        }

        private Revista Obtener(Categoria categoria)
        {
            if (!_revistas.TryGetValue(categoria, out Revista revista))
                throw new ArgumentOutOfRangeException(nameof(categoria), categoria, "No hay una revista activa para esa categoría.");
            return revista;
        }
    }
}
