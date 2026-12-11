using System;

namespace PruebasPatrones.P07_Bridge.Services
{
    public class P07_Bridge_CanalEmail : P07_Bridge_ICanalEnvio
    {
        public void Enviar(string titulo, string cuerpo)
        {
            Console.WriteLine($"[Email] Asunto: {titulo} | Cuerpo: {cuerpo}");
        }
    }
}
