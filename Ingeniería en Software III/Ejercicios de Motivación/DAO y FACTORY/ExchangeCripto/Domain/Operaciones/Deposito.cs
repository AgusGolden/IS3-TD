using System;

namespace Domain.Operaciones
{
    public class Deposito : Operacion
    {
        public Deposito(DateTime fecha, string cuentaDestino, decimal monto, Moneda moneda) : base(fecha)
        {
            CuentaDestino = cuentaDestino ?? throw new ArgumentNullException(nameof(cuentaDestino));
            Monto = monto;
            Moneda = moneda;
        }

        public string CuentaDestino { get; }
        public decimal Monto { get; }
        public Moneda Moneda { get; }

        public override string Tipo => "Depósito";

        public override bool Involucra(string identificadorCuenta) => CuentaDestino == identificadorCuenta;
    }
}
