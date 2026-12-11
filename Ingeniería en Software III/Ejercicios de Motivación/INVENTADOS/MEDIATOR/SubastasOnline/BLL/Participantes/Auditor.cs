using Domain;

namespace BLL.Participantes
{
    /// <summary>CONCRETE COLLEAGUE que no oferta: el mediador le informa todo lo que pasa en la sala.</summary>
    public class Auditor : Participante
    {
        public Auditor(string nombre) : base(nombre) { }

        public override bool PuedeOfertar => false;
    }
}
