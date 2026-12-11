using System.Collections.Generic;

namespace Domain.Compras
{
    public class ResultadoPromociones
    {
        public ResultadoPromociones(decimal total, IList<ReglaPromocion> aplicadas, IList<string> avisos, decimal descuento)
        {
            Total = total;
            Aplicadas = new List<ReglaPromocion>(aplicadas).AsReadOnly();
            Avisos = new List<string>(avisos).AsReadOnly();
            Descuento = descuento;
        }

        public decimal Total { get; }
        public IReadOnlyList<ReglaPromocion> Aplicadas { get; }
        public IReadOnlyList<string> Avisos { get; }
        public decimal Descuento { get; }
        public decimal ImporteDescontado => decimal.Round(Total * Descuento, 2);
        public decimal TotalFinal => Total - ImporteDescontado;
    }
}
