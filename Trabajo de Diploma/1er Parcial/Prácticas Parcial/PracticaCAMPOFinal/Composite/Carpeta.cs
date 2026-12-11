using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite
{
    public class Carpeta : SystemFile
    {
        public Carpeta(string n) : base(n)
        {
            files = new List<SystemFile>();
        }

        public List<SystemFile> files { get; set; }

        public void LeerArchivos(SystemFile A, string iteracion = "└")
        {
            foreach (SystemFile file in (A as Carpeta).files)
            {
                Console.WriteLine(iteracion + file.Nombre);
                if (file.QueSoy() == "Carpeta")
                {
                    LeerArchivos(file, iteracion.Replace("└", " ") + "└");
                }

            }
        }
    }
}
