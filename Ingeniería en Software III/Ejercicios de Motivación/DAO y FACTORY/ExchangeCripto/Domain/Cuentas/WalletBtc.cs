using System;
using System.Linq;

namespace Domain.Cuentas
{
    /// <summary>Monedero de bitcoin. Solo tiene una dirección para recibir transferencias.</summary>
    public class WalletBtc : Cuenta
    {
        public WalletBtc(string direccion)
        {
            if (string.IsNullOrWhiteSpace(direccion) || direccion.Length < 26 || direccion.Length > 62
                || !direccion.All(char.IsLetterOrDigit))
                throw new ArgumentException("La dirección debe tener entre 26 y 62 caracteres alfanuméricos.", nameof(direccion));

            Direccion = direccion;
        }

        public string Direccion { get; }

        public override Moneda Moneda => Moneda.BTC;
        public override string Identificador => Direccion;
        public override string TipoCuenta => "Wallet BTC";
    }
}
