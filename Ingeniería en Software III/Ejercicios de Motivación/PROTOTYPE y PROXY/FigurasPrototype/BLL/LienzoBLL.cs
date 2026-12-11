using System;
using System.Collections.Generic;
using Domain;

namespace BLL
{
    /// <summary>
    /// Casos de uso del editor: agregar figuras y duplicarlas.
    /// Duplicar trabaja con Figura (la abstracción), nunca con las clases concretas.
    /// </summary>
    public class LienzoBLL
    {
        private const int DesplazamientoCopia = 10;
        private readonly List<Figura> _figuras = new List<Figura>();

        public IReadOnlyList<Figura> Figuras => _figuras;

        public void Agregar(Figura figura)
        {
            if (figura == null)
                throw new ArgumentNullException(nameof(figura));
            _figuras.Add(figura);
        }

        /// <summary>Clona la figura, corre la copia un poco para que no quede encima y la agrega.</summary>
        public Figura Duplicar(Figura original)
        {
            if (original == null)
                throw new ArgumentNullException(nameof(original));
            if (!_figuras.Contains(original))
                throw new InvalidOperationException("La figura no está en el lienzo.");

            Figura copia = original.Clonar();
            copia.Desplazar(DesplazamientoCopia, DesplazamientoCopia);
            _figuras.Add(copia);
            return copia;
        }
    }
}
