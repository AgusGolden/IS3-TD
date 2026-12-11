using System;

namespace Domain
{
    public class Departamento : Vivienda
    {
        public Departamento(string ubicacion, string localidad, decimal precio,
                            int cantidadAmbientes, int antiguedad, int departamentosPorPiso)
            : base(ubicacion, localidad, precio, cantidadAmbientes, antiguedad)
        {
            if (departamentosPorPiso <= 0)
                throw new ArgumentOutOfRangeException(nameof(departamentosPorPiso), "Debe haber al menos un departamento por piso.");

            DepartamentosPorPiso = departamentosPorPiso;
        }

        public int DepartamentosPorPiso { get; }

        public override string TipoPropiedad => "Departamento";
        protected override decimal PorcentajeImpuesto => 0.01m;
        protected override decimal PorcentajeDescuento => 0.05m;
    }
}
