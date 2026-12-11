using System.Linq;
using System.Net;

namespace Services.Renderizado
{
    public class RenderizadorHtml : RenderizadorBase
    {
        private bool _tablaAbierta;

        public override string Extension => "html";

        protected override void EscribirTitulo(string titulo)
        {
            _tablaAbierta = false;
            Salida.AppendLine("<!DOCTYPE html>");
            Salida.AppendLine($"<html lang=\"es\"><head><meta charset=\"utf-8\"><title>{H(titulo)}</title>");
            Salida.AppendLine("<style>body{font-family:sans-serif}table{border-collapse:collapse}" +
                              "td,th{border:1px solid #ccc;padding:4px 8px}.n{text-align:right}</style></head><body>");
            Salida.AppendLine($"<h2>{H(titulo)}</h2>");
        }

        public override void Nota(string texto) => Salida.AppendLine($"<p><em>{H(texto)}</em></p>");

        protected override void EscribirEncabezado()
        {
            CerrarTabla();
            Salida.AppendLine("<table><thead><tr>" +
                              string.Concat(Columnas.Select(c => $"<th{Clase(c)}>{H(c.Nombre)}</th>")) +
                              "</tr></thead><tbody>");
            _tablaAbierta = true;
        }

        protected override void EscribirFila(object[] valores)
            => Salida.AppendLine("<tr>" + string.Concat(valores.Select((v, i) =>
                   $"<td{Clase(Columnas[i])}>{H(Formatear(v, Columnas[i].Tipo))}</td>")) + "</tr>");

        public override void Total(string etiqueta, object valor, TipoDato tipo)
        {
            CerrarTabla();
            Salida.AppendLine($"<p><strong>{H(etiqueta)}:</strong> {H(Formatear(valor, tipo))}</p>");
        }

        public override string Finalizar()
        {
            CerrarTabla();
            Salida.AppendLine("</body></html>");
            return Salida.ToString();
        }

        private void CerrarTabla()
        {
            if (!_tablaAbierta) return;
            Salida.AppendLine("</tbody></table>");
            _tablaAbierta = false;
        }

        private static string Clase(Columna c) => c.AlineadaDerecha ? " class=\"n\"" : "";

        private static string H(string texto) => WebUtility.HtmlEncode(texto);
    }
}
