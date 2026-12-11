using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_State
{
    public class ParsearAMayusculas : EstrategiaParser
    {
        public void Ejecutar(string t)
        {
            Console.WriteLine(t.ToUpper());
        }

    }
}
