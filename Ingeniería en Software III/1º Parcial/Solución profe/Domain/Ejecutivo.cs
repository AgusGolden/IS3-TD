using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Ejecutivo : Boleto
    {
        public Ejecutivo(Guid numeroBoleto, DateTime fechaSalida, Destino destino) : base(numeroBoleto, fechaSalida, destino) { }

        public override double CostoBoleto()
        {
            string keySetting = "PRECIO_EJECUTIVO";
            try
            {
                double costo = Double.Parse(ConfigurationManager.AppSettings[keySetting]);
                return this.CostoEmbarque + costo;
            }
            catch
            {
                throw new ConfigValueNotFoundException(keySetting);
            }
        }
    }
}
