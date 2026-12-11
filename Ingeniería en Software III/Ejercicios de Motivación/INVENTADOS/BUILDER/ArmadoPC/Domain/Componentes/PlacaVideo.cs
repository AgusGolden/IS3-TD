namespace Domain.Componentes
{
    public class PlacaVideo : Componente
    {
        public PlacaVideo(string codigo, string descripcion, decimal precio, int consumoWatts, int memoriaGb)
            : base(codigo, descripcion, precio, consumoWatts)
        {
            MemoriaGb = memoriaGb;
        }

        public int MemoriaGb { get; }
        public override string Categoria => "Placa de video";
    }
}
