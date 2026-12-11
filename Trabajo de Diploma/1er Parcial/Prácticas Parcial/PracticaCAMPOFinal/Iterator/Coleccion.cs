using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iterator
{
    public abstract class Coleccion
    {
        public abstract Iterador CrearIterador();
        public abstract void Agregar(Elemento e);
        public abstract Elemento RetornarPorIndice(int indice);
        public abstract int Cantidad();

        public abstract int Posicion();
    }
}
