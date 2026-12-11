using Domain;

namespace BLL.Comandos
{
    public class ChorroDirectoComando : ChorroComando
    {
        public ChorroDirectoComando(ISistemaContraIncendios sistema) : base(sistema)
        {
        }

        public override string Descripcion => "Chorro directo";

        protected override void Lanzar() => Sistema.LanzarChorroDirecto();
    }
}
