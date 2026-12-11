using System;

namespace Domain
{
    /// <summary>
    /// Pasos que una casa puede llevar o no. Es [Flags], así que se combinan:
    /// PasosOpcionales.Sotano | PasosOpcionales.Pintura.
    /// </summary>
    [Flags]
    public enum PasosOpcionales
    {
        Ninguno = 0,
        Sotano = 1,
        SegundoPiso = 2,
        Pintura = 4,
        Todos = Sotano | SegundoPiso | Pintura
    }
}
