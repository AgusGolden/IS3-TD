using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_State
{
    public class Parseador
    {
        private EstrategiaParser Estrategia;
        public string Texto = "";

        public Parseador(EstrategiaParser nEstrategia) { Estrategia = nEstrategia; }

        public void SetEstartegia(EstrategiaParser nEstrategia) { Estrategia = nEstrategia; }

        public void Ejecutar(string T)
        {
            Texto = T;
            Estrategia.Ejecutar(T);
        }
    }
}
