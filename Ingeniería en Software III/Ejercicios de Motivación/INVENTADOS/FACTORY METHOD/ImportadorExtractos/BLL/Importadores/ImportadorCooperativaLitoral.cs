using System.Globalization;
using Services.Lectores;

namespace BLL.Importadores
{
    /// <summary>
    /// CONCRETE CREATOR agregado "después": la cooperativa usa CSV, pero con ',' como separador,
    /// fechas yyyy-MM-dd, punto decimal y sin encabezado.
    /// Para sumarla bastó esta clase: el Creator y los demás bancos no se tocaron.
    /// </summary>
    public class ImportadorCooperativaLitoral : ImportadorExtracto
    {
        public override string Banco => "Cooperativa Litoral";

        protected override ILectorExtracto CrearLector()
            => new LectorCsv(',', "yyyy-MM-dd", CultureInfo.InvariantCulture, tieneEncabezado: false);
    }
}
