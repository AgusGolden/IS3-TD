namespace Services.Cotizacion
{
    public interface ICotizacionService
    {
        /// <summary>Cuántos pesos vale 1 BTC en este momento.</summary>
        decimal PrecioBtcEnPesos();
    }
}
