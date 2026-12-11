namespace Domain
{
    public class Evento
    {
        public Evento(string nombre, decimal multiplicador)
        {
            Nombre = nombre;
            Multiplicador = multiplicador;
        }

        public string Nombre { get; }
        public decimal Multiplicador { get; }
    }
}
