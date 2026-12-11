using DataAccess.Exceptions;
using DataAccess.Interfaces;
using Domain;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Implementations.Mapper
{
    internal sealed class BoletoMapper : IObjectMapper<Boleto>
    {
        #region Singleton
        private static readonly BoletoMapper _instance = new BoletoMapper();
        private BoletoMapper() { }
        public static BoletoMapper Current { get => _instance; }
        #endregion

        public Boleto Fill(object[] values)
        {
            Destino destino = Memory.DestinoRepository.Current.GetById((int)values[(int)BoletoColumns.IdDestino]);

            DateTime fechaSalida = DateTime.Parse(values[(int)BoletoColumns.FechaSalida].ToString());

            Guid numero = Guid.Parse(values[(int)BoletoColumns.Numero].ToString());

            TipoBoleto tipo = (TipoBoleto) Enum.Parse(typeof(TipoBoleto), values[(int)BoletoColumns.TipoBoleto].ToString());

            if (TipoBoleto.Turista == tipo)
            {
                return new Turista(numero, fechaSalida, destino);
            }
            else if (TipoBoleto.Ejecutivo == tipo)
            {
                return new Ejecutivo(numero, fechaSalida, destino);
            }
            else
                throw new MappingException("Boleto");
        }

        private enum BoletoColumns
        {
            TipoBoleto = 0,
            Numero = 1,
            FechaSalida = 2,
            IdDestino = 3
        }
    }
}
