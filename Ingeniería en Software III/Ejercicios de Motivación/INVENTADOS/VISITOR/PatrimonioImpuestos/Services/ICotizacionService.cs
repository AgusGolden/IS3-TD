using Domain.Bienes;

namespace Services
{
    public interface ICotizacionService
    {
        /// <summary>Pesos por unidad de la moneda, al cierre del período fiscal.</summary>
        decimal PesosPor(Moneda moneda);
    }
}
