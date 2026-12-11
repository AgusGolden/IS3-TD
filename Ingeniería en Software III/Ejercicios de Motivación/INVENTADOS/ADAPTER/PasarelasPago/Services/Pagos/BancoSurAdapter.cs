using System;
using System.Globalization;
using System.Security;
using System.Text.RegularExpressions;
using Domain;
using Services.Externos;

namespace Services.Pagos
{
    /// <summary>
    /// ADAPTER DE CLASE: HEREDA del gateway (en vez de contenerlo) e implementa la interfaz target.
    /// En C# solo es posible porque el adaptee es una clase no sellada y el target es una interfaz.
    /// Arma el XML de la solicitud, interpreta el XML de respuesta y traduce la TimeoutException.
    /// </summary>
    public class BancoSurAdapter : BancoSurGateway, IPasarelaPago
    {
        public BancoSurAdapter(bool online = true) : base(online) { }

        public string Nombre => "BancoSur";
        public int MaximoCuotas => 18;

        public ResultadoCobro Cobrar(SolicitudCobro solicitud)
        {
            string xml =
                "<solicitud>" +
                $"<importe>{solicitud.Importe.ToString("0.00", CultureInfo.InvariantCulture)}</importe>" +
                $"<cuotas>{solicitud.Cuotas}</cuotas>" +
                $"<tarjeta>{SecurityElement.Escape(solicitud.TokenTarjeta)}</tarjeta>" +
                "</solicitud>";

            string respuesta;
            try
            {
                respuesta = Procesar(xml);   // método heredado del adaptee
            }
            catch (TimeoutException ex)
            {
                return ResultadoCobro.Rechazar(Nombre, MotivoRechazo.ServicioNoDisponible, ex.Message);
            }

            string estado = Valor(respuesta, "estado");
            if (estado == "OK")
                return ResultadoCobro.Aprobar(Nombre, Valor(respuesta, "auth"));

            string codigo = Valor(respuesta, "codigo");
            return ResultadoCobro.Rechazar(Nombre, Traducir(codigo), codigo);
        }

        private static MotivoRechazo Traducir(string codigo)
        {
            switch (codigo)
            {
                case "R-FON": return MotivoRechazo.FondosInsuficientes;
                case "R-VEN": return MotivoRechazo.TarjetaVencida;
                case "R-TAR": return MotivoRechazo.TarjetaInvalida;
                case "E-CUO": return MotivoRechazo.CuotasNoAdmitidas;
                default: return MotivoRechazo.Otro;
            }
        }

        private static string Valor(string xml, string etiqueta)
        {
            Match m = Regex.Match(xml, $"<{etiqueta}>(.*?)</{etiqueta}>");
            return m.Success ? m.Groups[1].Value : null;
        }
    }
}
