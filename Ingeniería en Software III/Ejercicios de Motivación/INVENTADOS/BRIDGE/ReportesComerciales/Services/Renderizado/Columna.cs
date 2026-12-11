namespace Services.Renderizado
{
    public enum TipoDato
    {
        Texto,
        Entero,
        Moneda,
        Porcentaje
    }

    public class Columna
    {
        public Columna(string nombre, TipoDato tipo = TipoDato.Texto)
        {
            Nombre = nombre;
            Tipo = tipo;
        }

        public string Nombre { get; }
        public TipoDato Tipo { get; }
        public bool AlineadaDerecha => Tipo != TipoDato.Texto;
    }
}
