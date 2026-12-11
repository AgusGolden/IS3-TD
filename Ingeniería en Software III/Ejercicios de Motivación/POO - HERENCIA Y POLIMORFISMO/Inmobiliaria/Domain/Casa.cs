namespace Domain
{
    public class Casa : Vivienda
    {
        public Casa(string ubicacion, string localidad, decimal precio,
                    int cantidadAmbientes, int antiguedad)
            : base(ubicacion, localidad, precio, cantidadAmbientes, antiguedad)
        {
        }

        public override string TipoPropiedad => "Casa";
        protected override decimal PorcentajeImpuesto => 0.05m;
    }
}
