namespace Domain.Componentes
{
    public class ModuloMemoria : Componente
    {
        public ModuloMemoria(string codigo, string descripcion, decimal precio, TipoMemoria tipo, int capacidadGb)
            : base(codigo, descripcion, precio, 5)
        {
            Tipo = tipo;
            CapacidadGb = capacidadGb;
        }

        public TipoMemoria Tipo { get; }
        public int CapacidadGb { get; }
        public override string Categoria => "Memoria";
    }
}
