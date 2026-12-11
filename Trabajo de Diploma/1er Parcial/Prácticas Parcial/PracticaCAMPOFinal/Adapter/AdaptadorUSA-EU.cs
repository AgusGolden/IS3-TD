using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class AdaptadorUSA_EU : Dispositivo
    {
        //Al crear el adaptador, se le genera un DispositivoAmericano, y las acciones esperadas
        //por el dipositivo americano son generadas en el adaptador, en este caso, el llamado a Voltaje
        public AdaptadorUSA_EU()
        {
            a = new DispositivoAmericano();
            Voltaje = a.Voltaje;    
        }

        public DispositivoAmericano a;

        public override int Voltaje { get; set; }
    }
}
