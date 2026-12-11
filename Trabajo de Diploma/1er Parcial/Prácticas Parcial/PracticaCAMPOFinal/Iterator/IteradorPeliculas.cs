using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iterator
{
    public class IteradorPeliculas : Iterador
    {
        private ColeccionPeliculas col;
        private Elemento e;

        public IteradorPeliculas(ColeccionPeliculas nCol)
        {
            col = nCol;
        }

        public override Elemento Actual()
        {
            return e;
        }

        public override void Primero()
        {
            e = col.RetornarPorIndice(0);
        }

        public override void Siguiente()
        {
            e = col.RetornarPorIndice(col.Posicion() + 1);
        }

        public override bool Termino()
        {
            if(col.Cantidad() == col.Posicion()+1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
