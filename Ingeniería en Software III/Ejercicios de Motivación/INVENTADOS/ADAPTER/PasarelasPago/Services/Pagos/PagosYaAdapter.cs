using System;
using System.Net;
using Domain;
using Services.Externos;

namespace Services.Pagos
{
    /// <summary>
    /// ADAPTER DE OBJETO: contiene al cliente de PagosYa (composición) y traduce:
    /// pesos -> centavos, estados en texto -> ResultadoCobro, reason codes -> MotivoRechazo,
    /// WebException -> ServicioNoDisponible.
    /// </summary>
    public class PagosYaAdapter : IPasarelaPago
    {
        private readonly PagosYaClient _cliente;

        public PagosYaAdapter(PagosYaClient cliente)
        {
            _cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
        }

        public string Nombre => "PagosYa";
        public int MaximoCuotas => 12;

        public ResultadoCobro Cobrar(SolicitudCobro solicitud)
        {
            var request = new PagosYaRequest
            {
                AmountCents = (long)(solicitud.Importe * 100),   // el Domain garantiza 2 decimales: no se pierde nada
                Currency = "ARS",
                Installments = solicitud.Cuotas,
                CardToken = solicitud.TokenTarjeta,
                Description = "Cobro a " + solicitud.Cliente
            };

            PagosYaResponse response;
            try
            {
                response = _cliente.Charge(request);
            }
            catch (WebException ex)
            {
                return ResultadoCobro.Rechazar(Nombre, MotivoRechazo.ServicioNoDisponible, ex.Message);
            }

            if (response.Status == "approved")
                return ResultadoCobro.Aprobar(Nombre, response.TransactionId);

            return ResultadoCobro.Rechazar(Nombre, Traducir(response.ReasonCode), response.ReasonCode);
        }

        private static MotivoRechazo Traducir(string reasonCode)
        {
            switch (reasonCode)
            {
                case "insufficient_funds": return MotivoRechazo.FondosInsuficientes;
                case "expired_card": return MotivoRechazo.TarjetaVencida;
                case "invalid_card": return MotivoRechazo.TarjetaInvalida;
                default: return MotivoRechazo.Otro;
            }
        }
    }
}
