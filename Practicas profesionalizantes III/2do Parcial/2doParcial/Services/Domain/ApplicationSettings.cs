using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Domain
{
    public static class ApplicationSettings
    {
        public static string LogFilePath { get; private set; }
        public static string SqlConnectionString { get; private set; }
        public static LoggerType LoggerType { get; private set; }

        
        static ApplicationSettings()
        {
            LogFilePath = ConfigurationManager.AppSettings["LogFilePath"];
            SqlConnectionString = ConfigurationManager.ConnectionStrings["SqlConnectionString"].ConnectionString;
            Enum.TryParse(ConfigurationManager.AppSettings["LoggerType"], out LoggerType loggerType);
            LoggerType = loggerType;
        }
    }
}

