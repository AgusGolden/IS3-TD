using System;

namespace Services.Cotizacion
{
    /// <summary>Cotización fija, para pruebas. Una real consultaría un servicio externo.</summary>
    public class CotizacionFijaService : ICotizacionService
    {
        private readonly decimal _precio;

        public CotizacionFijaService(decimal precioBtcEnPesos)
        {
            if (precioBtcEnPesos <= 0)
                throw new ArgumentOutOfRangeException(nameof(precioBtcEnPesos), "La cotización debe ser mayor a 0.");
            _precio = precioBtcEnPesos;
        }

        public decimal PrecioBtcEnPesos() => _precio;
    }
}
