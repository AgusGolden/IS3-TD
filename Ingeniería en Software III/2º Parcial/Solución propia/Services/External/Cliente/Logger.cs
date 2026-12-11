using Services.External.Cliente;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.External.Cliente
{
    public class Logger
    {
        private readonly TipoLoggerEnum _tipo;
        private readonly string _path;

        public Logger(TipoLoggerEnum tipo, string path)
        {
            _tipo = tipo;
            _path = path;
        }

        public void Write(string message)
        {
            System.IO.File.AppendAllText(_path, message + "\n");
        }

        public string[] ReadAll()
        {
            return System.IO.File.Exists(_path)
                ? System.IO.File.ReadAllLines(_path)
                : new string[0];
        }
    }
}
