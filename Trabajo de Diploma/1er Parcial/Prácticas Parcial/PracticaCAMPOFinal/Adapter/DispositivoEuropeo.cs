using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class DispositivoEuropeo : Dispositivo
    {
        //Al dispositivo europeo se le sobreescribe el voltaje
        public override int Voltaje { get; set; } = 220;
    }
}
