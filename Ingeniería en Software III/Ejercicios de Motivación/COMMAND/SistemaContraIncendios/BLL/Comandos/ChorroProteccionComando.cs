using Domain;

namespace BLL.Comandos
{
    public class ChorroProteccionComando : ChorroComando
    {
        public ChorroProteccionComando(ISistemaContraIncendios sistema) : base(sistema)
        {
        }

        public override string Descripcion => "Chorro de protección";

        protected override void Lanzar() => Sistema.LanzarChorroProteccion();
    }
}
