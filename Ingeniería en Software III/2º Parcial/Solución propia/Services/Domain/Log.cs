using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Domain
{
    public class Log
    {
        public DateTime Date { get; set; }
        public string Message { get; set; }
        public Severity Severity { get; set; }
    }
}
