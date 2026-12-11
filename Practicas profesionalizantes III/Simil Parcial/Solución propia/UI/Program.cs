using BLL;
using DAL;
using Domain;

var svc = new ExchangeService(RepositoryFactory.Crear(TipoRepositorio.Memory), precioBtcEnArs: 100_000_000m);
int fallas = 0;
void Probar(string nombre, Action accion, Func<bool> verifica)
{
    try { accion(); }
    catch (Exception ex) { Console.WriteLine($"  excepción: {ex.Message}"); }
    var ok = verifica();
    if (!ok) fallas++;
    Console.WriteLine($"[{(ok ? "OK" : "FALLA")}] {nombre}");
}

svc.CrearCajaAhorro("CBU-1", "20-11111111-1");
svc.CrearCajaAhorro("CBU-2", "20-22222222-2");
svc.CrearWallet("BTC-A");
svc.CrearWallet("BTC-B");

Probar("Depósito en $", () => svc.Depositar("CBU-1", 500_000m), () => svc.ObtenerCuenta("CBU-1").Saldo == 500_000m);
Probar("Transferencia $ -> otra cuenta $", () => svc.Transferir("CBU-1", "CBU-2", 100_000m),
    () => svc.ObtenerCuenta("CBU-1").Saldo == 400_000m && svc.ObtenerCuenta("CBU-2").Saldo == 100_000m);
Probar("Conversión $ -> BTC", () => svc.Convertir("CBU-1", "BTC-A", 200_000m),
    () => svc.ObtenerCuenta("CBU-1").Saldo == 200_000m && svc.ObtenerCuenta("BTC-A").Saldo == 0.002m);
Probar("Depósito en BTC", () => svc.Depositar("BTC-A", 0.001m), () => svc.ObtenerCuenta("BTC-A").Saldo == 0.003m);
Probar("Transferencia BTC -> otra wallet", () => svc.Transferir("BTC-A", "BTC-B", 0.001m),
    () => svc.ObtenerCuenta("BTC-A").Saldo == 0.002m && svc.ObtenerCuenta("BTC-B").Saldo == 0.001m);
Probar("Conversión BTC -> $", () => svc.Convertir("BTC-A", "CBU-2", 0.002m),
    () => svc.ObtenerCuenta("BTC-A").Saldo == 0m && svc.ObtenerCuenta("CBU-2").Saldo == 300_000m);
Probar("Saldo insuficiente es rechazado", () => svc.Transferir("CBU-1", "CBU-2", 9_999_999m),
    () => svc.ObtenerCuenta("CBU-1").Saldo == 200_000m);
Probar("Transferir entre monedas distintas es rechazado", () => svc.Transferir("CBU-1", "BTC-A", 1m),
    () => svc.ObtenerCuenta("BTC-A").Saldo == 0m);

Console.WriteLine("\nHistorial de CBU-2:");
foreach (var m in svc.Consultar("CBU-2")) Console.WriteLine("  " + m);
Console.WriteLine(fallas == 0 ? "\nTodas las pruebas OK" : $"\n{fallas} prueba(s) con falla");
