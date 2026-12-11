using System;
using System.Globalization;
using System.Linq;
using System.Text;
using BLL;
using BLL.Participantes;
using Domain;

namespace UI
{
    internal static class Program
    {
        private static readonly DateTime Hoy = new DateTime(2026, 12, 7);
        private static Auditor _auditor;
        private static int _leidas;

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var lote = new Lote("L-118", "Guitarra criolla 1960", 200000m, Hoy.AddHours(20));
            var sala = new SalaSubasta(lote);

            _auditor = new Auditor("Auditoría");
            var ana = new PostorHumano("Ana");
            var bruno = new PostorHumano("Bruno");
            var carla = new PostorHumano("Carla");
            var elena = new PostorAutomatico("Elena (auto)", tope: 280000m);
            var diego = new PostorAutomatico("Diego (auto)", tope: 300000m);
            foreach (Participante p in new Participante[] { _auditor, ana, bruno, carla, elena, diego })
                sala.Registrar(p);

            Console.WriteLine($"Lote {lote.Codigo}: {lote.Descripcion}, base {lote.PrecioBase.ToString("C0", Ar)}, cierre {lote.Cierre:HH:mm:ss}");

            Paso("19:30:00", "Ana oferta $ 200.000", t => ana.Ofertar(200000m, t));
            Paso("19:31:00", "Bruno oferta $ 205.000", t => bruno.Ofertar(205000m, t));
            Paso("19:31:10", "Bruno oferta $ 210.000", t => bruno.Ofertar(210000m, t));
            Paso("19:32:00", "Bruno vuelve a ofertar estando primero", t => bruno.Ofertar(230000m, t));
            Paso("19:33:00", "Carla oferta $ 250.000 con $ 5.000 de garantía", t => carla.Ofertar(250000m, t));
            Paso("19:40:00", "Elena activa su postor automático (tope $ 280.000)", t => elena.Empezar(t));
            Paso("19:41:00", "Diego activa su postor automático (tope $ 300.000): guerra de automáticos", t => diego.Empezar(t));
            Paso("19:59:30", "Ana oferta $ 320.000 en el último minuto", t => ana.Ofertar(320000m, t));
            Paso("20:00:00", "Se intenta cerrar a la hora original", t => sala.Cerrar(t));
            Paso("20:01:00", "Bruno oferta $ 336.000 (garantía $ 30.000)", t => bruno.Ofertar(336000m, t));
            Paso("20:02:00", "Ana oferta después del cierre extendido", t => ana.Ofertar(400000m, t));
            Paso("20:02:00", "Se cierra la subasta", t => sala.Cerrar(t));
            Paso("20:03:00", "Alguien que no está en la sala intenta ofertar", t => new PostorHumano("Intruso").Ofertar(1000000m, t));

            Console.WriteLine();
            Console.WriteLine($"> Resultado: {lote.Estado}, {lote.MejorOferta.Postor} por {lote.MejorOferta.Monto.ToString("C0", Ar)} " +
                              $"({lote.Ofertas.Count} ofertas aceptadas)");

            foreach (Participante p in new Participante[] { ana, diego })
            {
                Console.WriteLine();
                Console.WriteLine($"> Bandeja de {p.Nombre} (lo que le avisó la sala)");
                foreach (string aviso in p.Bandeja)
                    Console.WriteLine($"    {aviso}");
            }

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static readonly CultureInfo Ar = new CultureInfo("es-AR");

        /// <summary>Ejecuta una acción a una hora simulada y muestra lo que registró el auditor (otro colega).</summary>
        private static void Paso(string hora, string descripcion, Action<DateTime> accion)
        {
            DateTime t = Hoy + TimeSpan.Parse(hora, CultureInfo.InvariantCulture);
            Console.WriteLine();
            Console.WriteLine($"[{hora}] {descripcion}");
            try
            {
                accion(t);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"    ERROR: {ex.Message}");
            }
            foreach (string linea in _auditor.Bandeja.Skip(_leidas))
                Console.WriteLine($"    auditor: {linea.Substring(9)}");
            _leidas = _auditor.Bandeja.Count;
        }
    }
}
