using System;

namespace Domain
{
    public class SolicitudCobro
    {
        public SolicitudCobro(string cliente, decimal importe, int cuotas, string tokenTarjeta)
        {
            if (string.IsNullOrWhiteSpace(cliente)) throw new ArgumentException("El cliente es obligatorio.");
            if (importe <= 0) throw new ArgumentException("El importe debe ser positivo.");
            if (decimal.Round(importe, 2) != importe) throw new ArgumentException("El importe admite hasta 2 decimales.");
            if (cuotas < 1 || cuotas > 24) throw new ArgumentException("Las cuotas van de 1 a 24.");
            if (string.IsNullOrWhiteSpace(tokenTarjeta)) throw new ArgumentException("Falta la tarjeta.");

            Cliente = cliente;
            Importe = importe;
            Cuotas = cuotas;
            TokenTarjeta = tokenTarjeta;
        }

        public string Cliente { get; }
        public decimal Importe { get; }
        public int Cuotas { get; }
        public string TokenTarjeta { get; }
    }
}
