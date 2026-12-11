using Domain;

namespace BLL.Comandos
{
    public class ChorroAtaqueComando : ChorroComando
    {
        public ChorroAtaqueComando(ISistemaContraIncendios sistema) : base(sistema)
        {
        }

        public override string Descripcion => "Chorro de ataque";

        protected override void Lanzar() => Sistema.LanzarChorroAtaque();
    }
}
