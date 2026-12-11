using System;

namespace PruebasPatrones.P06_Adapter.Services
{
    // Adapter: traduce nuestra interfaz a la de la API externa
    public class P06_Adapter_PagoExternoAdapter : P06_Adapter_IPasarelaPago
    {
        private readonly P06_Adapter_ApiPagoExterno _apiExterna;
    
        public P06_Adapter_PagoExternoAdapter(P06_Adapter_ApiPagoExterno apiExterna)
        {
            _apiExterna = apiExterna ?? throw new ArgumentNullException(nameof(apiExterna));
        }
    
        public bool Pagar(string cliente, decimal montoArs)
        {
            if (string.IsNullOrWhiteSpace(cliente)) throw new ArgumentException("El cliente es obligatorio.", nameof(cliente));
            if (montoArs <= 0) throw new ArgumentOutOfRangeException(nameof(montoArs), "El monto debe ser positivo.");
            long centavos = checked((long)decimal.Round(montoArs * 100m, 0, MidpointRounding.AwayFromZero));
            string respuesta = _apiExterna.EjecutarTransaccionEnCentavos(centavos, cliente);
            return respuesta == "OK_200";
        }
    }
}
