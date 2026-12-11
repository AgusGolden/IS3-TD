using System;

namespace Domain
{
    public class Local : Inmueble
    {
        public Local(string ubicacion, string localidad, decimal precio,
                     decimal superficieTotal, decimal superficieCubierta)
            : base(ubicacion, localidad, precio)
        {
            if (superficieTotal <= 0)
                throw new ArgumentOutOfRangeException(nameof(superficieTotal), "La superficie total debe ser mayor a 0.");
            if (superficieCubierta < 0 || superficieCubierta > superficieTotal)
                throw new ArgumentOutOfRangeException(nameof(superficieCubierta), "La superficie cubierta debe estar entre 0 y la superficie total.");

            SuperficieTotal = superficieTotal;
            SuperficieCubierta = superficieCubierta;
        }

        public decimal SuperficieTotal { get; }
        public decimal SuperficieCubierta { get; }

        public override string TipoPropiedad => "Local";
        protected override decimal PorcentajeImpuesto => 0.12m;
        protected override decimal PorcentajeDescuento => 0.05m;
    }
}
