using DOMAIN;
using System;

namespace BLL.FactoryMethod
{
    // Selecciona el creador concreto a partir del enum.
    // La construccion del boleto sigue delegandose a Factory Method.
    public static class CreadorBoletoFactory
    {
        public static CreadorBoleto Crear(TipoBoleto tipo)
        {
            switch (tipo)
            {
                case TipoBoleto.Turista:
                    return new CreadorBoletoTurista();

                case TipoBoleto.Ejecutivo:
                    return new CreadorBoletoEjecutivo();

                default:
                    throw new ArgumentOutOfRangeException("tipo", "Debe seleccionar Turista o Ejecutivo.");
            }
        }
    }
}
