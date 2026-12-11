using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Services.DAO;
using Services.Domain;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Services.Logic
{
    internal static class LoggerLogic
    {
        public static void StoreLog(Log log, Exception ex = null)
        {
            if (log.Severity == Severity.CriticalError)
            {
                // Enviar correo a soporteNivel1@email.com
                SendEmail("soporteNivel1@email.com", log.Message);
            }
            else if (log.Severity == Severity.FatalError)
            {
                // Enviar correo a soporteNivel1@email.com y copia a soporteNivel2@email.com
                SendEmail("soporteNivel1@email.com", log.Message);
                SendEmail("soporteNivel2@email.com", log.Message);
            }

            LoggerDao.StoreLog(log, ex);
        }

        private static void SendEmail(string emailAddress, string message)
        {
            // Lógica para enviar email
            Debug.WriteLine($"Enviando email a {emailAddress}: {message}");
        }
    }
}
