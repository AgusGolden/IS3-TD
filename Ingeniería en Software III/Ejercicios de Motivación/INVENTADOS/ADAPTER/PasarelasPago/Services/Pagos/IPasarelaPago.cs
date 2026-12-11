using Domain;

namespace Services.Pagos
{
    /// <summary>TARGET: la única interfaz de cobro que conoce la BLL.</summary>
    public interface IPasarelaPago
    {
        string Nombre { get; }
        int MaximoCuotas { get; }
        ResultadoCobro Cobrar(SolicitudCobro solicitud);
    }
}
