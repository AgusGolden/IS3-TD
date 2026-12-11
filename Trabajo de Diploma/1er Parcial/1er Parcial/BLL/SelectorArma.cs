using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using Services;

namespace BLL
{
    public class SelectorArma
    {
        public IArmaStrategy Select (float distancia)
        {
            if (distancia < 10)
            {
                return new RangoCorto();
            }
            if (distancia <= 50)
            {
                return new Ultrasonico();
            }
            if (distancia <= 200)
            {
                return new DestructorBinico();
            }
            return null;
        }
    }
}
