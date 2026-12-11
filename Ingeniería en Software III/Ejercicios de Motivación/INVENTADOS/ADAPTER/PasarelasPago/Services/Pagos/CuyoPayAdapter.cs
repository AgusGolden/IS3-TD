using System;
using Domain;
using Services.Externos;

namespace Services.Pagos
{
    /// <summary>
    /// ADAPTER DE OBJETO para la librería legacy: convierte decimal -> double, el parámetro out
    /// en ResultadoCobro y los códigos numéricos en MotivoRechazo. El número de comercio
    /// (un detalle del proveedor) queda encapsulado acá: la BLL no lo conoce.
    /// </summary>
    public class CuyoPayAdapter : IPasarelaPago
    {
        private readonly CuyoPayLegacy _legacy;
        private readonly string _nroComercio;

        public CuyoPayAdapter(CuyoPayLegacy legacy, string nroComercio)
        {
            _legacy = legacy ?? throw new ArgumentNullException(nameof(legacy));
            _nroComercio = nroComercio;
        }

        public string Nombre => "CuyoPay";
        public int MaximoCuotas => 6;

        public ResultadoCobro Cobrar(SolicitudCobro solicitud)
        {
            int codigo = _legacy.Autorizar(_nroComercio, (double)solicitud.Importe, solicitud.Cuotas,
                                           solicitud.TokenTarjeta, out string autorizacion);
            switch (codigo)
            {
                case CuyoPayLegacy.OK:
                    return ResultadoCobro.Aprobar(Nombre, "CP-" + autorizacion);
                case CuyoPayLegacy.SIN_FONDOS:
                    return ResultadoCobro.Rechazar(Nombre, MotivoRechazo.FondosInsuficientes, "código 51");
                case CuyoPayLegacy.VENCIDA:
                    return ResultadoCobro.Rechazar(Nombre, MotivoRechazo.TarjetaVencida, "código 54");
                case CuyoPayLegacy.TARJETA_INVALIDA:
                    return ResultadoCobro.Rechazar(Nombre, MotivoRechazo.TarjetaInvalida, "código 14");
                case CuyoPayLegacy.CUOTAS_INVALIDAS:
                    return ResultadoCobro.Rechazar(Nombre, MotivoRechazo.CuotasNoAdmitidas, "código 12");
                case CuyoPayLegacy.EMISOR_NO_DISPONIBLE:
                    return ResultadoCobro.Rechazar(Nombre, MotivoRechazo.ServicioNoDisponible, "código 91");
                default:
                    return ResultadoCobro.Rechazar(Nombre, MotivoRechazo.Otro, "código " + codigo);
            }
        }
    }
}
