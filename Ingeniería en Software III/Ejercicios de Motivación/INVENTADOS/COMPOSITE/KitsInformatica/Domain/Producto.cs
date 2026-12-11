using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain
{
    /// <summary>LEAF: un producto físico, con su propio stock.</summary>
    public class Producto : ItemCatalogo
    {
        private readonly decimal _precio;
        private readonly decimal _pesoKg;

        public Producto(string codigo, string nombre, decimal precio, decimal pesoKg, int stock) : base(codigo, nombre)
        {
            if (precio <= 0) throw new ArgumentException("El precio debe ser positivo.");
            if (pesoKg < 0) throw new ArgumentException("El peso no puede ser negativo.");
            if (stock < 0) throw new ArgumentException("El stock no puede ser negativo.");
            _precio = precio;
            _pesoKg = pesoKg;
            Stock = stock;
        }

        public int Stock { get; private set; }

        public override decimal Precio => _precio;
        public override decimal PesoKg => _pesoKg;
        public override int StockDisponible => Stock;
        public override IEnumerable<LineaKit> Hijos => Enumerable.Empty<LineaKit>();

        public override IDictionary<Producto, int> Explotar(int cantidad)
            => new Dictionary<Producto, int> { { this, cantidad } };

        public override bool Contiene(ItemCatalogo otro) => ReferenceEquals(this, otro);

        public void DescontarStock(int cantidad)
        {
            if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser positiva.");
            if (cantidad > Stock)
                throw new InvalidOperationException($"No hay stock de {Nombre}: se piden {cantidad} y hay {Stock}.");
            Stock -= cantidad;
        }
    }
}
