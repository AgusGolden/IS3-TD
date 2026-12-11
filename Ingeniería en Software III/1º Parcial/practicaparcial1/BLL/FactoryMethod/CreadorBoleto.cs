using DOMAIN;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.FactoryMethod
{
    public abstract class CreadorBoleto
    {
        protected abstract Boleto CrearBoleto(
            int numero,
            DateTime fechaSalida,
            int tiempoEnDias,
            double costoEmbarque
        );

        public Boleto ProcesarBoleto(
            int numero,
            DateTime fechaSalida,
            int tiempoEnDias,
            double costoEmbarque)
        {
            Boleto boleto = CrearBoleto(
                numero,
                fechaSalida,
                tiempoEnDias,
                costoEmbarque
            );

            return boleto;
        }
    }
}
