using System.Collections.Generic;
using System.Linq;

namespace Services.Renderizado
{
    /// <summary>Texto de ancho fijo para consola o impresora. Necesita todas las filas para calcular anchos.</summary>
    public class RenderizadorTexto : RenderizadorBase
    {
        private List<string[]> _filas = new List<string[]>();
        private readonly List<string> _pie = new List<string>();

        public override string Extension => "txt";

        protected override void EscribirTitulo(string titulo)
        {
            _filas = new List<string[]>();
            _pie.Clear();
            Salida.AppendLine(titulo.ToUpperInvariant());
            Salida.AppendLine(new string('=', titulo.Length));
        }

        public override void Nota(string texto) => Salida.AppendLine(texto);

        protected override void EscribirEncabezado() => _filas.Add(Columnas.Select(c => c.Nombre).ToArray());

        protected override void EscribirFila(object[] valores)
            => _filas.Add(valores.Select((v, i) => Formatear(v, Columnas[i].Tipo)).ToArray());

        public override void Total(string etiqueta, object valor, TipoDato tipo)
            => _pie.Add($"{etiqueta}: {Formatear(valor, tipo)}");

        public override string Finalizar()
        {
            int[] anchos = Enumerable.Range(0, Columnas.Length).Select(i => _filas.Max(f => f[i].Length)).ToArray();
            for (int f = 0; f < _filas.Count; f++)
            {
                Salida.AppendLine(string.Join("  ", _filas[f].Select((celda, i) =>
                    Columnas[i].AlineadaDerecha ? celda.PadLeft(anchos[i]) : celda.PadRight(anchos[i]))).TrimEnd());
                if (f == 0)
                    Salida.AppendLine(string.Join("  ", anchos.Select(a => new string('-', a))));
            }
            foreach (string linea in _pie)
                Salida.AppendLine(linea);
            return Salida.ToString();
        }
    }
}
