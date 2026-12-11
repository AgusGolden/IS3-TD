using DataAccess.Implementations.SqlServer;
using DataAccess.Interfaces;
using Domain;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Implementations.SqlServer
{
    internal sealed class BoletoRepository : IBoletoRepository
    {
        #region Singleton
        private static readonly BoletoRepository _instance = new BoletoRepository();
        private BoletoRepository() { }
        public static BoletoRepository Current { get => _instance; }
        #endregion

        #region Stored Procedure
        private readonly string BoletosInsert = "BoletosInsert";
        private readonly string BoletosListarPorVenta = "BoletosListarPorVenta";
        #endregion

        public Boleto Create(Boleto entity, Guid idVenta)
        {
            TipoBoleto tipo = TipoBoleto.Turista;

            if (entity is Turista)
                tipo = TipoBoleto.Turista;
            else if (entity is Ejecutivo)
                tipo = TipoBoleto.Ejecutivo;

            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@TipoBoleto", tipo),
                new SqlParameter("@Numero", entity.Numero),
                new SqlParameter("@FechaSalida", entity.FechaSalida),
                new SqlParameter("@Precio", entity.CostoBoleto()),
                new SqlParameter("@IdVenta", idVenta),
                new SqlParameter("@IdDestino", entity.Destino.Id)
            };

            Boleto boleto = null;

            using (var reader = SqlHelper.ExecuteReader(BoletosInsert, System.Data.CommandType.StoredProcedure, param))
            {

                while (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);

                    boleto = Mapper.BoletoMapper.Current.Fill(data);
                }

                return boleto;
            }
        }

        public Boleto Create(Boleto entity)
        {
            throw new NotImplementedException();
        }

        public List<Boleto> ListarBoletosPorVenta(Guid idVenta)
        {
            List<Boleto> boletos = new List<Boleto>();

            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@IdVenta", idVenta)
            };

            using (var reader = SqlHelper.ExecuteReader(BoletosListarPorVenta, System.Data.CommandType.StoredProcedure, param))
            {
                while (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);

                    boletos.Add(Mapper.BoletoMapper.Current.Fill(data));
                }
                return boletos;
            }
        }

    }
}
