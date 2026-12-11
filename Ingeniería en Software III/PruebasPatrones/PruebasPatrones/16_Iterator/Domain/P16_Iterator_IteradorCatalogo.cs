using System.Collections.Generic;

namespace PruebasPatrones.P16_Iterator.Domain
{
    // ConcreteIterator
    public class P16_Iterator_IteradorCatalogo : P16_Iterator_IIterador<P16_Iterator_Libro>
    {
        private readonly P16_Iterator_CatalogoLibros _catalogo;
        private int _posicion;
    
        public P16_Iterator_IteradorCatalogo(P16_Iterator_CatalogoLibros catalogo)
        {
            _catalogo = catalogo;
            _posicion = 0;
        }
    
        public bool TieneSiguiente()
        {
            return _posicion < _catalogo.Cantidad;
        }
    
        public P16_Iterator_Libro Siguiente()
        {
            if (!TieneSiguiente())
                throw new System.InvalidOperationException("No hay más libros en el catálogo.");
            P16_Iterator_Libro actual = _catalogo.ObtenerEn(_posicion);
            _posicion++;
            return actual;
        }
    
        public void Reiniciar()
        {
            _posicion = 0;
        }
    }
}
