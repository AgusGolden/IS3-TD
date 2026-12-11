using System;

namespace Services.Parser
{
    public class ErrorSintaxis : Exception
    {
        public ErrorSintaxis(string mensaje, int posicion) : base($"{mensaje} (posición {posicion + 1})")
        {
            Posicion = posicion;
        }

        public int Posicion { get; }
    }
}
