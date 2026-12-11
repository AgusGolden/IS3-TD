using System;

namespace Domain
{
    /// <summary>Un movimiento bancario ya normalizado: el mismo formato venga del banco que venga.</summary>
    public class Movimiento
    {
        public Movimiento(string banco, DateTime fecha, string descripcion, decimal importe, string referencia)
        {
            if (string.IsNullOrWhiteSpace(referencia))
                throw new ArgumentException("El movimiento no tiene referencia.");
            if (importe == 0)
                throw new ArgumentException("El importe no puede ser cero.");

            Banco = banco;
            Fecha = fecha.Date;
            Descripcion = (descripcion ?? string.Empty).Trim();
            Importe = importe;
            Referencia = referencia.Trim();
        }

        public string Banco { get; }
        public DateTime Fecha { get; }
        public string Descripcion { get; }
        public decimal Importe { get; }          // positivo = crédito, negativo = débito
        public string Referencia { get; }

        public bool EsCredito => Importe > 0;
    }
}
