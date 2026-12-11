using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite
{
    public abstract class SystemFile
    {
        public SystemFile(string n)
        {
            Nombre = n;
        }

        public string Nombre { get; set; }

        public string QueSoy()
        {
            return this.GetType().Name;
        }
    }
}
