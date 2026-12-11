using DOMAIN;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.FactoryMethod
{
    public class CreadorBoletoEjecutivo : CreadorBoleto
    {
        protected override Boleto CrearBoleto(
            int numero,
            DateTime fechaSalida,
            int tiempoEnDias,
            double costoEmbarque)
        {
            return new Ejecutivo(numero, fechaSalida, tiempoEnDias, costoEmbarque);
        }
    }
}
