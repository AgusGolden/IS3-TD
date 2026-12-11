using DataAccess.Interfaces;
using Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Implementations.SqlServer
{
    internal sealed class VentaRepository : IVentaRepository
    {
        #region Singleton
        private static readonly VentaRepository _instance = new VentaRepository();
        private VentaRepository() { }
        public static VentaRepository Current { get => _instance; }
        #endregion

        #region Stored Procedure
        private readonly string VentaInsert = "VentaInsert";
        private readonly string VentaListarTodas = "VentaListarTodas";
        #endregion

        public Venta Create(Venta entity)
        {
            SqlParameter[] param = new SqlParameter[] {
                new SqlParameter("@Id", entity.Id),
                new SqlParameter("@FechaVenta", entity.FechaVenta),
                new SqlParameter("@Precio", entity.PrecioTotal)
            };

            Venta venta = null;

            using (var reader = SqlHelper.ExecuteReader(VentaInsert, System.Data.CommandType.StoredProcedure, param))
            {

                while (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);

                    venta = Mapper.VentaMapper.Current.Fill(data);
                }
            }

            foreach (Boleto boleto in entity.Boletos)
            {
                Factory.DataAccessFactory.BoletoRepository.Create(boleto, entity.Id);
                venta.Agregar(boleto);
            }

            return venta;
        }

        public List<Venta> ListarTodas()
        {
            List<Venta> ventas = new List<Venta>();

            using (var reader = SqlHelper.ExecuteReader(VentaListarTodas, System.Data.CommandType.StoredProcedure))
            {
                while (reader.Read())
                {
                    object[] data = new object[reader.FieldCount];
                    reader.GetValues(data);

                    ventas.Add(Mapper.VentaMapper.Current.Fill(data));
                }

                return ventas;
            }
        }
    }
}
