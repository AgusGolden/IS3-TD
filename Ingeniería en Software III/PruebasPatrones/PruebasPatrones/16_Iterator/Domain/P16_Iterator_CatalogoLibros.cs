using System.Collections.Generic;

namespace PruebasPatrones.P16_Iterator.Domain
{
    // ConcreteAggregate: oculta cómo guarda los libros internamente
    public class P16_Iterator_CatalogoLibros : P16_Iterator_IColeccionIterable<P16_Iterator_Libro>
    {
        private readonly List<P16_Iterator_Libro> _libros = new List<P16_Iterator_Libro>();
    
        public void Agregar(P16_Iterator_Libro libro)
        {
            if (libro == null) throw new System.ArgumentNullException(nameof(libro));
            _libros.Add(libro);
        }
    
        public int Cantidad
        {
            get { return _libros.Count; }
        }
    
        internal P16_Iterator_Libro ObtenerEn(int indice)
        {
            return _libros[indice];
        }
    
        public P16_Iterator_IIterador<P16_Iterator_Libro> CrearIterador()
        {
            return new P16_Iterator_IteradorCatalogo(this);
        }
    }
}
