namespace DOMAIN
{
    public class Ejecutivo : Boleto
    {
        private const double AdicionalEjecutivo = 9800;

        public Ejecutivo(int numero, System.DateTime fechaSalida, int tiempoEnDias, double costoEmbarque)
            : base(numero, fechaSalida, tiempoEnDias, costoEmbarque)
        {
        }

        public override TipoBoleto Tipo
        {
            get { return TipoBoleto.Ejecutivo; }
        }

        public override double CostoBoleto()
        {
            return CostoBase + CostoEmbarque + AdicionalEjecutivo;
        }
    }
}
