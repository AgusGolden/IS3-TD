using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class ConfigValueNotFoundException : Exception
    {
        public ConfigValueNotFoundException(string configValue) : base($"No se encontró la referencia a \"{configValue}\" en el archivo de configuración del sistema, o su valor es incorrecto.") { }
    }
}
