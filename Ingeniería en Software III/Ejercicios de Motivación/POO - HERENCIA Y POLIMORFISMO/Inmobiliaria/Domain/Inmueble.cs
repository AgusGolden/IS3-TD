using System;

namespace Domain
{
    /// <summary>
    /// Base de toda propiedad en venta. Resuelve lo que es igual para todas
    /// (boleto y fórmula del costo total) y deja a cada subclase lo que cambia:
    /// el porcentaje de impuesto y, si corresponde, el descuento.
    /// </summary>
    public abstract class Inmueble
    {
        private const decimal PorcentajeBoleto = 0.10m;

        protected Inmueble(string ubicacion, string localidad, decimal precio)
        {
            if (string.IsNullOrWhiteSpace(ubicacion))
                throw new ArgumentException("La ubicación es obligatoria.", nameof(ubicacion));
            if (string.IsNullOrWhiteSpace(localidad))
                throw new ArgumentException("La localidad es obligatoria.", nameof(localidad));
            if (precio <= 0)
                throw new ArgumentOutOfRangeException(nameof(precio), "El precio debe ser mayor a 0.");

            Ubicacion = ubicacion;
            Localidad = localidad;
            Precio = precio;
        }

        public string Ubicacion { get; }
        public string Localidad { get; }
        public decimal Precio { get; }

        /// <summary>Nombre legible del tipo de propiedad (Campo, Casa, ...).</summary>
        public abstract string TipoPropiedad { get; }

        /// <summary>Cada tipo de inmueble define su propio impuesto.</summary>
        protected abstract decimal PorcentajeImpuesto { get; }

        /// <summary>Por defecto no hay descuento; lo redefinen los tipos que lo tienen.</summary>
        protected virtual decimal PorcentajeDescuento => 0m;

        public decimal CalcularImpuesto() => Precio * PorcentajeImpuesto;

        public decimal CalcularBoleto() => Precio * PorcentajeBoleto;

        /// <summary>
        /// La fórmula es la misma para todos: (precio + boleto + impuesto) menos el descuento.
        /// No es virtual: lo que varía se resuelve con polimorfismo en las propiedades de arriba.
        /// </summary>
        public decimal CalcularCostoTotal()
        {
            decimal subtotal = Precio + CalcularBoleto() + CalcularImpuesto();
            return subtotal * (1 - PorcentajeDescuento);
        }
    }
}
