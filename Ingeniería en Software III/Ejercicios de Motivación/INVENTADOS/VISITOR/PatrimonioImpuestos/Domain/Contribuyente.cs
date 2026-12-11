using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Bienes;

namespace Domain
{
    /// <summary>OBJECT STRUCTURE: el conjunto de bienes que se recorre con cada visitante.</summary>
    public class Contribuyente
    {
        private readonly List<Bien> _bienes;

        public Contribuyente(string cuit, string nombre, IEnumerable<Bien> bienes)
        {
            Cuit = cuit;
            Nombre = nombre;
            _bienes = bienes.ToList();
        }

        public string Cuit { get; }
        public string Nombre { get; }
        public IReadOnlyList<Bien> Bienes => _bienes;

        public void Aceptar(IVisitanteBien visitante)
        {
            if (visitante == null) throw new ArgumentNullException(nameof(visitante));
            foreach (Bien bien in _bienes)
                bien.Aceptar(visitante);
        }
    }
}
