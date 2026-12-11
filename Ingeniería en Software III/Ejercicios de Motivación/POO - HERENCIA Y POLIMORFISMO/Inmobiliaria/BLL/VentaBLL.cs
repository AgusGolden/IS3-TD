using System;
using Domain;

namespace BLL
{
    /// <summary>
    /// Caso de uso "vender un inmueble". Valida las reglas del proceso de venta
    /// y crea la venta. No sabe nada de consola ni de cómo se muestra.
    /// </summary>
    public class VentaBLL
    {
        public Venta Vender(Inmueble inmueble, DateTime fecha)
        {
            if (inmueble == null)
                throw new ArgumentNullException(nameof(inmueble));
            if (fecha.Date > DateTime.Today)
                throw new ArgumentException("La fecha de venta no puede ser futura.", nameof(fecha));

            return new Venta(inmueble, fecha);
        }
    }
}
