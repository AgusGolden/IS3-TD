using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iterator
{
    public class ColeccionPeliculas : Coleccion
    {
        private List<Elemento> peliculaList = new List<Elemento>();
        private Elemento p;
        private int pos = 0;

        public override void Agregar(Elemento e)
        {
            peliculaList.Add(e);
        }

        public override int Cantidad()
        {
            return peliculaList.Count;
        }

        public override Iterador CrearIterador()
        {
            return new IteradorPeliculas(this);
        }

        public override int Posicion()
        {
            return pos;
        }

        public override Elemento RetornarPorIndice(int indice)
        {
            p = peliculaList[indice];
            pos = indice;
            return p;
        }
    }
}
