using System;

namespace Domain
{
    public enum Moneda
    {
        ARS,
        BTC
    }

    public static class MonedaExtensions
    {
        /// <summary>Precisión de cada moneda: centavos para pesos, satoshis para bitcoin.</summary>
        public static int Decimales(this Moneda moneda)
        {
            switch (moneda)
            {
                case Moneda.ARS: return 2;
                case Moneda.BTC: return 8;
                default: throw new ArgumentOutOfRangeException(nameof(moneda), moneda, "Moneda no soportada.");
            }
        }

        /// <summary>Recorta (no redondea hacia arriba) al máximo de decimales de la moneda.</summary>
        public static decimal Truncar(this Moneda moneda, decimal monto)
        {
            decimal factor = 1m;
            for (int i = 0; i < moneda.Decimales(); i++)
                factor *= 10m;
            return decimal.Truncate(monto * factor) / factor;
        }
    }
}
