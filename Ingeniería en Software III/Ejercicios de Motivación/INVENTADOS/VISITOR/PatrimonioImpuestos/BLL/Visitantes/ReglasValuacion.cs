using System;
using Domain.Bienes;
using Services;

namespace BLL.Visitantes
{
    /// <summary>Cómo se valúa cada bien al cierre del período. La comparten varios visitantes.</summary>
    public class ReglasValuacion
    {
        private readonly ICotizacionService _cotizacion;

        public ReglasValuacion(ICotizacionService cotizacion, DateTime fechaCierre)
        {
            _cotizacion = cotizacion ?? throw new ArgumentNullException(nameof(cotizacion));
            FechaCierre = fechaCierre;
        }

        public DateTime FechaCierre { get; }

        public decimal Valor(Inmueble i) => i.ValuacionFiscal;
        public decimal Valor(Automotor a) => a.ValuacionFiscal;
        public decimal Valor(CuentaBancaria c) => decimal.Round(c.Saldo * _cotizacion.PesosPor(c.Moneda), 2);
        public decimal Valor(PlazoFijo p) => p.Constitucion > FechaCierre ? 0m : p.Capital + p.InteresDevengadoAl(FechaCierre);
        public decimal Valor(TenenciaAcciones t) => decimal.Round(t.Cantidad * t.Cotizacion * _cotizacion.PesosPor(t.Moneda), 2);
    }
}
