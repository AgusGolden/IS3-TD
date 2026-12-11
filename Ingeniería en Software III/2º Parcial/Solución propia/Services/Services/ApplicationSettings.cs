using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DAO;
using Services.Domain;

namespace Services.Services
{
    public static class ApplicationSettings
    {
        public static string ConnStr { get; private set; }
        public static string FilePath { get; private set; }
        public static LoggerType TipoLogger { get; private set; }

        public static void Load()
        {
            ConnStr = ConfigurationManager.AppSettings["ConnStr"] ?? throw new ConfigurationErrorsException("Falta ConnStr en app.config");
            FilePath = ConfigurationManager.AppSettings["FilePath"] ?? throw new ConfigurationErrorsException("Falta FilePath en app.config");

            var tipoLoggerStr = ConfigurationManager.AppSettings["TipoLogger"];
            if (!Enum.TryParse(tipoLoggerStr, out LoggerType tipoLogger))
                throw new ConfigurationErrorsException($"TipoLogger inválido: {tipoLoggerStr}");

            TipoLogger = tipoLogger;
        }

    }

}
