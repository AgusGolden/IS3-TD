using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.Domain;
using System.Diagnostics;
using System.Configuration;
using System.IO;

namespace Services.DAO
{
    internal static class LoggerDao
    {
        private static string PathLogError { get; set; } = ConfigurationManager.AppSettings["PathLogError"];
        private static string PathLogInfo { get; set; } = ConfigurationManager.AppSettings["PathLogInfo"];

        public static void StoreLog(Log log, Exception ex = null)
        {
            string formatMessage = FormatMessage(log);

            switch (log.Severity)
            {
                case Severity.Error:
                    formatMessage += ex.StackTrace;
                    WriteToFile(PathLogInfo, FormatMessage(log));
                    break;

                case Severity.Warning:
                    //formatMessage += ex.StackTrace;
                    WriteToFile(PathLogInfo, FormatMessage(log));
                    break;

                case Severity.Information:
                    //formatMessage += ex.StackTrace;
                    WriteToFile(PathLogInfo, FormatMessage(log));
                    break;

                case Severity.CriticalError:
                    //formatMessage += ex.StackTrace;
                    WriteToFile(PathLogInfo, FormatMessage(log));
                    break;

                case Severity.FatalError:
                    //formatMessage += ex.StackTrace;
                    WriteToFile(PathLogInfo, FormatMessage(log));
                    break;
            }
        }

        private static string FormatMessage(Log log)
        {
            return $"[{log.Date.ToString("dd/MM/yyyy HH:mm:ss")}] [{log.Severity}] [{log.Message}]";
        }

        private static void WriteToFile(string path, string message)
        {
            //Definir política de depuración de logs (Corte)
            path = DateTime.Now.ToString("dd-MM-yyyy") + path;

            using (StreamWriter str = new StreamWriter(path, true))
            {
                str.WriteLine(message);
            }
        }
    }
}
