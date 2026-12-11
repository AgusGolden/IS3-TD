using Domain.Bienes;

namespace Services
{
    /// <summary>Cotización fija de prueba (ficticia). Una implementación real consultaría la cotización oficial al 31/12.</summary>
    public class CotizacionFijaService : ICotizacionService
    {
        private readonly decimal _dolar;

        public CotizacionFijaService(decimal dolar)
        {
            _dolar = dolar;
        }

        public decimal PesosPor(Moneda moneda) => moneda == Moneda.USD ? _dolar : 1m;
    }
}
