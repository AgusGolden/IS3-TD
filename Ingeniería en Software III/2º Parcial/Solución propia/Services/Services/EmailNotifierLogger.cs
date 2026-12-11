using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Services.DAO;
using Services.Domain;

namespace Services.Services
{
    public class EmailNotifierLogger : ILogger
    {
        private readonly ILogger _inner;

        public EmailNotifierLogger(ILogger inner) => _inner = inner;

        public void Store(Log log)
        {
            _inner.Store(log);

            if (log.Message.Contains("CriticalError"))
                Console.WriteLine("Enviar email a soporteNivel1@email.com");

            if (log.Message.Contains("FatalError"))
                Console.WriteLine("Enviar email a soporteNivel2@email.com");
        }

        public List<Log> GetAll() => _inner.GetAll();
    }

}
