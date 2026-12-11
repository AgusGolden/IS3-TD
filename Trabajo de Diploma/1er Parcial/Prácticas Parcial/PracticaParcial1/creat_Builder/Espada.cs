using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace creat_Builder
{
    internal class Espada
    {
        private IHoja hoja;
        private IMango mango;
        private IAccesorio accesorio;

        public void ColocarHoja(IHoja nHoja)
        {
            hoja = nHoja;
            Console.WriteLine($"Se ha colocado {nHoja.TipoHoja()}");
        }

        public void ColocarMango(IMango nMango)
        {
            mango = nMango;
            Console.WriteLine($"Se ha colocado {nMango.DescripcionMango()}");
        }

        public void ColocarAccesorio(IAccesorio nAccesorio)
        {
            accesorio = nAccesorio;
            Console.WriteLine($"Se ha colocado {nAccesorio.TipoAccesorio()}");
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"Tu espada tiene {hoja.TipoHoja()}, {mango.DescripcionMango()} y {accesorio.TipoAccesorio()}");
        }
    }
}
