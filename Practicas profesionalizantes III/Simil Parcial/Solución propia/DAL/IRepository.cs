using Domain;

namespace DAL;

public interface IRepository
{
    void GuardarCuenta(Cuenta cuenta);
    Cuenta ObtenerCuenta(string id);
    void RegistrarMovimiento(Movimiento movimiento);
    IReadOnlyList<Movimiento> ObtenerMovimientos(string idCuenta);
}
