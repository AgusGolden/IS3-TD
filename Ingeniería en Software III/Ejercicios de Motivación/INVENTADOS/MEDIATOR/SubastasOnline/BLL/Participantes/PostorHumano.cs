using System;
using Domain;

namespace BLL.Participantes
{
    /// <summary>CONCRETE COLLEAGUE: oferta cuando la persona decide; solo guarda los avisos.</summary>
    public class PostorHumano : Participante
    {
        public PostorHumano(string nombre) : base(nombre) { }

        public override bool PuedeOfertar => true;

        public void Ofertar(decimal monto, DateTime ahora)
        {
            if (Sala == null) throw new InvalidOperationException($"{Nombre} no está en ninguna sala.");
            Sala.Ofertar(this, monto, ahora);
        }
    }
}
