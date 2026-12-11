using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Turista : Boleto
    {
        public const double CostoIncremento = 8400;

        // inicializar una instancia de la subclase 
        public Turista(int numeroBoleto, DateTime fechaSalida, int tiempoEnDias)
            : base(numeroBoleto)
        {
            FechaSalida = fechaSalida;
            TiempoEnDias = tiempoEnDias;
        }

        // calcula el costo total
        public override double CostoBoleto()
        {
            return CostoEmbarque + CostoIncremento;
        }
    }
}
