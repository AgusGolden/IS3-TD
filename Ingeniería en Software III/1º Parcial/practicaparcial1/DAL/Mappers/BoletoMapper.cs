using DOMAIN;
using System;
using System.Globalization;

namespace DAL.Mappers
{
    // Convierte un Boleto a una linea de texto y viceversa.
    // Formato: Tipo;Numero;FechaSalida;TiempoEnDias;CostoEmbarque
    internal static class BoletoMapper
    {
        private const char Separador = ';';
        private const string FormatoFecha = "yyyy-MM-dd";

        public static string ALinea(Boleto boleto)
        {
            return string.Join(Separador.ToString(),
                boleto.Tipo.ToString(),
                boleto.Numero.ToString(CultureInfo.InvariantCulture),
                boleto.FechaSalida.ToString(FormatoFecha, CultureInfo.InvariantCulture),
                boleto.TiempoEnDias.ToString(CultureInfo.InvariantCulture),
                boleto.CostoEmbarque.ToString(CultureInfo.InvariantCulture));
        }

        public static Boleto DesdeLinea(string linea)
        {
            string[] campos = linea.Split(Separador);

            if (campos.Length != 5)
            {
                throw new FormatException("Linea de boleto invalida: " + linea);
            }

            TipoBoleto tipo = (TipoBoleto)Enum.Parse(typeof(TipoBoleto), campos[0]);
            int numero = int.Parse(campos[1], CultureInfo.InvariantCulture);
            DateTime fechaSalida = DateTime.ParseExact(campos[2], FormatoFecha, CultureInfo.InvariantCulture);
            int tiempoEnDias = int.Parse(campos[3], CultureInfo.InvariantCulture);
            double costoEmbarque = double.Parse(campos[4], CultureInfo.InvariantCulture);

            switch (tipo)
            {
                case TipoBoleto.Turista:
                    return new Turista(numero, fechaSalida, tiempoEnDias, costoEmbarque);
                case TipoBoleto.Ejecutivo:
                    return new Ejecutivo(numero, fechaSalida, tiempoEnDias, costoEmbarque);
                default:
                    throw new FormatException("Tipo de boleto desconocido: " + campos[0]);
            }
        }
    }
}
