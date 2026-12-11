using System;
using System.Configuration;
using System.Globalization;
using System.Text;
using BLL;
using Services.Cotizacion;
using DAL;
using Domain;
using Domain.Cuentas;
using Domain.Dao;
using Domain.Operaciones;

namespace UI
{
    internal static class Program
    {
        private static readonly CultureInfo Cultura = new CultureInfo("es-AR");

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Raíz de composición: la configuración decide la persistencia y la cotización.
            IDaoFactory factory = DaoFactoryProvider.Crear(ConfigurationManager.AppSettings["Persistencia"]);
            var cotizacion = new CotizacionFijaService(
                decimal.Parse(ConfigurationManager.AppSettings["PrecioBtcEnPesos"], CultureInfo.InvariantCulture));

            var cuentaBll = new CuentaBLL(factory);
            var operacionBll = new OperacionBLL(factory, cotizacion);

            CajaAhorro ca1 = cuentaBll.AbrirCajaAhorro("0110599520000001234561", "20-30123456-7");
            CajaAhorro ca2 = cuentaBll.AbrirCajaAhorro("0170099220000067890125", "27-28987654-3");
            WalletBtc w1 = cuentaBll.AbrirWallet("bc1qxy2kgdygjrsqtzq2n0yrf2493p83kkfjhx0wlh");
            WalletBtc w2 = cuentaBll.AbrirWallet("bc1qar0srrr7xfkvy5l643lydnw9re59gtzzwf5mdq");

            Console.WriteLine($"Cotización: 1 BTC = {Formatear(cotizacion.PrecioBtcEnPesos(), Moneda.ARS)}");

            Titulo("Caja de ahorro en $");
            Ejecutar("Depósito de $ 1.000.000 en CA1", () => operacionBll.Depositar(ca1.Cbu, 1000000m));
            Ejecutar("Transferencia de $ 250.000 de CA1 a CA2", () => operacionBll.Transferir(ca1.Cbu, ca2.Cbu, 250000m));
            Ejecutar("Conversión de $ 500.000 de CA1 a Wallet 1", () => operacionBll.Convertir(ca1.Cbu, w1.Direccion, 500000m));

            Titulo("Wallet BTC");
            Ejecutar("Depósito de 0,01 BTC en Wallet 1", () => operacionBll.Depositar(w1.Direccion, 0.01m));
            Ejecutar("Transferencia de 0,005 BTC de Wallet 1 a Wallet 2", () => operacionBll.Transferir(w1.Direccion, w2.Direccion, 0.005m));
            Ejecutar("Conversión de 0,002 BTC de Wallet 1 a CA1", () => operacionBll.Convertir(w1.Direccion, ca1.Cbu, 0.002m));

            Titulo("Casos que deben rechazarse");
            Ejecutar("Transferir $ de CA2 a una wallet", () => operacionBll.Transferir(ca2.Cbu, w2.Direccion, 1000m));
            Ejecutar("Transferir más de lo que hay en CA2", () => operacionBll.Transferir(ca2.Cbu, ca1.Cbu, 999999m));
            Ejecutar("Depositar BTC con más de 8 decimales", () => operacionBll.Depositar(w2.Direccion, 0.000000001m));

            Titulo("Saldos finales");
            foreach (Cuenta cuenta in cuentaBll.Listar())
                Console.WriteLine($"  {cuenta.TipoCuenta,-17} {Abreviar(cuenta.Identificador),-16} {Formatear(cuenta.Saldo, cuenta.Moneda),22}");

            Titulo("Operaciones consultadas desde la DAL");
            foreach (Cuenta cuenta in new Cuenta[] { ca1, w1 })
            {
                Console.WriteLine($"  {cuenta.TipoCuenta} {Abreviar(cuenta.Identificador)}:");
                foreach (Operacion op in operacionBll.ConsultarOperaciones(cuenta.Identificador))
                    Console.WriteLine($"    {op.Fecha:HH:mm:ss}  {Describir(op)}");
            }

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Ejecutar(string descripcion, Func<Operacion> operacion)
        {
            try
            {
                operacion();
                Console.WriteLine($"  OK        {descripcion}");
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException)
            {
                Console.WriteLine($"  RECHAZADO {descripcion}: {ex.Message.Split('\n')[0].Trim()}");
            }
        }

        private static string Describir(Operacion op)
        {
            switch (op)
            {
                case Deposito d:
                    return $"Depósito       +{Formatear(d.Monto, d.Moneda)}";
                case Transferencia t:
                    return $"Transferencia  {Formatear(t.Monto, t.Moneda)}  {Abreviar(t.CuentaOrigen)} -> {Abreviar(t.CuentaDestino)}";
                case Conversion c:
                    return $"Conversión     {Formatear(c.MontoDebitado, c.MonedaOrigen)} -> {Formatear(c.MontoAcreditado, c.MonedaDestino)}";
                default:
                    return op.Tipo;
            }
        }

        private static string Formatear(decimal monto, Moneda moneda)
            => moneda == Moneda.ARS
                ? monto.ToString("C2", Cultura)
                : monto.ToString("0.00000000", Cultura) + " BTC";

        private static string Abreviar(string identificador)
            => identificador.Length <= 14 ? identificador : identificador.Substring(0, 6) + "…" + identificador.Substring(identificador.Length - 6);

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine($"> {texto}");
        }
    }
}
