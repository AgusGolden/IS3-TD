using Domain;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Factory
{
    public static class DataAccessFactory
    {
        private static readonly DataSourceType dataSourceType;

        static DataAccessFactory()
        {
            string configKey = "DataSourceType_Business";
            try
            {
                dataSourceType = (DataSourceType)Enum.Parse(typeof(DataSourceType), ConfigurationManager.AppSettings[configKey].ToString());
            }
            catch
            {
                throw new Domain.Exceptions.ConfigValueNotFoundException(configKey);
            }
        }

        public static DataAccess.Interfaces.IBoletoRepository BoletoRepository
        {
            get
            {
                switch (dataSourceType)
                {
                    case DataSourceType.SqlServer:
                        return DataAccess.Implementations.SqlServer.BoletoRepository.Current;
                    default:
                        return DataAccess.Implementations.SqlServer.BoletoRepository.Current;
                }
            }
        }
        public static DataAccess.Interfaces.IDestinoRepository DestinoRepository
        {
            get
            {
                return DataAccess.Implementations.Memory.DestinoRepository.Current;
            }
        }
        public static DataAccess.Interfaces.IVentaRepository VentaRepository { 
            get
            {
                switch (dataSourceType)
                {
                    case DataSourceType.SqlServer:
                        return DataAccess.Implementations.SqlServer.VentaRepository.Current;
                    default:
                        return DataAccess.Implementations.SqlServer.VentaRepository.Current;
                }
            } 
        }

        internal enum DataSourceType
        {
            SqlServer = 0
        }
    }
}