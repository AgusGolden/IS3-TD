using System;
using System.Globalization;
using System.Text;
using BLL;
using Domain;

namespace UI
{
    internal static class Program
    {
        private static readonly CultureInfo Cultura = new CultureInfo("es-AR");

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var prestamoBll = new PrestamoBLL();
            var cliente = new Cliente("30123456", "Ana Pérez");

            Console.WriteLine("Casos de prueba: monto -> aprobador esperado");
            Console.WriteLine();

            // Un caso por regla, más los bordes de cada rango.
            int fallas = 0;
            fallas += Probar(prestamoBll, cliente, 50000m, "Ejecutivo de cuenta");
            fallas += Probar(prestamoBll, cliente, 100000m, "Ejecutivo de cuenta");
            fallas += Probar(prestamoBll, cliente, 100000.01m, "Líder inmediato");
            fallas += Probar(prestamoBll, cliente, 500000m, "Líder inmediato");
            fallas += Probar(prestamoBll, cliente, 750000m, "Gerente");
            fallas += Probar(prestamoBll, cliente, 1000000m, "Gerente");
            fallas += Probar(prestamoBll, cliente, 2500000m, "Director");

            Console.WriteLine();
            Console.WriteLine("Caso inválido: monto 0");
            try
            {
                prestamoBll.Solicitar(cliente, 0m);
                Console.WriteLine("  ERROR: se esperaba un rechazo.");
                fallas++;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"  OK, rechazado: {ex.Message.Split('\n')[0].Trim()}");
            }

            Console.WriteLine();
            Console.WriteLine(fallas == 0 ? "Todos los casos pasaron." : $"Fallaron {fallas} caso(s).");

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static int Probar(PrestamoBLL bll, Cliente cliente, decimal monto, string esperado)
        {
            Prestamo prestamo = bll.Solicitar(cliente, monto);
            bool ok = prestamo.Aprobado && prestamo.AprobadoPor == esperado;

            Console.WriteLine($"  {(ok ? "OK   " : "ERROR")} {monto.ToString("C2", Cultura),16} -> aprobado por {prestamo.AprobadoPor}");
            return ok ? 0 : 1;
        }
    }
}
