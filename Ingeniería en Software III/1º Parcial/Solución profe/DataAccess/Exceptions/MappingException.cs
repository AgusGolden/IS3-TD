using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Exceptions
{
    public class MappingException : Exception
    {
        public MappingException(string clase) : base($"Error al mapear la entidad {clase}.") { }
    }
}
