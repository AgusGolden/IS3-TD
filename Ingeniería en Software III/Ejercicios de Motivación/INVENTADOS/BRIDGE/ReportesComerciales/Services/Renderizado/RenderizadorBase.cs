using System;
using System.Globalization;
using System.Text;

namespace Services.Renderizado
{
    /// <summary>Estado común: el texto que se va armando y las columnas de la tabla actual.</summary>
    public abstract class RenderizadorBase : IRenderizador
    {
        protected static readonly CultureInfo Ar = new CultureInfo("es-AR");
        protected StringBuilder Salida { get; private set; } = new StringBuilder();
        protected Columna[] Columnas { get; private set; } = new Columna[0];

        public abstract string Extension { get; }

        public void Iniciar(string titulo)
        {
            Salida = new StringBuilder();
            Columnas = new Columna[0];
            EscribirTitulo(titulo);
        }

        public abstract void Nota(string texto);

        public void Tabla(Columna[] columnas)
        {
            Columnas = columnas ?? throw new ArgumentNullException(nameof(columnas));
            EscribirEncabezado();
        }

        public void Fila(object[] valores)
        {
            if (valores == null || valores.Length != Columnas.Length)
                throw new ArgumentException($"La fila tiene {valores?.Length ?? 0} valores y la tabla {Columnas.Length} columnas.");
            EscribirFila(valores);
        }

        public abstract void Total(string etiqueta, object valor, TipoDato tipo);

        public virtual string Finalizar() => Salida.ToString();

        protected abstract void EscribirTitulo(string titulo);
        protected abstract void EscribirEncabezado();
        protected abstract void EscribirFila(object[] valores);

        /// <summary>Formato "para humanos" (texto, Markdown, HTML).</summary>
        protected static string Formatear(object valor, TipoDato tipo)
        {
            switch (tipo)
            {
                case TipoDato.Moneda: return Convert.ToDecimal(valor).ToString("C2", Ar);
                case TipoDato.Porcentaje: return Convert.ToDecimal(valor).ToString("P1", Ar);
                case TipoDato.Entero: return Convert.ToInt64(valor).ToString("N0", Ar);
                default: return Convert.ToString(valor, Ar);
            }
        }
    }
}
