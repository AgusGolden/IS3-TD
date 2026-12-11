using System;

namespace Domain
{
    public class Campo : Inmueble
    {
        public Campo(string ubicacion, string localidad, decimal precio,
                     decimal hectareas, bool tieneElectricidad, bool esForestado)
            : base(ubicacion, localidad, precio)
        {
            if (hectareas <= 0)
                throw new ArgumentOutOfRangeException(nameof(hectareas), "Las hectáreas deben ser mayores a 0.");

            Hectareas = hectareas;
            TieneElectricidad = tieneElectricidad;
            EsForestado = esForestado;
        }

        public decimal Hectareas { get; }
        public bool TieneElectricidad { get; }
        public bool EsForestado { get; }

        public override string TipoPropiedad => "Campo";
        protected override decimal PorcentajeImpuesto => 0.10m;
    }
}
