using System.Collections.Generic;
using System.Linq;

namespace Domain
{
    /// <summary>Otra REPRESENTACIÓN del mismo proceso de armado: no es una PC, es un documento comercial.</summary>
    public class Presupuesto
    {
        public Presupuesto(string titulo, IEnumerable<LineaPresupuesto> lineas, decimal alicuotaIva)
        {
            Titulo = titulo;
            Lineas = lineas.ToList().AsReadOnly();
            AlicuotaIva = alicuotaIva;
        }

        public string Titulo { get; }
        public IReadOnlyList<LineaPresupuesto> Lineas { get; }
        public decimal AlicuotaIva { get; }
        public decimal Subtotal => Lineas.Sum(l => l.Importe);
        public decimal Iva => decimal.Round(Subtotal * AlicuotaIva, 2);
        public decimal Total => Subtotal + Iva;
    }
}
