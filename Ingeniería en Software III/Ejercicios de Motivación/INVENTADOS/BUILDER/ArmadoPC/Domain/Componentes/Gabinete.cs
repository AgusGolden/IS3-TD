namespace Domain.Componentes
{
    public class Gabinete : Componente
    {
        public Gabinete(string codigo, string descripcion, decimal precio, int bahiasAlmacenamiento)
            : base(codigo, descripcion, precio, 5)
        {
            BahiasAlmacenamiento = bahiasAlmacenamiento;
        }

        public int BahiasAlmacenamiento { get; }
        public override string Categoria => "Gabinete";
    }
}
