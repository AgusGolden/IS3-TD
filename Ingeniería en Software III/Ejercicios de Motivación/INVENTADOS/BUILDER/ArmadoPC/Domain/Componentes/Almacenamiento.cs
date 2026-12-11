namespace Domain.Componentes
{
    public class Almacenamiento : Componente
    {
        public Almacenamiento(string codigo, string descripcion, decimal precio, int consumoWatts, int capacidadGb, bool esSsd)
            : base(codigo, descripcion, precio, consumoWatts)
        {
            CapacidadGb = capacidadGb;
            EsSsd = esSsd;
        }

        public int CapacidadGb { get; }
        public bool EsSsd { get; }
        public override string Categoria => "Almacenamiento";
    }
}
