using System;

namespace Domain
{
    /// <summary>
    /// MEDIATOR: los participantes solo hablan con la sala, nunca entre ellos.
    /// </summary>
    public interface IMediadorSubasta
    {
        void Ofertar(Participante postor, decimal monto, DateTime ahora);
        decimal MinimoSiguiente { get; }
        string Lider { get; }
    }
}
