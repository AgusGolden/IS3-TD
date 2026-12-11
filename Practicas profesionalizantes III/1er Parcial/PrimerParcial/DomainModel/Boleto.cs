using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public abstract class Boleto
    {
        public const double CostoEmbarque = 9950;

        public int Numero
        { get; private set; }

        public DateTime FechaSalida 
        { get; set; }

        public int TiempoEnDias 
        { get; set; }


        // constructor protegido que obtiene el valor de Numero al crear instancias de Boleto
        protected Boleto(int numeroBoleto)
        {
            Numero = numeroBoleto;
        }

        // debe ser implementado en las clases derivadas.
        public abstract double CostoBoleto();

        public DateTime CalcularRegreso()
        {
            return FechaSalida.AddDays(TiempoEnDias);
        }

    }
}
