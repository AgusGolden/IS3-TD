using System.Globalization;
using Services.Lectores;

namespace BLL.Importadores
{
    /// <summary>CONCRETE CREATOR: Banco del Sur manda CSV con ';', fechas dd/MM/yyyy y coma decimal.</summary>
    public class ImportadorBancoDelSur : ImportadorExtracto
    {
        public override string Banco => "Banco del Sur";

        protected override ILectorExtracto CrearLector()
            => new LectorCsv(';', "dd/MM/yyyy", new CultureInfo("es-AR"), tieneEncabezado: true);
    }
}
