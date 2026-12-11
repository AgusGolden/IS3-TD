using Services.Lectores;

namespace BLL.Importadores
{
    /// <summary>CONCRETE CREATOR: Banco Andino exporta desde un mainframe, con registros de ancho fijo.</summary>
    public class ImportadorBancoAndino : ImportadorExtracto
    {
        public override string Banco => "Banco Andino";

        protected override ILectorExtracto CrearLector() => new LectorAnchoFijo();
    }
}
