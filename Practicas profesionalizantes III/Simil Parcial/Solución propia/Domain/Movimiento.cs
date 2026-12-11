namespace Domain;

public class Movimiento
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime Fecha { get; } = DateTime.Now;
    public TipoMovimiento Tipo { get; init; }
    public string IdCuenta { get; init; }
    public Moneda Moneda { get; init; }
    public decimal Monto { get; init; }
    public string Detalle { get; init; }
    public override string ToString() => $"{Fecha:HH:mm:ss} {Tipo,-22} {Monto,14:0.########} {Moneda} ({Detalle})";
}
