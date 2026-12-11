namespace Services.Externos
{
    // ==== Simula una librería legacy de un procesador regional: NO se puede modificar. ====
    // Usa double para el monto (!), devuelve códigos numéricos y la autorización por parámetro out.
    // Solo admite hasta 6 cuotas.

    public class CuyoPayLegacy
    {
        public const int OK = 0;
        public const int SIN_FONDOS = 51;
        public const int VENCIDA = 54;
        public const int TARJETA_INVALIDA = 14;
        public const int CUOTAS_INVALIDAS = 12;
        public const int EMISOR_NO_DISPONIBLE = 91;

        private readonly string _nroComercio;
        private readonly bool _online;
        private int _secuencia = 300;

        public CuyoPayLegacy(string nroComercio, bool online = true)
        {
            _nroComercio = nroComercio;
            _online = online;
        }

        public int Autorizar(string nroComercio, double monto, int cuotas, string tarjeta, out string autorizacion)
        {
            autorizacion = null;
            if (!_online || nroComercio != _nroComercio) return EMISOR_NO_DISPONIBLE;
            if (cuotas < 1 || cuotas > 6) return CUOTAS_INVALIDAS;

            switch (SimuladorEmisor.Evaluar(tarjeta))
            {
                case "insufficient_funds": return SIN_FONDOS;
                case "expired_card": return VENCIDA;
                case "invalid_card": return TARJETA_INVALIDA;
            }
            autorizacion = (++_secuencia).ToString("000000");
            return OK;
        }
    }
}
