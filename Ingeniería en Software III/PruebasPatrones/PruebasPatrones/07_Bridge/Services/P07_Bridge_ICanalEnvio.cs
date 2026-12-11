using System;

namespace PruebasPatrones.P07_Bridge.Services
{
    // Implementor: define el canal de envío (dimensión 2)
    public interface P07_Bridge_ICanalEnvio
    {
        void Enviar(string titulo, string cuerpo);
    }
}
