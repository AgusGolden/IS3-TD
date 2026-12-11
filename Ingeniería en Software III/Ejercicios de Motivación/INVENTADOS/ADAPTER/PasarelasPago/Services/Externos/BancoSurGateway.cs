using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Services.Externos
{
    // ==== Simula el gateway de un banco: NO se puede modificar. ====
    // Recibe y devuelve XML como texto; puede tirar TimeoutException.

    public class BancoSurGateway
    {
        private readonly bool _online;
        private int _secuencia = 90;

        public BancoSurGateway(bool online = true)
        {
            _online = online;
        }

        public string Procesar(string xmlSolicitud)
        {
            if (!_online)
                throw new TimeoutException("BancoSur: el gateway no respondió en 30 s.");

            string tarjeta = Leer(xmlSolicitud, "tarjeta");
            int cuotas = int.Parse(Leer(xmlSolicitud, "cuotas"), CultureInfo.InvariantCulture);
            decimal.Parse(Leer(xmlSolicitud, "importe"), CultureInfo.InvariantCulture);

            if (cuotas > 18)
                return "<respuesta><estado>ERROR</estado><codigo>E-CUO</codigo></respuesta>";
            switch (SimuladorEmisor.Evaluar(tarjeta))
            {
                case "insufficient_funds": return "<respuesta><estado>RECHAZADA</estado><codigo>R-FON</codigo></respuesta>";
                case "expired_card": return "<respuesta><estado>RECHAZADA</estado><codigo>R-VEN</codigo></respuesta>";
                case "invalid_card": return "<respuesta><estado>RECHAZADA</estado><codigo>R-TAR</codigo></respuesta>";
            }
            return $"<respuesta><estado>OK</estado><auth>BS{++_secuencia:00000}</auth></respuesta>";
        }

        private static string Leer(string xml, string etiqueta)
        {
            Match m = Regex.Match(xml ?? string.Empty, $"<{etiqueta}>(.*?)</{etiqueta}>");
            if (!m.Success) throw new FormatException($"BancoSur: falta <{etiqueta}>.");
            return m.Groups[1].Value;
        }
    }
}
