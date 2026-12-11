namespace Domain
{
    /// <summary>
    /// Posición en el lienzo. Es una clase (tipo referencia) a propósito:
    /// si el clon la compartiera con el original, mover uno movería al otro.
    /// Por eso Figura.Clonar() la copia en profundidad.
    /// </summary>
    public class Punto
    {
        public Punto(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int X { get; set; }
        public int Y { get; set; }

        public Punto Copiar() => new Punto(X, Y);

        public override string ToString() => $"({X}, {Y})";
    }
}
