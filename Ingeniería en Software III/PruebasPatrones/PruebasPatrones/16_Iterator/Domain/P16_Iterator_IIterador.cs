using System.Collections.Generic;

namespace PruebasPatrones.P16_Iterator.Domain
{
    public interface P16_Iterator_IIterador<T>
    {
        bool TieneSiguiente();
        T Siguiente();
        void Reiniciar();
    }
}
