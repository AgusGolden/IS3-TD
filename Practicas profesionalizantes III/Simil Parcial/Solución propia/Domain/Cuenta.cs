namespace Domain;

// Clase base: toda cuenta tiene identificador y saldo en su unidad de medida.
public abstract class Cuenta
{
    protected Cuenta(string id) { Id = id; }
    public string Id { get; }
    public decimal Saldo { get; protected set; }
    public abstract Moneda Moneda { get; }

    public void Depositar(decimal monto)
    {
        if (monto <= 0) throw new ArgumentException("El monto debe ser mayor a 0.");
        Saldo += monto;
    }

    public void Extraer(decimal monto)
    {
        if (monto <= 0) throw new ArgumentException("El monto debe ser mayor a 0.");
        if (monto > Saldo) throw new InvalidOperationException($"Saldo insuficiente en {Id}: {Saldo} {Moneda}.");
        Saldo -= monto;
    }
}

// Caja de ahorro en $: identificada por CBU y asociada a un CUIT.
public class CajaAhorro : Cuenta
{
    public CajaAhorro(string cbu, string cuit) : base(cbu) { CBU = cbu; CUIT = cuit; }
    public string CBU { get; }
    public string CUIT { get; }
    public override Moneda Moneda => Moneda.ARS;
}

// Monedero de bitcoin: solo tiene una dirección para recibir transferencias de terceros.
public class WalletBTC : Cuenta
{
    public WalletBTC(string direccion) : base(direccion) { Direccion = direccion; }
    public string Direccion { get; }
    public override Moneda Moneda => Moneda.BTC;
}
