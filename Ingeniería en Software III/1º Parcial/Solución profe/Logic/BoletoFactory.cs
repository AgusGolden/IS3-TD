using Domain;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public static class BoletoFactory
    {
        public static Boleto CrearBoleto(TipoBoleto tipo, DateTime fechaSalida, Destino destino)
        {
            switch(tipo)
            {
                case TipoBoleto.Turista:
                    return new Turista(Guid.NewGuid(), fechaSalida, destino);
                case TipoBoleto.Ejecutivo:
                    return new Ejecutivo(Guid.NewGuid(), fechaSalida, destino);
                default: 
                    return null;
            }
        }
    }
}
