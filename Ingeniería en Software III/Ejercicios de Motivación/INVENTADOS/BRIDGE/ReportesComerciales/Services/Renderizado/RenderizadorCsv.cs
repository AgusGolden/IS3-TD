using System;
using System.Globalization;
using System.Linq;

namespace Services.Renderizado
{
    /// <summary>
    /// CSV para abrir en Excel (configuración regional argentina: separador ';' y coma decimal).
    /// Los números van SIN símbolo ni separador de miles, para que la planilla pueda calcular.
    /// </summary>
    public class RenderizadorCsv : RenderizadorBase
    {
        private const char Separador = ';';

        public override string Extension => "csv";

        protected override void EscribirTitulo(string titulo) => Salida.AppendLine(Campo(titulo));

        public override void Nota(string texto) => Salida.AppendLine(Campo(texto));

        protected override void EscribirEncabezado()
            => Salida.AppendLine(string.Join(Separador.ToString(), Columnas.Select(c => Campo(c.Nombre))));

        protected override void EscribirFila(object[] valores)
            => Salida.AppendLine(string.Join(Separador.ToString(), valores.Select((v, i) => Valor(v, Columnas[i].Tipo))));

        public override void Total(string etiqueta, object valor, TipoDato tipo)
            => Salida.AppendLine(Campo(etiqueta) + Separador + Valor(valor, tipo));

        private static string Valor(object valor, TipoDato tipo)
        {
            switch (tipo)
            {
                case TipoDato.Moneda: return Convert.ToDecimal(valor).ToString("0.00", Ar);
                case TipoDato.Porcentaje: return Convert.ToDecimal(valor).ToString("0.0000", Ar);
                case TipoDato.Entero: return Convert.ToInt64(valor).ToString(CultureInfo.InvariantCulture);
                default: return Campo(Convert.ToString(valor, Ar));
            }
        }

        /// <summary>Comillas si el texto tiene separador, comillas o saltos de línea (RFC 4180).</summary>
        private static string Campo(string texto)
        {
            texto = texto ?? string.Empty;
            return texto.IndexOfAny(new[] { Separador, '"', '\n', '\r' }) >= 0
                ? "\"" + texto.Replace("\"", "\"\"") + "\""
                : texto;
        }
    }
}
