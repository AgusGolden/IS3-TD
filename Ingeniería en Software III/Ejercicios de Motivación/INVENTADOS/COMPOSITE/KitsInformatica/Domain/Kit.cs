using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain
{
    /// <summary>
    /// COMPOSITE: un kit contiene productos y/o otros kits. Cada operación se resuelve
    /// delegando en los hijos y combinando sus resultados (recursión).
    /// </summary>
    public class Kit : ItemCatalogo
    {
        private readonly List<LineaKit> _lineas = new List<LineaKit>();

        public Kit(string codigo, string nombre, decimal descuento) : base(codigo, nombre)
        {
            if (descuento < 0 || descuento >= 0.5m)
                throw new ArgumentException("El descuento de un kit va de 0 % a menos de 50 %.");
            Descuento = descuento;
        }

        public decimal Descuento { get; }

        public override IEnumerable<LineaKit> Hijos => _lineas;

        public Kit Agregar(ItemCatalogo item, int cantidad = 1)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (item.Contiene(this))
                throw new InvalidOperationException(
                    ReferenceEquals(item, this)
                        ? $"Un kit no puede contenerse a sí mismo ({Codigo})."
                        : $"Agregar {item.Codigo} a {Codigo} formaría un ciclo: {item.Codigo} ya contiene a {Codigo}.");
            if (_lineas.Any(l => ReferenceEquals(l.Item, item)))
                throw new InvalidOperationException($"{item.Codigo} ya está en {Codigo}: modificar la cantidad en vez de repetirlo.");

            _lineas.Add(new LineaKit(item, cantidad));
            return this;
        }

        public void Quitar(ItemCatalogo item)
        {
            if (_lineas.RemoveAll(l => ReferenceEquals(l.Item, item)) == 0)
                throw new InvalidOperationException($"{item?.Codigo} no forma parte de {Codigo}.");
        }

        public override decimal Precio
            => decimal.Round(_lineas.Sum(l => l.Item.Precio * l.Cantidad) * (1 - Descuento), 2);

        public decimal PrecioSinDescuento => _lineas.Sum(l => l.Item.Precio * l.Cantidad);

        public override decimal PesoKg => _lineas.Sum(l => l.Item.PesoKg * l.Cantidad);

        /// <summary>
        /// Se calcula sobre las hojas ya sumadas: si el mismo producto aparece en dos ramas,
        /// el stock se cuenta una sola vez.
        /// </summary>
        public override int StockDisponible
        {
            get
            {
                IDictionary<Producto, int> porUnidad = Explotar(1);
                return porUnidad.Count == 0 ? 0 : porUnidad.Min(p => p.Key.Stock / p.Value);
            }
        }

        public override IDictionary<Producto, int> Explotar(int cantidad)
        {
            var total = new Dictionary<Producto, int>();
            foreach (LineaKit linea in _lineas)
                foreach (KeyValuePair<Producto, int> hoja in linea.Item.Explotar(linea.Cantidad * cantidad))
                    total[hoja.Key] = (total.TryGetValue(hoja.Key, out int previo) ? previo : 0) + hoja.Value;
            return total;
        }

        public override bool Contiene(ItemCatalogo otro)
            => ReferenceEquals(this, otro) || _lineas.Any(l => l.Item.Contiene(otro));
    }
}
