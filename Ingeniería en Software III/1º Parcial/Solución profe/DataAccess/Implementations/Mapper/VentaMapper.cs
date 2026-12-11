using DataAccess.Implementations.SqlServer;
using DataAccess.Interfaces;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Implementations.Mapper
{
    internal class VentaMapper : IObjectMapper<Venta>
    {
        #region Singleton
        private static readonly VentaMapper _instance = new VentaMapper();
        private VentaMapper() { }
        public static VentaMapper Current { get => _instance; }
        #endregion

        public Venta Fill(object[] values)
        {
            Guid id = Guid.Parse(values[(int)VentaColumns.Id].ToString());
            
            Venta venta = new Venta(id)
            {
                FechaVenta = DateTime.Parse(values[(int)VentaColumns.FechaVenta].ToString())
            };

            List<Boleto> boletos = DataAccess.Factory.DataAccessFactory.BoletoRepository.ListarBoletosPorVenta(id);
            foreach (var boleto in boletos)
                venta.Agregar(boleto);

            return venta;
        }

        public enum VentaColumns
        {
            Id = 0,
            FechaVenta = 1,
            Precio = 2, 
        }
    }
}
