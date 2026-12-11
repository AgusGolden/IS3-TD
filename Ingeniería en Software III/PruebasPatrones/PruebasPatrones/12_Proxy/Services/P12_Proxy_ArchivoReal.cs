using System;
using System.Collections.Generic;

namespace PruebasPatrones.P12_Proxy.Services
{
    // RealSubject: hace el trabajo real sin saber nada de permisos
    public class P12_Proxy_ArchivoReal : P12_Proxy_IArchivo
    {
        public void Leer(string ruta)
        {
            Console.WriteLine($"[ArchivoReal] Leyendo contenido de '{ruta}'.");
        }
    
        public void Escribir(string ruta, string contenido)
        {
            Console.WriteLine($"[ArchivoReal] Escribiendo '{contenido}' en '{ruta}'.");
        }
    
        public void Eliminar(string ruta)
        {
            Console.WriteLine($"[ArchivoReal] Eliminando '{ruta}'.");
        }
    }
}
