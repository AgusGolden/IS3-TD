using System;
using BLL.Estrategias;
using Domain;

namespace BLL
{
    /// <summary>
    /// Traduce el abono contratado a su estrategia. Es el único lugar
    /// que conoce las clases concretas; agregar un abono nuevo es tocar acá y crear la clase.
    /// </summary>
    public static class EstrategiaDisparoFactory
    {
        public static IEstrategiaDisparo Crear(Abono abono)
        {
            switch (abono)
            {
                case Abono.Basico: return new DisparoBocina();
                case Abono.Plus: return new DisparoLlamadaCentral();
                case Abono.Lujo: return new DisparoCamara();
                default: throw new ArgumentOutOfRangeException(nameof(abono), abono, "Abono no soportado.");
            }
        }
    }
}
