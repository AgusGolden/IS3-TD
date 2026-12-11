namespace Domain.Componentes
{
    public class PlacaMadre : Componente
    {
        public PlacaMadre(string codigo, string descripcion, decimal precio, string socket, TipoMemoria tipoMemoria, int slotsMemoria)
            : base(codigo, descripcion, precio, 30)
        {
            Socket = socket;
            TipoMemoria = tipoMemoria;
            SlotsMemoria = slotsMemoria;
        }

        public string Socket { get; }
        public TipoMemoria TipoMemoria { get; }
        public int SlotsMemoria { get; }
        public override string Categoria => "Placa madre";
    }
}
