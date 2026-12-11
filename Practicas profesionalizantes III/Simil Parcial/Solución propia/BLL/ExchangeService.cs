using DAL;
using Domain;

namespace BLL;

public class ExchangeService
{
    private readonly IRepository _repo;
    public decimal PrecioBtcEnArs { get; }   // cotización: cuántos $ vale 1 BTC

    public ExchangeService(IRepository repo, decimal precioBtcEnArs)
    {
        if (precioBtcEnArs <= 0) throw new ArgumentException("Cotización inválida.");
        _repo = repo;
        PrecioBtcEnArs = precioBtcEnArs;
    }

    public CajaAhorro CrearCajaAhorro(string cbu, string cuit)
    {
        var c = new CajaAhorro(cbu, cuit);
        _repo.GuardarCuenta(c);
        return c;
    }

    public WalletBTC CrearWallet(string direccion)
    {
        var w = new WalletBTC(direccion);
        _repo.GuardarCuenta(w);
        return w;
    }

    public void Depositar(string id, decimal monto)
    {
        var c = _repo.ObtenerCuenta(id);
        c.Depositar(monto);
        Registrar(TipoMovimiento.Deposito, c, monto, "depósito");
    }

    // Transferencia entre cuentas de la misma moneda ($ -> $ o BTC -> BTC).
    public void Transferir(string idOrigen, string idDestino, decimal monto)
    {
        var o = _repo.ObtenerCuenta(idOrigen);
        var d = _repo.ObtenerCuenta(idDestino);
        if (o.Moneda != d.Moneda)
            throw new InvalidOperationException("Solo se transfiere entre cuentas de la misma moneda; use Convertir.");
        o.Extraer(monto);
        d.Depositar(monto);
        Registrar(TipoMovimiento.TransferenciaEnviada, o, monto, $"a {idDestino}");
        Registrar(TipoMovimiento.TransferenciaRecibida, d, monto, $"de {idOrigen}");
    }

    // Conversión entre la caja de ahorro ($) y la wallet (BTC), en ambos sentidos.
    public decimal Convertir(string idOrigen, string idDestino, decimal monto)
    {
        var o = _repo.ObtenerCuenta(idOrigen);
        var d = _repo.ObtenerCuenta(idDestino);
        if (o.Moneda == d.Moneda) throw new InvalidOperationException("La conversión requiere monedas distintas.");
        var recibido = o.Moneda == Moneda.ARS ? monto / PrecioBtcEnArs : monto * PrecioBtcEnArs;
        o.Extraer(monto);
        d.Depositar(recibido);
        Registrar(TipoMovimiento.ConversionEgreso, o, monto, $"hacia {idDestino}");
        Registrar(TipoMovimiento.ConversionIngreso, d, recibido, $"desde {idOrigen}");
        return recibido;
    }

    public IReadOnlyList<Movimiento> Consultar(string id) => _repo.ObtenerMovimientos(id);
    public Cuenta ObtenerCuenta(string id) => _repo.ObtenerCuenta(id);

    private void Registrar(TipoMovimiento tipo, Cuenta c, decimal monto, string detalle) =>
        _repo.RegistrarMovimiento(new Movimiento { Tipo = tipo, IdCuenta = c.Id, Moneda = c.Moneda, Monto = monto, Detalle = detalle });
}
