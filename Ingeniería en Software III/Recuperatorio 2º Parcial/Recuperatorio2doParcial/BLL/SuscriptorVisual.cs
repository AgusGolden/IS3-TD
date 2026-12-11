using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class SuscriptorVisual : ISuscriptor
    {
        public void Notificar(bool conectado, int carga, int tiempoCarga, int tiempoUso)
        {
            Console.WriteLine("----- Estado de la batería -----");
            Console.WriteLine($"Conectado a corriente: {(conectado ? "Sí" : "No")}");
            Console.WriteLine($"Carga: {carga}%");

            if (conectado && carga < 100)
                Console.WriteLine($"Minutos restantes para carga completa: {tiempoCarga}");
            else if (!conectado && carga > 0)
                Console.WriteLine($"Minutos estimados de uso restante: {tiempoUso}");

            Console.WriteLine("--------------------------------\n");
        }
    }
}
