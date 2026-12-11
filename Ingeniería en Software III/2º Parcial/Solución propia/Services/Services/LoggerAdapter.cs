using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DAO;
using Services.Domain;
using Services.External.Cliente;

namespace Services.Services
{
    public class LoggerAdapter : ILogger
    {
        private Logger _logger;

        public LoggerAdapter(LoggerType tipo, string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("El path no puede ser vacío", nameof(path));

            _logger = new Logger(tipo == LoggerType.SQL ? TipoLoggerEnum.SQL : TipoLoggerEnum.File, path);
        }

        public void Store(Log log)
        {
            _logger.Write($"{log.Date:yyyy-MM-dd HH:mm:ss} - {log.Severity}: {log.Message}");
        }

        public List<Log> GetAll()
        {
            return _logger.ReadAll()
                .Select(entry =>
                {
                    try
                    {
                        var dateAndRest = entry.Split(new[] { " - " }, 2, StringSplitOptions.None);
                        var sevAndMsg = dateAndRest[1].Split(new[] { ':' }, 2);

                        var date = Convert.ToDateTime(dateAndRest[0]);
                        var severityStr = sevAndMsg[0].Trim();
                        var message = sevAndMsg[1].Trim();

                        return new Log
                        {
                            Date = date,
                            Severity = Enum.TryParse(severityStr, out Severity sev) ? sev : Severity.Info,
                            Message = message
                        };
                    }
                    catch
                    {
                        return new Log
                        {
                            Date = DateTime.Now,
                            Severity = Severity.Info,
                            Message = entry
                        };
                    }
                    ;
                })
                .ToList();
        }
    }
}
