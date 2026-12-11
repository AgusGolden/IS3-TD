namespace Domain.Bienes
{
    public class Automotor : Bien
    {
        public Automotor(string descripcion, string dominio, int modelo, decimal valuacionFiscal) : base(descripcion)
        {
            Dominio = dominio;
            Modelo = modelo;
            ValuacionFiscal = valuacionFiscal;
        }

        public string Dominio { get; }
        public int Modelo { get; }
        public decimal ValuacionFiscal { get; }

        public override void Aceptar(IVisitanteBien visitante) => visitante.Visitar(this);
    }
}
