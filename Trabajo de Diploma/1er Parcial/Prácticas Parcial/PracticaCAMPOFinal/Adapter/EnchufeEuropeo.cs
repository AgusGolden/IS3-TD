using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class EnchufeEuropeo
    {
        //Al enchufe se le genera la acción de "enchufar" el dispositivo d
        public string Enchufar(Dispositivo d)
        {
            return $"Conectando Dispositivo de {d.Voltaje}V a enchufe de 220V";
        }
    }
}
