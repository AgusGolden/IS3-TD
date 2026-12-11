using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Services.Domain;

namespace Services.DAO.Implementations
{
    public class FileLogger : ILogger
    {

        private readonly string _filePath;
        public FileLogger(string filePath)
        {
            _filePath = filePath;
        }

        public void Store(Services.Domain.Log log)
        {
            string logEntry = $"[{DateTime.Now}] [{log.Severity}] [{log.Message}]";
            File.AppendAllText(_filePath, logEntry + Environment.NewLine);
        }

        public List<Services.Domain.Log> GetAll()
        {
            var logs = new List<Services.Domain.Log>();

            if (!File.Exists(_filePath))
                return logs;

            var lines = File.ReadAllLines(_filePath);
            foreach (var line in lines)
            {
                // Assuming the format is consistent and simple for parsing
                var parts = line.Split(new[] { ' ' }, 3);
                if (parts.Length < 3) continue;

                logs.Add(new Services.Domain.Log(parts[2], ParseSeverity(parts[1])));
            }
            return logs;
        }


        private Services.Domain.Severity ParseSeverity(string severityString)
        {
            // Buscar el índice del primer corchete de cierre después del cual debería estar el nivel de severidad
            int startIndex = severityString.IndexOf(']') + 1;
            if (startIndex == -1 || startIndex >= severityString.Length)
            {
                throw new ArgumentException("Invalid severityString format: missing or misplaced closing bracket");
            }

            // Buscar el índice del segundo corchete de cierre donde termina el nivel de severidad
            int endIndex = severityString.IndexOf(']', startIndex);
            if (endIndex == -1)
            {
                throw new ArgumentException("Invalid severityString format: missing closing bracket for severity");
            }

            // Extraer el nivel de severidad entre corchetes
            string severity = severityString.Substring(startIndex, endIndex - startIndex).Trim();

            // Convertir el nivel de severidad a enum Severity
            switch (severity)
            {
                case "Warning": return Services.Domain.Severity.Warning;
                case "Information": return Services.Domain.Severity.Information;
                case "Error": return Services.Domain.Severity.Error;
                case "CriticalError": return Services.Domain.Severity.CriticalError;
                case "FatalError": return Services.Domain.Severity.FatalError;
                default: throw new ArgumentException("Unknown severity");
            }
        }

    }
}
