using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DAO;
using Services.DAO.Implementations;
using Services.Domain;
using Services.Factory;

namespace Services.Factory
{
    public class LoggerFactory : ILoggerFactory
    {
        public ILogger CreateLogger()
        {
            if (ApplicationSettings.LoggerType == LoggerType.Memory)
            {
                return new FileLogger(ApplicationSettings.LogFilePath);
            }
            else if (ApplicationSettings.LoggerType == LoggerType.SqlServer)
            {
                return new SqlLogger(ApplicationSettings.SqlConnectionString);
            }
            else
            {
                throw new Exception("Tipo de logger no soportado");
            }
        }
    }
}
