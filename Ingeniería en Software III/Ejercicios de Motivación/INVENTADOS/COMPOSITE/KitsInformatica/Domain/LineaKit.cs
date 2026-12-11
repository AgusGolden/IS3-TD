using System;

namespace Domain
{
    /// <summary>Un hijo dentro de un kit, con la cantidad que lleva (ej.: 2 x cable HDMI).</summary>
    public class LineaKit
    {
        public LineaKit(ItemCatalogo item, int cantidad)
        {
            if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser positiva.");
            Item = item ?? throw new ArgumentNullException(nameof(item));
            Cantidad = cantidad;
        }

        public ItemCatalogo Item { get; }
        public int Cantidad { get; }
    }
}
