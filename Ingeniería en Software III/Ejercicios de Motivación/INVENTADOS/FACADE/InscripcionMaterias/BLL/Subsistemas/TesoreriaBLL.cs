using DAL;

namespace BLL.Subsistemas
{
    /// <summary>Subsistema: deuda. Se tolera hasta una cuota impaga.</summary>
    public class TesoreriaBLL
    {
        public const int MaximoCuotasImpagas = 1;
        private readonly CuotaDAL _dal = new CuotaDAL();

        public string ValidarDeuda(int legajo)
        {
            int impagas = _dal.CuotasImpagas(legajo);
            return impagas > MaximoCuotasImpagas
                ? $"tiene {impagas} cuotas impagas (se tolera hasta {MaximoCuotasImpagas})"
                : null;
        }
    }
}
