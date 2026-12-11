using System;

namespace Domain
{
    /// <summary>
    /// Una venta registrada. Congela los importes al momento de vender,
    /// así un cambio posterior en las reglas no altera ventas ya hechas.
    /// </summary>
    public class Venta
    {
        public Venta(Inmueble inmueble, DateTime fecha)
        {
            Inmueble = inmueble ?? throw new ArgumentNullException(nameof(inmueble));
            Fecha = fecha;
            Impuesto = inmueble.CalcularImpuesto();
            Boleto = inmueble.CalcularBoleto();
            CostoTotal = inmueble.CalcularCostoTotal();
        }

        public Inmueble Inmueble { get; }
        public DateTime Fecha { get; }
        public decimal Impuesto { get; }
        public decimal Boleto { get; }
        public decimal CostoTotal { get; }
    }
}
