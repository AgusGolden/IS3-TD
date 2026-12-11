using System;

namespace Domain.Bienes
{
    public class PlazoFijo : Bien
    {
        public PlazoFijo(string descripcion, decimal capital, decimal tasaNominalAnual, DateTime constitucion, DateTime vencimiento)
            : base(descripcion)
        {
            Capital = capital;
            TasaNominalAnual = tasaNominalAnual;
            Constitucion = constitucion;
            Vencimiento = vencimiento;
        }

        public decimal Capital { get; }
        public decimal TasaNominalAnual { get; }
        public DateTime Constitucion { get; }
        public DateTime Vencimiento { get; }

        /// <summary>Interés devengado hasta una fecha (interés simple, año de 365 días).</summary>
        public decimal InteresDevengadoAl(DateTime fecha)
        {
            DateTime hasta = fecha < Vencimiento ? fecha : Vencimiento;
            int dias = Math.Max(0, (hasta.Date - Constitucion.Date).Days);
            return decimal.Round(Capital * TasaNominalAnual * dias / 365m, 2);
        }

        public override void Aceptar(IVisitanteBien visitante) => visitante.Visitar(this);
    }
}
