using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Se crea un enchufe EUROPEO, el cual solo acepta dispositivos EUROPEOS
            EnchufeEuropeo enchufeEuropeo = new EnchufeEuropeo();

            //Se crea un dispositivo EUROPEO
            DispositivoEuropeo dispositivoEuropeo = new DispositivoEuropeo();

            //Al enchufe se le conecta el dispositivo
            Console.WriteLine(enchufeEuropeo.Enchufar(dispositivoEuropeo));

            //Se crea un adaptador, con un dispositivo americano adentro
            AdaptadorUSA_EU A = new AdaptadorUSA_EU();

            //Al enchufe se le conecta el adaptador, que tiene el dispositivo americano
            Console.WriteLine(enchufeEuropeo.Enchufar(A));

            Console.ReadKey();

        }
    }
}
