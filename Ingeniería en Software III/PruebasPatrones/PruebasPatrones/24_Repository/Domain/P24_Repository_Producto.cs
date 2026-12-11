using System;

namespace PruebasPatrones.P24_Repository.Domain
{
    // Entidad de negocio: no sabe nada de dónde ni cómo se guarda
    public class P24_Repository_Producto
    {
        private string _nombre;
        private decimal _precio;

        public P24_Repository_Producto(int id, string nombre, decimal precio)
        {
            if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id), "El id debe ser positivo.");
            Id = id;
            Nombre = nombre;
            Precio = precio;
        }

        public int Id { get; private set; }

        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("El nombre es obligatorio.");
                _nombre = value.Trim();
            }
        }

        public decimal Precio
        {
            get { return _precio; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "El precio no puede ser negativo.");
                _precio = value;
            }
        }

        public override string ToString()
        {
            return $"#{Id} {Nombre} (${Precio:N2})";
        }
    }
}
