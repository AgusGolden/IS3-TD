using PruebasPatrones.P01_Singleton.Services;

namespace PruebasPatrones.P01_Singleton.BLL
{
    public class P01_Singleton_FacturacionBLL
    {
        public decimal CalcularTotalConIva(decimal montoNeto)
        {
            // La BLL no crea la configuración; lee el valor desde el Singleton compartido.
            decimal iva = P01_Singleton_ConfiguracionSistema.Instancia.PorcentajeIva;
            return montoNeto + (montoNeto * (iva / 100m));
        }
    }
}
