namespace Domain
{
    /// <summary>Una etapa de la obra: qué paso es, cómo se hizo y si se hizo.</summary>
    public class Etapa
    {
        public Etapa(int numero, string nombre, string detalle, bool realizada)
        {
            Numero = numero;
            Nombre = nombre;
            Detalle = detalle;
            Realizada = realizada;
        }

        public int Numero { get; }
        public string Nombre { get; }
        public string Detalle { get; }
        public bool Realizada { get; }
    }
}
