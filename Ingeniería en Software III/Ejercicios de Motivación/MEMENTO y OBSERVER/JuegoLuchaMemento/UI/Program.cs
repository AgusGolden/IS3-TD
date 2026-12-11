using System;
using System.Collections.Generic;
using System.Text;
using BLL;
using BLL.Historial;
using Domain;

namespace UI
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Versión 1: se guarda un solo estado ===");
            Jugar(() => new HistorialUltimoEstado(), rachas: 2);

            Console.WriteLine();
            Console.WriteLine("=== Versión 2: pila de estados, se puede volver hasta 100 ===");
            Jugar(() => new HistorialPilaEstados(), rachas: 3);

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Jugar(Func<IHistorialEstados> crearHistorial, int rachas)
        {
            var toro = new Personaje("Toro", 4, new Dictionary<string, string> { ["Estilo"] = "Fuerza bruta" });
            var sombra = new Personaje("Sombra", 9, new Dictionary<string, string> { ["Estilo"] = "Sigilo" });
            var pelea = new Pelea(toro, sombra, crearHistorial);

            Console.WriteLine("Sombra conecta tres golpes:");
            Mostrar(pelea.Golpear(sombra, TipoGolpe.Fuerte));
            Mostrar(pelea.Golpear(sombra, TipoGolpe.Intermedio));
            Mostrar(pelea.Golpear(sombra, TipoGolpe.Debil));

            for (int r = 1; r <= rachas; r++)
            {
                Console.WriteLine($"Toro encadena 5 golpes seguidos (racha {r}):");
                for (int i = 0; i < Pelea.GolpesParaRecuperar; i++)
                    Mostrar(pelea.Golpear(toro, TipoGolpe.Debil), soloSiRecupera: true);
                Console.WriteLine($"  Salud: Toro {toro.Salud} | Sombra {sombra.Salud}");
            }
        }

        private static void Mostrar(ResultadoGolpe r, bool soloSiRecupera = false)
        {
            if (!soloSiRecupera)
                Console.WriteLine($"  {r.Atacante} -> {r.Defensor}: golpe {r.Golpe} (-{r.Danio}), {r.Defensor} queda en {r.SaludDefensor}");

            if (r.GolpesSeguidos == Pelea.GolpesParaRecuperar)
            {
                Console.WriteLine(r.SaludRecuperada.HasValue
                    ? $"  ¡Racha completa! {r.Atacante} recupera su salud anterior: {r.SaludRecuperada}"
                    : $"  Racha completa, pero {r.Atacante} no tiene estados para recuperar.");
            }
        }
    }
}
