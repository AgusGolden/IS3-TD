using System;
using System.Collections.Generic;

namespace Domain
{
    /// <summary>
    /// COMPONENT del Composite: lo que se puede vender, sea un producto suelto o un kit.
    /// El cliente (BLL, UI) lo trata igual sin preguntar qué es.
    /// </summary>
    public abstract class ItemCatalogo
    {
        protected ItemCatalogo(string codigo, string nombre)
        {
            if (string.IsNullOrWhiteSpace(codigo)) throw new ArgumentException("El código es obligatorio.");
            Codigo = codigo;
            Nombre = nombre;
        }

        public string Codigo { get; }
        public string Nombre { get; }

        public abstract decimal Precio { get; }
        public abstract decimal PesoKg { get; }

        /// <summary>Cuántas unidades de este ítem se pueden vender con el stock actual.</summary>
        public abstract int StockDisponible { get; }

        /// <summary>Hijos directos (vacío para un producto). Sirve para recorrer el árbol.</summary>
        public abstract IEnumerable<LineaKit> Hijos { get; }

        /// <summary>Los productos (hojas) que hacen falta para entregar 'cantidad' unidades, ya sumados.</summary>
        public abstract IDictionary<Producto, int> Explotar(int cantidad);

        /// <summary>¿Este ítem es 'otro' o lo contiene en algún nivel? Evita ciclos al armar kits.</summary>
        public abstract bool Contiene(ItemCatalogo otro);

        public override string ToString() => $"{Codigo} {Nombre}";
    }
}
