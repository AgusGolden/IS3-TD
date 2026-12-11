using System;

namespace Domain.Operaciones
{
    /// <summary>Cambio entre monedas: se debita en una cuenta y se acredita el equivalente en otra.</summary>
    public class Conversion : Operacion
    {
        public Conversion(DateTime fecha,
                          string cuentaOrigen, decimal montoDebitado, Moneda monedaOrigen,
                          string cuentaDestino, decimal montoAcreditado, Moneda monedaDestino,
                          decimal precioBtcEnPesos)
            : base(fecha)
        {
            CuentaOrigen = cuentaOrigen ?? throw new ArgumentNullException(nameof(cuentaOrigen));
            CuentaDestino = cuentaDestino ?? throw new ArgumentNullException(nameof(cuentaDestino));
            MontoDebitado = montoDebitado;
            MonedaOrigen = monedaOrigen;
            MontoAcreditado = montoAcreditado;
            MonedaDestino = monedaDestino;
            PrecioBtcEnPesos = precioBtcEnPesos;
        }

        public string CuentaOrigen { get; }
        public decimal MontoDebitado { get; }
        public Moneda MonedaOrigen { get; }
        public string CuentaDestino { get; }
        public decimal MontoAcreditado { get; }
        public Moneda MonedaDestino { get; }

        /// <summary>Cotización usada, guardada para poder auditar la operación después.</summary>
        public decimal PrecioBtcEnPesos { get; }

        public override string Tipo => "Conversión";

        public override bool Involucra(string identificadorCuenta)
            => CuentaOrigen == identificadorCuenta || CuentaDestino == identificadorCuenta;
    }
}
