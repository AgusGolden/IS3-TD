using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




using Services.Domain;

namespace Domain
{
    public interface ILogger
    {
        void Store(Log log);
        List<Log> GetAll();
    }
}
