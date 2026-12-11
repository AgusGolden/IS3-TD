using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace creat_Builder
{
    internal class EspadaKatana : IBuilder
    {
        private Espada nEspada = new Espada();
        public void ConstruirHoja()
        {
            nEspada.ColocarHoja(new HojaKatana());
        }

        public void ConstruirMango()
        {
            nEspada.ColocarMango(new MangoTsuka());
        }

        public void ConstruirAccesorio()
        {
            nEspada.ColocarAccesorio(new AccTsuba());
        }

        public Espada ObtenerProducto()
        {
            return nEspada;
        }
    }
}
