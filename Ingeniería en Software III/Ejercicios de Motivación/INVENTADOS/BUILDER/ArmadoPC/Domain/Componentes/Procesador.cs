namespace Domain.Componentes
{
    public class Procesador : Componente
    {
        public Procesador(string codigo, string descripcion, decimal precio, int consumoWatts, string socket, bool graficaIntegrada)
            : base(codigo, descripcion, precio, consumoWatts)
        {
            Socket = socket;
            GraficaIntegrada = graficaIntegrada;
        }

        public string Socket { get; }
        public bool GraficaIntegrada { get; }
        public override string Categoria => "Procesador";
    }
}
