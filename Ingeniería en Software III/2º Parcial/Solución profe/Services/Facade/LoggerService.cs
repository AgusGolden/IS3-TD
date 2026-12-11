using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.Domain;
using Services.Factory;
using Services.Logic;


namespace Services.Facade
{
    public static class LoggerService
    {
        private static readonly ILogger _logger;

        static LoggerService()
        {
            var loggerFactory = new LoggerFactory();
            _logger = loggerFactory.CreateLogger();
        }

        public static void StoreLog(Log log, Exception ex = null)
        {
            LoggerLogic.StoreLog(log, ex);
            _logger.Store(log); // almacenamos el log utilizando el logger creado
        }

        public static void StoreLog(string message, Severity severity = Severity.Information)
        {
            LoggerLogic.StoreLog(new Log(message, severity));
            _logger.Store(new Log(message, severity)); // Almacenamos el log utilizando el logger creado
        }

        public static void WriteException(Exception ex)
        {
            LoggerLogic.StoreLog(new Log(ex.Message, Severity.Error), ex);
            _logger.Store(new Log(ex.Message, Severity.Error)); // Almacenamos el log de la excepción utilizando el logger creado
        }
    }
}
