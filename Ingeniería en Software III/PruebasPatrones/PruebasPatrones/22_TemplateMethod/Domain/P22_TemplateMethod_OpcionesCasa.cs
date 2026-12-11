using System;

namespace PruebasPatrones.P22_TemplateMethod.Domain
{
    [Flags]
    public enum P22_TemplateMethod_OpcionesCasa
    {
        Ninguna = 0,
        Sotano = 1,
        SegundoPiso = 2,
        Pintura = 4,
        Completa = Sotano | SegundoPiso | Pintura
    }
}
