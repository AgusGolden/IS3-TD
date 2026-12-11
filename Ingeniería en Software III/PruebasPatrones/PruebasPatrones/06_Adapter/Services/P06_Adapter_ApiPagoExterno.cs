using System;

namespace PruebasPatrones.P06_Adapter.Services
{
    // Adaptee: librería externa/legacy con nombres y parámetros incompatibles
    public class P06_Adapter_ApiPagoExterno
    {
        public string EjecutarTransaccionEnCentavos(long montoCentavos, string titular)
        {
            Console.WriteLine($"[API Externa] Cobrando {montoCentavos} centavos a '{titular}'...");
            return "OK_200";
        }
    }
}
