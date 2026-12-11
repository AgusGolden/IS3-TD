using System;
using System.Configuration;
using System.Globalization;

namespace Services.Configuracion
{
    /// <summary>
    /// SINGLETON de solo lectura: lee App.config una sola vez (y no en cada consulta)
    /// y valida los valores al arrancar.
    /// </summary>
    public sealed class ConfiguracionClinica
    {
        private static readonly Lazy<ConfiguracionClinica> _instancia =
            new Lazy<ConfiguracionClinica>(() => new ConfiguracionClinica());

        private ConfiguracionClinica()
        {
            DuracionTurnoMinutos = Leer("DuracionTurnoMinutos", 30);
            MaximoIntentosLogin = Leer("MaximoIntentosLogin", 3);
            HoraApertura = Leer("HoraApertura", 8);
            HoraCierre = Leer("HoraCierre", 20);

            if (HoraApertura >= HoraCierre)
                throw new ConfigurationErrorsException("HoraApertura debe ser menor que HoraCierre.");
        }

        public static ConfiguracionClinica Instancia => _instancia.Value;

        public int DuracionTurnoMinutos { get; }
        public int MaximoIntentosLogin { get; }
        public int HoraApertura { get; }
        public int HoraCierre { get; }

        private static int Leer(string clave, int porDefecto)
        {
            string valor = ConfigurationManager.AppSettings[clave];
            if (string.IsNullOrWhiteSpace(valor))
                return porDefecto;
            if (!int.TryParse(valor, NumberStyles.Integer, CultureInfo.InvariantCulture, out int numero) || numero <= 0)
                throw new ConfigurationErrorsException($"El valor de '{clave}' en App.config no es un entero positivo.");
            return numero;
        }
    }
}
