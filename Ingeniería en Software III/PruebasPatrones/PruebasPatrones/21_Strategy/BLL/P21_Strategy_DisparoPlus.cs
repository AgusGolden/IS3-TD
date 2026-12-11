using System;
using PruebasPatrones.P21_Strategy.Domain;

namespace PruebasPatrones.P21_Strategy.BLL
{
    public class P21_Strategy_DisparoPlus : P21_Strategy_IEstrategiaDisparo
    {
        public string Disparar(int frecuencia, int timbre)
        {
            return "[Abono Plus] Comunicando telefónicamente con la central de alarmas.";
        }
    }
}
