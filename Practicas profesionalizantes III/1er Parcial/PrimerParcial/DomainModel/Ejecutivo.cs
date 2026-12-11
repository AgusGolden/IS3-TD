using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Ejecutivo : Boleto
    {
        public const double CostoIncremento = 9800;

        // inicializar una instancia de la subclase 
        public Ejecutivo(int numeroBoleto, DateTime fechaSalida, int tiempoEnDias)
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
