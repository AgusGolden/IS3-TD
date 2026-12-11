using System;

namespace Services.Externos
{
    // ==== Simula el SDK de un proveedor externo: NO se puede modificar. ====
    // Trabaja en CENTAVOS (long), con estados en texto y códigos de motivo en inglés.

    public class PagosYaRequest
    {
        public long AmountCents { get; set; }
        public string Currency { get; set; }
        public int Installments { get; set; }
        public string CardToken { get; set; }
        public string Description { get; set; }
    }

    public class PagosYaResponse
    {
        public string Status { get; set; }       // "approved" | "rejected"
        public string ReasonCode { get; set; }   // "insufficient_funds" | "expired_card" | "invalid_card" | ...
        public string TransactionId { get; set; }
    }

    public class PagosYaClient
    {
        private readonly bool _online;
        private int _secuencia = 7000;

        public PagosYaClient(bool online = true)
        {
            _online = online;
        }

        public PagosYaResponse Charge(PagosYaRequest request)
        {
            if (!_online)
                throw new System.Net.WebException("PagosYa: 503 Service Unavailable");
            if (request.Currency != "ARS")
                return new PagosYaResponse { Status = "rejected", ReasonCode = "currency_not_supported" };

            string reason = SimuladorEmisor.Evaluar(request.CardToken);
            if (reason != null)
                return new PagosYaResponse { Status = "rejected", ReasonCode = reason };

            return new PagosYaResponse { Status = "approved", TransactionId = "PY-" + (++_secuencia) };
        }
    }
}
