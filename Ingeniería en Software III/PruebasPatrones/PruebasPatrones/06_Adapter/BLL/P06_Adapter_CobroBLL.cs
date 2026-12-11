using System;
using PruebasPatrones.P06_Adapter.Services;

namespace PruebasPatrones.P06_Adapter.BLL
{
    public class P06_Adapter_CobroBLL
    {
        private readonly P06_Adapter_IPasarelaPago _pasarela;
    
        public P06_Adapter_CobroBLL(P06_Adapter_IPasarelaPago pasarela)
        {
            _pasarela = pasarela ?? throw new ArgumentNullException(nameof(pasarela));
        }
    
        public string CobrarServicio(string cliente, decimal monto)
        {
            bool ok = _pasarela.Pagar(cliente, monto);
            return ok ? "[BLL] Cobro confirmado." : "[BLL] Error en el cobro.";
        }
    }
}
