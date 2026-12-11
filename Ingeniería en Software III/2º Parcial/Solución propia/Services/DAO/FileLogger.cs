using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.Domain;

namespace Services.DAO
{
    public class FileLogger : ILogger
    {
        private string _filePath;

        public FileLogger(string path)
        {
            _filePath = path;
        }

        public void Store(Log log)
        {
            File.AppendAllText(_filePath, $"{log.Date} - {log.Severity}: {log.Message}\n");
        }

        public List<Log> GetAll()
        {
            return File.ReadAllLines(_filePath)
                       .Select(line =>
                       {
                           var parts = line.Split(':');
                           return new Log
                           {
                               Date = DateTime.Parse(parts[0]),
                               Severity = (Severity)Enum.Parse(typeof(Severity), parts[1]),
                               Message = parts[2]
                           };
                       }).ToList();
        }
    }

}
