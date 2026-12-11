using System;
using Domain;

namespace BLL.Participantes
{
    /// <summary>
    /// CONCRETE COLLEAGUE que REACCIONA a los avisos del mediador: cuando lo superan, vuelve a
    /// ofertar el mínimo, hasta su tope. No sabe quién lo superó: solo le pregunta a la sala.
    /// </summary>
    public class PostorAutomatico : Participante
    {
        public PostorAutomatico(string nombre, decimal tope) : base(nombre)
        {
            if (tope <= 0) throw new ArgumentException("El tope debe ser positivo.");
            Tope = tope;
        }

        public decimal Tope { get; }
        public override bool PuedeOfertar => true;

        public void Empezar(DateTime ahora) => OfertarMinimo(ahora);

        protected override void Reaccionar(TipoAviso tipo, DateTime ahora)
        {
            if (tipo == TipoAviso.Superado)
                OfertarMinimo(ahora);
        }

        private void OfertarMinimo(DateTime ahora)
        {
            decimal minimo = Sala.MinimoSiguiente;
            if (minimo <= Tope)
                Sala.Ofertar(this, minimo, ahora);
            else
                Recibir(TipoAviso.Rechazada, $"no contraoferto: el mínimo supera mi tope", ahora);
        }
    }
}
