namespace Services.Externos
{
    /// <summary>Simula la respuesta del banco emisor de la tarjeta, igual para todos los proveedores.</summary>
    internal static class SimuladorEmisor
    {
        public static string Evaluar(string tokenTarjeta)
        {
            switch (tokenTarjeta)
            {
                case "tok_sin_fondos": return "insufficient_funds";
                case "tok_vencida": return "expired_card";
                case null:
                case "":
                    return "invalid_card";
                default:
                    return tokenTarjeta.StartsWith("tok_") ? null : "invalid_card";
            }
        }
    }
}
