namespace Domain
{
    /// <summary>Motivos de rechazo propios del negocio: cada adapter traduce los códigos de su proveedor a estos.</summary>
    public enum MotivoRechazo
    {
        Ninguno,
        FondosInsuficientes,
        TarjetaVencida,
        TarjetaInvalida,
        ServicioNoDisponible,
        CuotasNoAdmitidas,
        Otro
    }
}
