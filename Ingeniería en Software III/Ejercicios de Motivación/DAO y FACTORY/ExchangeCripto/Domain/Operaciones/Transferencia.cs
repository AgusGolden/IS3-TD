using System;

namespace Domain.Operaciones
{
    public class Transferencia : Operacion
    {
        public Transferencia(DateTime fecha, string cuentaOrigen, string cuentaDestino, decimal monto, Moneda moneda)
            : base(fecha)
        {
            CuentaOrigen = cuentaOrigen ?? throw new ArgumentNullException(nameof(cuentaOrigen));
            CuentaDestino = cuentaDestino ?? throw new ArgumentNullException(nameof(cuentaDestino));
            Monto = monto;
            Moneda = moneda;
        }

        public string CuentaOrigen { get; }
        public string CuentaDestino { get; }
        public decimal Monto { get; }
        public Moneda Moneda { get; }

        public override string Tipo => "Transferencia";

        public override bool Involucra(string identificadorCuenta)
            => CuentaOrigen == identificadorCuenta || CuentaDestino == identificadorCuenta;
    }
}
