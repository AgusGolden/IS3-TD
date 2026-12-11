using System;
using System.Collections.Generic;

namespace PruebasPatrones.P12_Proxy.Services
{
    // Subject
    public interface P12_Proxy_IArchivo
    {
        void Leer(string ruta);
        void Escribir(string ruta, string contenido);
        void Eliminar(string ruta);
    }
}
