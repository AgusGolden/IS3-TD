namespace DOMAIN
{
    public class Turista : Boleto
    {
        private const double AdicionalTurista = 8400;

        public Turista(int numero, System.DateTime fechaSalida, int tiempoEnDias, double costoEmbarque)
            : base(numero, fechaSalida, tiempoEnDias, costoEmbarque)
        {
        }

        public override TipoBoleto Tipo
        {
            get { return TipoBoleto.Turista; }
        }

        public override double CostoBoleto()
        {
            return CostoBase + CostoEmbarque + AdicionalTurista;
        }
    }
}
