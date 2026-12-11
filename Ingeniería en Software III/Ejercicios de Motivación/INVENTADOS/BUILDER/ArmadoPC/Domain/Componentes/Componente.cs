using System;

namespace Domain.Componentes
{
    public abstract class Componente
    {
        protected Componente(string codigo, string descripcion, decimal precio, int consumoWatts)
        {
            if (string.IsNullOrWhiteSpace(codigo)) throw new ArgumentException("El código es obligatorio.", nameof(codigo));
            if (precio <= 0) throw new ArgumentException("El precio debe ser positivo.", nameof(precio));
            if (consumoWatts < 0) throw new ArgumentException("El consumo no puede ser negativo.", nameof(consumoWatts));

            Codigo = codigo;
            Descripcion = descripcion;
            Precio = precio;
            ConsumoWatts = consumoWatts;
        }

        public string Codigo { get; }
        public string Descripcion { get; }
        public decimal Precio { get; }
        public int ConsumoWatts { get; }
        public abstract string Categoria { get; }

        public override string ToString() => $"{Categoria}: {Descripcion}";
    }
}
