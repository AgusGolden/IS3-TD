using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Domain
{
    public class Log
    {
        public string Message { get; set; }
        public Severity Severity { get; set; }
        public DateTime Date { get; set; }

        public Log(string message, Severity severity, DateTime date = default)
        {
            Message = message;
            Severity = severity;
            Date = (date == default) ? DateTime.Now : date;
        }
    }
}
