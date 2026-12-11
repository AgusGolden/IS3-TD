using Domain;

namespace DAL;

public class MemoryRepository : IRepository
{
    private readonly Dictionary<string, Cuenta> _cuentas = new();
    private readonly List<Movimiento> _movimientos = new();

    public void GuardarCuenta(Cuenta cuenta) => _cuentas[cuenta.Id] = cuenta;

    public Cuenta ObtenerCuenta(string id) =>
        _cuentas.TryGetValue(id, out var c) ? c : throw new KeyNotFoundException($"No existe la cuenta {id}.");

    public void RegistrarMovimiento(Movimiento m) => _movimientos.Add(m);

    public IReadOnlyList<Movimiento> ObtenerMovimientos(string idCuenta) =>
        _movimientos.Where(m => m.IdCuenta == idCuenta).ToList();
}
