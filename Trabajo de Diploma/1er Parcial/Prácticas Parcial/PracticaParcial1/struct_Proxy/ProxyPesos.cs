using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_Proxy
{
    internal class ProxyPesos : ISujeto
    {
        private Banco banco;

        public void Peticion(int opcion)
        {
            if(banco == null)
            {
                Console.WriteLine("Activando conexión a banco...");
                banco = new Banco();
            }
            if(opcion == 1)
            {
                Console.WriteLine(banco.ConsultarSaldo() * 1300 + " pesos");
            }
            if(opcion == 2)
            {
                Console.WriteLine(banco.ConsultarPrevisionDeSaldo() * 1300 + " pesos");
            }
        }
    }
}
