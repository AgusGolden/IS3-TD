using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using BLL;
using DAL;
using Domain;
using UI.Comparacion;

namespace UI
{
    internal static class Program
    {
        private static readonly CultureInfo Ar = new CultureInfo("es-AR");

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Titulo("Se arma el estadio");
            long antes = GC.GetTotalMemory(true);
            var factory = new SectorFactory();
            var estadio = new EstadioBLL(factory);
            long conFlyweight = GC.GetTotalMemory(true) - antes;
            Console.WriteLine($"  Butacas: {estadio.CantidadButacas.ToString("N0", Ar)}");
            Console.WriteLine($"  Pedidos a la factory: {factory.Pedidos.ToString("N0", Ar)}  ->  instancias de TipoSector creadas: {factory.InstanciasCreadas}");

            Butaca a = estadio.Obtener("Popular local", 1, 1);
            Butaca b = estadio.Obtener("Popular local", 40, 300);
            Console.WriteLine($"  ¿{a} y {b} comparten el mismo objeto sector? {ReferenceEquals(a.Sector, b.Sector)}");

            Titulo("Memoria: mismo estadio con y sin Flyweight");
            antes = GC.GetTotalMemory(true);
            List<ButacaSinFlyweight> sinFlyweight = ArmarSinFlyweight();
            long sinFw = GC.GetTotalMemory(true) - antes;
            Console.WriteLine($"  Con Flyweight: {Mb(conFlyweight),8}   ({factory.InstanciasCreadas} planos de {SectorDAL.TamanioPlano.ToString("N0", Ar)} bytes)");
            Console.WriteLine($"  Sin Flyweight: {Mb(sinFw),8}   ({sinFlyweight.Count.ToString("N0", Ar)} planos, uno por butaca)");
            Console.WriteLine($"  Ahorro: {(1 - (double)conFlyweight / sinFw).ToString("P0", Ar)}");
            GC.KeepAlive(sinFlyweight);
            sinFlyweight = null;

            Titulo("Precio = estado intrínseco (sector) + extrínseco (fila y evento)");
            var liga = new Evento("Fecha de liga", 1.0m);
            var clasico = new Evento("Clásico", 1.5m);
            foreach (var (sector, fila) in new[] { ("Platea techada", 3), ("Platea techada", 20), ("Popular local", 1), ("Palco VIP", 2) })
            {
                TipoSector s = factory.Obtener(sector);
                Console.WriteLine($"  {sector,-18} fila {fila,2}:  liga {s.Precio(fila, liga).ToString("C0", Ar),10}   clásico {s.Precio(fila, clasico).ToString("C0", Ar),10}");
            }

            Titulo("Venta para el clásico");
            Probar("Platea techada F3 N10", () => estadio.Vender(clasico, "Platea techada", 3, 10));
            Probar("Platea techada F3 N10 otra vez", () => estadio.Vender(clasico, "Platea techada", 3, 10));
            Probar("Palco VIP F2 N1", () => estadio.Vender(clasico, "Palco VIP", 2, 1));
            Probar("Platea descubierta F99 N1 (no existe)", () => estadio.Vender(clasico, "Platea descubierta", 99, 1));
            Probar("2.000 populares visitantes", () => estadio.VenderGeneral(clasico, "Popular visitante", 2000));
            Probar("2.000 populares visitantes más (quedan 1.000)", () => estadio.VenderGeneral(clasico, "Popular visitante", 2000));
            Console.WriteLine($"  Recaudado: {estadio.Recaudado(clasico).ToString("C0", Ar)}");

            Titulo("Ocupación por sector (el flyweight agrupa sin duplicar datos)");
            foreach (var g in estadio.Butacas.GroupBy(x => x.Sector))
                Console.WriteLine($"  {g.Key.Nombre,-18} {(g.Key.Techado ? "techado" : "descubierto"),-11} " +
                                  $"{g.Count(x => x.Vendida),5}/{g.Count(),-6}  beneficios: {(g.Key.Beneficios.Count == 0 ? "-" : string.Join(", ", g.Key.Beneficios))}");

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static List<ButacaSinFlyweight> ArmarSinFlyweight()
        {
            var dal = new SectorDAL();
            var lista = new List<ButacaSinFlyweight>();
            foreach (DefinicionSector def in dal.ObtenerTodos())
                for (int fila = 1; fila <= def.Filas; fila++)
                    for (int numero = 1; numero <= def.ButacasPorFila; numero++)
                        lista.Add(new ButacaSinFlyweight(new string(def.Nombre.ToCharArray()), def.PrecioBase, def.Techado,
                            new List<string>(def.Beneficios), dal.LeerPlano(def.Nombre), fila, numero));
            return lista;
        }

        private static string Mb(long bytes) => (bytes / 1024d / 1024d).ToString("0.0", Ar) + " MB";

        private static void Probar(string descripcion, Func<decimal> venta)
        {
            try
            {
                Console.WriteLine($"  OK        {descripcion}: {venta().ToString("C0", Ar)}");
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is KeyNotFoundException)
            {
                Console.WriteLine($"  RECHAZADO {descripcion}: {ex.Message}");
            }
        }

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine($"> {texto}");
        }
    }
}
