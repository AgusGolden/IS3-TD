using System;

namespace PruebasPatrones.P06_Adapter.Services
{
    // Target: la interfaz estándar que usa nuestro sistema
    public interface P06_Adapter_IPasarelaPago
    {
        bool Pagar(string cliente, decimal montoArs);
    }
}
