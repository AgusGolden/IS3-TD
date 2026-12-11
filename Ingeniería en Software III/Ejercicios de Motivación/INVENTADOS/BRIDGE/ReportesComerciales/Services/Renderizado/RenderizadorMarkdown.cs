using System.Linq;

namespace Services.Renderizado
{
    public class RenderizadorMarkdown : RenderizadorBase
    {
        public override string Extension => "md";

        protected override void EscribirTitulo(string titulo) => Salida.AppendLine($"## {titulo}").AppendLine();

        public override void Nota(string texto) => Salida.AppendLine($"_{Escapar(texto)}_").AppendLine();

        protected override void EscribirEncabezado()
        {
            Salida.AppendLine("| " + string.Join(" | ", Columnas.Select(c => Escapar(c.Nombre))) + " |");
            Salida.AppendLine("|" + string.Join("|", Columnas.Select(c => c.AlineadaDerecha ? "---:" : "---")) + "|");
        }

        protected override void EscribirFila(object[] valores)
            => Salida.AppendLine("| " + string.Join(" | ", valores.Select((v, i) => Escapar(Formatear(v, Columnas[i].Tipo)))) + " |");

        public override void Total(string etiqueta, object valor, TipoDato tipo)
            => Salida.AppendLine().AppendLine($"**{Escapar(etiqueta)}:** {Formatear(valor, tipo)}");

        private static string Escapar(string texto) => (texto ?? string.Empty).Replace("|", "\\|");
    }
}
