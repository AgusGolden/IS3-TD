namespace Domain.Componentes
{
    public class Fuente : Componente
    {
        public Fuente(string codigo, string descripcion, decimal precio, int potenciaWatts)
            : base(codigo, descripcion, precio, 0)
        {
            PotenciaWatts = potenciaWatts;
        }

        public int PotenciaWatts { get; }
        public override string Categoria => "Fuente";
    }
}
