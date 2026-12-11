using Services.Lectores;

namespace BLL.Importadores
{
    /// <summary>CONCRETE CREATOR: la billetera virtual exporta bloques clave=valor.</summary>
    public class ImportadorBilleteraPampa : ImportadorExtracto
    {
        public override string Banco => "Billetera Pampa";

        protected override ILectorExtracto CrearLector() => new LectorClaveValor();
    }
}
