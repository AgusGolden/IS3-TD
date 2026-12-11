namespace Domain.Bienes
{
    public enum Moneda
    {
        ARS,
        USD
    }

    public class CuentaBancaria : Bien
    {
        public CuentaBancaria(string descripcion, string banco, Moneda moneda, decimal saldo, bool enElPais) : base(descripcion)
        {
            Banco = banco;
            Moneda = moneda;
            Saldo = saldo;
            EnElPais = enElPais;
        }

        public string Banco { get; }
        public Moneda Moneda { get; }
        public decimal Saldo { get; }
        public bool EnElPais { get; }

        public override void Aceptar(IVisitanteBien visitante) => visitante.Visitar(this);
    }
}
