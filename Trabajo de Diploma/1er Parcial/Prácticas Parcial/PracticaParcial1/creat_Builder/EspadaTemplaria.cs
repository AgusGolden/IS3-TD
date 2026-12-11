using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace creat_Builder
{
    internal class EspadaTemplaria : IBuilder
    {
        private Espada nEspada = new Espada();
        public void ConstruirHoja()
        {
            nEspada.ColocarHoja(new HojaTemplaria());
        }

        public void ConstruirMango()
        {
            nEspada.ColocarMango(new MangoTemplario());
        }

        public void ConstruirAccesorio()
        {
            nEspada.ColocarAccesorio(new AccPomo());
        }

        public Espada ObtenerProducto()
        {
            return nEspada;
        }
    }
}
