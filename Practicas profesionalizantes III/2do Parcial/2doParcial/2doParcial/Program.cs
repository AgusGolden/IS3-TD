using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services;
using Services.DAO.Implementations;
using Services.Domain;
using Services.Facade;


namespace UI
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Determinar el tipo de logger a utilizar
            ILogger logger;
            if (ApplicationSettings.LoggerType == LoggerType.Memory)
            {
                logger = new FileLogger(ApplicationSettings.LogFilePath);
            }
            else if (ApplicationSettings.LoggerType == LoggerType.SqlServer)
            {
                logger = new SqlLogger(ApplicationSettings.SqlConnectionString);
            }
            else
            {
                throw new InvalidOperationException("Tipo de logger no válido especificado en la configuración.");
            }

            // Ejemplo de prueba de log
            Log log = new Log("Mensaje de prueba", Severity.Information);
            logger.Store(log);

            LoggerService.StoreLog("Probando");

            log = new Log("mensaje", Severity.Warning);

            LoggerService.StoreLog(log);

            try
            {
                throw new Exception("Exception custom");
            }
            catch (Exception ex)
            {
                LoggerService.WriteException(ex);
            }

            // Leer el archivo de configuración:
            Console.WriteLine($"Leyendo el path del log '{Services.Domain.ApplicationSettings.LogFilePath}'");
            Console.WriteLine($"Leyendo con app '{Services.Domain.ApplicationSettings.SqlConnectionString}'");

            Console.ReadKey();
        }
    }
}
