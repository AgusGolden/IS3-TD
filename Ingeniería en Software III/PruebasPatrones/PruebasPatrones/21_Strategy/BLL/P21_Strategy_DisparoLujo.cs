using System;
using PruebasPatrones.P21_Strategy.Domain;

namespace PruebasPatrones.P21_Strategy.BLL
{
    public class P21_Strategy_DisparoLujo : P21_Strategy_IEstrategiaDisparo
    {
        public string Disparar(int frecuencia, int timbre)
        {
            return "[Abono Lujo] Activando transmisión de cámara en vivo en el sitio censado.";
        }
    }
}
