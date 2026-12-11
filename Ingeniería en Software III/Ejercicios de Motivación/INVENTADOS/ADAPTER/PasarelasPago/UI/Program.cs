using System;
using System.Globalization;
using System.Linq;
using System.Text;
using BLL;
using Domain;
using Services.Externos;
using Services.Pagos;

namespace UI
{
    internal static class Program
    {
        private static readonly CultureInfo Ar = new CultureInfo("es-AR");

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Raíz de composición: acá (y solo acá) se conocen los SDKs concretos y sus adapters.
            var normal = new CobroBLL(new IPasarelaPago[]
            {
                new PagosYaAdapter(new PagosYaClient()),
                new CuyoPayAdapter(new CuyoPayLegacy("COM-4471"), "COM-4471"),
                new BancoSurAdapter()
            });
            var pagosYaCaido = new CobroBLL(new IPasarelaPago[]
            {
                new PagosYaAdapter(new PagosYaClient(online: false)),
                new CuyoPayAdapter(new CuyoPayLegacy("COM-4471"), "COM-4471"),
                new BancoSurAdapter()
            });
            var todoCaido = new CobroBLL(new IPasarelaPago[]
            {
                new PagosYaAdapter(new PagosYaClient(online: false)),
                new CuyoPayAdapter(new CuyoPayLegacy("COM-4471", online: false), "COM-4471"),
                new BancoSurAdapter(online: false)
            });

            Titulo("Cobros");
            Cobrar("Compra simple, 1 cuota", normal, "Lucía", 15000m, 1, "tok_visa_ok");
            Cobrar("12 cuotas: PagosYa las admite", normal, "Marcos", 240000.50m, 12, "tok_master_ok");
            Cobrar("18 cuotas: solo BancoSur llega", normal, "Sofía", 900000m, 18, "tok_visa_ok");
            Cobrar("PagosYa caído: pasa a CuyoPay", pagosYaCaido, "Tomás", 33333.33m, 3, "tok_visa_ok");
            Cobrar("PagosYa caído y 9 cuotas: CuyoPay no las admite, va a BancoSur", pagosYaCaido, "Elena", 120000m, 9, "tok_master_ok");
            Cobrar("Sin fondos: se rechaza y NO se reintenta", normal, "Diego", 50000m, 1, "tok_sin_fondos");
            Cobrar("Tarjeta vencida con PagosYa caído (rechaza CuyoPay)", pagosYaCaido, "Julia", 8000m, 1, "tok_vencida");
            Cobrar("Todas las pasarelas caídas", todoCaido, "Pablo", 10000m, 1, "tok_visa_ok");
            Cobrar("24 cuotas: ninguna pasarela las admite", normal, "Ana", 500000m, 24, "tok_visa_ok");
            Cobrar("Importe con 3 decimales", normal, "Ana", 10.555m, 1, "tok_visa_ok");
            Cobrar("Importe negativo", normal, "Ana", -100m, 1, "tok_visa_ok");

            Titulo("Historial de cobros guardados (la DAL es la misma para las tres configuraciones)");
            foreach (Cobro c in normal.Historial())
                Console.WriteLine($"  #{c.Id} {c.Solicitud.Cliente,-7} {c.Solicitud.Importe.ToString("C2", Ar),14} {c.Solicitud.Cuotas,2} cuotas  " +
                                  $"{(c.Aprobado ? "APROBADO" : "RECHAZADO"),-9} intentos: {string.Join(" -> ", c.Intentos.Select(i => i.Pasarela))}");

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Cobrar(string caso, CobroBLL bll, string cliente, decimal importe, int cuotas, string tarjeta)
        {
            Console.WriteLine($"  {caso}");
            try
            {
                Cobro cobro = bll.Cobrar(new SolicitudCobro(cliente, importe, cuotas, tarjeta));
                foreach (ResultadoCobro r in cobro.Intentos)
                    Console.WriteLine(r.Aprobado
                        ? $"      {r.Pasarela,-9} APROBADO  autorización {r.Autorizacion}"
                        : $"      {r.Pasarela,-9} rechazado {r.Motivo} ({r.Detalle})");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"      no se envía a ninguna pasarela: {ex.Message}");
            }
        }

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine($"> {texto}");
        }
    }
}
