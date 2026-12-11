using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public abstract class Boleto
    {
        private static double _costoEmbarque; 
        internal Boleto(Guid numeroBoleto, DateTime fechaSalida, Destino destino)
        {
            string keySetting = "PRECIO_BASE";

            try
            {
                this.Destino = destino;
                this.FechaSalida = fechaSalida;
                this.Numero = numeroBoleto; 
                _costoEmbarque = Double.Parse(ConfigurationManager.AppSettings[keySetting]);
            }
            catch
            {
                throw new ConfigValueNotFoundException(keySetting);
            }
        }

        public double CostoEmbarque { get { return _costoEmbarque; } }
        public Destino Destino { get; set; }
        public DateTime FechaSalida { get; set; }
        public Guid Numero { get; }
        public double TiempoEnDias { 
            get
            {
                return this.Destino.TiempoEnDias;
            }
            set { } }

        public DateTime CalcularRegreso()
        {
            return this.FechaSalida.AddDays(this.TiempoEnDias);
        }

        public abstract double CostoBoleto();
    }
}
