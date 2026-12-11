using System;

namespace PruebasPatrones.P10_Facade.Services
{
    // Subsistema 3: logística
    public class P10_Facade_EnvioService
    {
        private int _ultimoTracking = 9940;

        public string ProgramarDespacho(string direccion)
        {
            _ultimoTracking++;
            Console.WriteLine($"[Subsistema Envío] Despacho programado hacia '{direccion}'.");
            return "TRACK-" + _ultimoTracking;
        }
    }
}
