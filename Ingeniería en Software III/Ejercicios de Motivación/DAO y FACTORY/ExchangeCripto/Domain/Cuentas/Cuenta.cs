using System;

namespace Domain.Cuentas
{
    /// <summary>
    /// Base de las cuentas del exchange. Protege el saldo: solo cambia con
    /// Acreditar/Debitar, que validan el monto según la precisión de la moneda.
    /// </summary>
    public abstract class Cuenta
    {
        protected Cuenta()
        {
            Id = Guid.NewGuid();
        }

        public Guid Id { get; }
        public decimal Saldo { get; private set; }

        public abstract Moneda Moneda { get; }

        /// <summary>Lo que identifica a la cuenta hacia afuera: CBU o dirección.</summary>
        public abstract string Identificador { get; }

        public abstract string TipoCuenta { get; }

        public void Acreditar(decimal monto)
        {
            ValidarMonto(monto);
            Saldo += monto;
        }

        public void Debitar(decimal monto)
        {
            ValidarMonto(monto);
            if (monto > Saldo)
                throw new InvalidOperationException($"Saldo insuficiente en {Identificador}: tiene {Saldo} {Moneda} y se piden {monto} {Moneda}.");
            Saldo -= monto;
        }

        private void ValidarMonto(decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentOutOfRangeException(nameof(monto), "El monto debe ser mayor a 0.");
            if (Moneda.Truncar(monto) != monto)
                throw new ArgumentException($"{Moneda} admite hasta {Moneda.Decimales()} decimales.", nameof(monto));
        }
    }
}
