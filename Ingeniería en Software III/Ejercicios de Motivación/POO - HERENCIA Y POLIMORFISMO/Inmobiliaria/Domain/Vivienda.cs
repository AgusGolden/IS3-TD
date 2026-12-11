using System;

namespace Domain
{
    /// <summary>
    /// Agrupa lo que comparten Casa y Departamento (ambientes y antigüedad)
    /// para no repetir atributos ni validaciones.
    /// </summary>
    public abstract class Vivienda : Inmueble
    {
        protected Vivienda(string ubicacion, string localidad, decimal precio,
                           int cantidadAmbientes, int antiguedad)
            : base(ubicacion, localidad, precio)
        {
            if (cantidadAmbientes <= 0)
                throw new ArgumentOutOfRangeException(nameof(cantidadAmbientes), "Debe tener al menos un ambiente.");
            if (antiguedad < 0)
                throw new ArgumentOutOfRangeException(nameof(antiguedad), "La antigüedad no puede ser negativa.");

            CantidadAmbientes = cantidadAmbientes;
            Antiguedad = antiguedad;
        }

        public int CantidadAmbientes { get; }
        public int Antiguedad { get; }
    }
}
