using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace creat_Builder
{
    internal class BuilderDirector
    {
        public void Construye(IBuilder nConstructor)
        {
            nConstructor.ConstruirHoja();
            nConstructor.ConstruirMango();
            nConstructor.ConstruirAccesorio();
        }
    }
}
