using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DAO;
using Services.Domain;

namespace Services.Services
{
    public static class LoggerFactory
    {
        public static ILogger CreateLogger()
        {
            ILogger baseLogger;

            switch (ApplicationSettings.TipoLogger)
            {
                case LoggerType.SQL:
                    baseLogger = new SqlLogger(ApplicationSettings.ConnStr);
                    break;
                case LoggerType.FILE:
                    baseLogger = new FileLogger(ApplicationSettings.FilePath);
                    break;
                case LoggerType.EXTERNAL:
                    baseLogger = new LoggerAdapter(ApplicationSettings.TipoLogger, ApplicationSettings.FilePath);
                    break;
                default:
                    throw new InvalidOperationException();
            }

            return new EmailNotifierLogger(baseLogger);
        }
    }

}
