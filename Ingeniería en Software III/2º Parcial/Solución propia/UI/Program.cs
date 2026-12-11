using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.Services;
using Services.Domain;

namespace Practica_2do_Parcial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\tIniciando la aplicación...");

            Console.WriteLine("\tCargando configuración desde app.config...");
            ApplicationSettings.Load();
            Console.WriteLine($"\tTipo de logger: {ApplicationSettings.TipoLogger}");
            Console.WriteLine($"\tRuta o conexión: {(ApplicationSettings.TipoLogger == LoggerType.SQL ? ApplicationSettings.ConnStr : ApplicationSettings.FilePath)}");

            Console.WriteLine("\tCreando instancia de ILogger...");
            var logger = LoggerFactory.CreateLogger();
            Console.WriteLine("\tLogger creado con éxito.");

            Console.WriteLine("\tRegistrando logs...");
            logger.Store(new Log { Date = DateTime.Now, Message = "Todo ok", Severity = Severity.Info });
            logger.Store(new Log { Date = DateTime.Now, Message = "CriticalError: se rompió el sistema", Severity = Severity.Error });
            logger.Store(new Log { Date = DateTime.Now, Message = "FatalError: destrucción total", Severity = Severity.Error });
            Console.WriteLine("\tLogs registrados.");

            Console.WriteLine("\tRecuperando logs registrados...");
            var logs = logger.GetAll();
            Console.WriteLine($"\tSe recuperaron {logs.Count} logs:");

            foreach (var log in logs)
            {
                Console.WriteLine($"{log.Date} - {log.Severity}: {log.Message}");
            }

            Console.WriteLine("\nEjecución finalizada correctamente.");
            Console.WriteLine("\nPresione una tecla para salir...");
            Console.ReadKey();
        }
    }
}
