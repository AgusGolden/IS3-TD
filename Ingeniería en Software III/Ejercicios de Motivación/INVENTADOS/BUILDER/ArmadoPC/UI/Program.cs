using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using BLL;
using BLL.Builders;
using Domain;
using Domain.Componentes;

namespace UI
{
    internal static class Program
    {
        private static readonly CultureInfo Ar = new CultureInfo("es-AR");

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var director = new ArmadorDeEquipos();
            var pcs = new ComputadoraBuilder();
            var presupuestos = new PresupuestoBuilder(costoArmado: 35000m, alicuotaIva: 0.21m);
            var catalogo = new CatalogoBLL();

            Titulo("El director arma las tres recetas con el builder de computadoras");
            foreach (Action<IEquipoBuilder> receta in new Action<IEquipoBuilder>[]
                         { director.ArmarOficina, director.ArmarGamer, director.ArmarWorkstation })
            {
                receta(pcs);
                Mostrar(pcs.Construir());
            }

            Titulo("La MISMA receta con el builder de presupuestos");
            director.ArmarGamer(presupuestos);
            Mostrar(presupuestos.Construir());

            Titulo("Armado a medida con la interfaz fluida (sin director)");
            Probar("PC de streaming", () =>
            {
                pcs.Reiniciar("PC de streaming")
                   .ConProcesador(catalogo.Obtener<Procesador>("CPU-I5"))
                   .ConPlacaMadre(catalogo.Obtener<PlacaMadre>("MB-B760"))
                   .AgregarMemoria(catalogo.Obtener<ModuloMemoria>("RAM-D4-16"), 2)
                   .AgregarAlmacenamiento(catalogo.Obtener<Almacenamiento>("SSD-500"))
                   .ConPlacaVideo(catalogo.Obtener<PlacaVideo>("GPU-4060"))
                   .ConFuente(catalogo.Obtener<Fuente>("PSU-650"))
                   .ConGabinete(catalogo.Obtener<Gabinete>("CASE-MINI"));
                Computadora pc = pcs.Construir();
                return $"{pc.Componentes().Count()} piezas, {pc.MemoriaTotalGb} GB RAM, consumo {pc.ConsumoTotalWatts} W";
            });

            Titulo("Armados que deben rechazarse");
            Probar("Procesador AM5 en placa LGA1700 con memoria DDR5", () =>
            {
                pcs.Reiniciar("Mezcla")
                   .ConProcesador(catalogo.Obtener<Procesador>("CPU-R7"))
                   .ConPlacaMadre(catalogo.Obtener<PlacaMadre>("MB-B760"))
                   .AgregarMemoria(catalogo.Obtener<ModuloMemoria>("RAM-D5-16"))
                   .AgregarAlmacenamiento(catalogo.Obtener<Almacenamiento>("SSD-500"))
                   .ConPlacaVideo(catalogo.Obtener<PlacaVideo>("GPU-4060"))
                   .ConFuente(catalogo.Obtener<Fuente>("PSU-650"))
                   .ConGabinete(catalogo.Obtener<Gabinete>("CASE-ATX"));
                return pcs.Construir().Nombre;
            });
            Probar("Procesador sin gráfica y sin placa de video", () =>
            {
                pcs.Reiniciar("Sin video")
                   .ConProcesador(catalogo.Obtener<Procesador>("CPU-R7"))
                   .ConPlacaMadre(catalogo.Obtener<PlacaMadre>("MB-A620"))
                   .AgregarMemoria(catalogo.Obtener<ModuloMemoria>("RAM-D5-16"))
                   .AgregarAlmacenamiento(catalogo.Obtener<Almacenamiento>("SSD-500"))
                   .ConFuente(catalogo.Obtener<Fuente>("PSU-450"))
                   .ConGabinete(catalogo.Obtener<Gabinete>("CASE-MINI"));
                return pcs.Construir().Nombre;
            });
            Probar("RTX 4080 con fuente de 450 W, 3 memorias en placa de 2 ranuras y 3 discos en gabinete de 2 bahías", () =>
            {
                pcs.Reiniciar("Al límite")
                   .ConProcesador(catalogo.Obtener<Procesador>("CPU-R7"))
                   .ConPlacaMadre(catalogo.Obtener<PlacaMadre>("MB-A620"))
                   .AgregarMemoria(catalogo.Obtener<ModuloMemoria>("RAM-D5-16"), 3)
                   .AgregarAlmacenamiento(catalogo.Obtener<Almacenamiento>("SSD-500"))
                   .AgregarAlmacenamiento(catalogo.Obtener<Almacenamiento>("SSD-2T"))
                   .AgregarAlmacenamiento(catalogo.Obtener<Almacenamiento>("HDD-4T"))
                   .ConPlacaVideo(catalogo.Obtener<PlacaVideo>("GPU-4080"))
                   .ConFuente(catalogo.Obtener<Fuente>("PSU-450"))
                   .ConGabinete(catalogo.Obtener<Gabinete>("CASE-MINI"));
                return pcs.Construir().Nombre;
            });
            Probar("Construir sin elegir ninguna pieza", () =>
            {
                pcs.Reiniciar("Vacío");
                return pcs.Construir().Nombre;
            });
            Probar("Pasar un disco en el paso de la fuente", () =>
            {
                pcs.Reiniciar("Error de código").ConFuente(catalogo.Obtener<Fuente>("SSD-500"));
                return "";
            });

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Mostrar(Computadora pc)
        {
            Console.WriteLine($"  [{pc.Nombre}] {pc.MemoriaTotalGb} GB RAM, {pc.AlmacenamientoTotalGb.ToString("N0", Ar)} GB disco, " +
                              $"consumo {pc.ConsumoTotalWatts} W / fuente {pc.Fuente.PotenciaWatts} W, {pc.PrecioComponentes.ToString("C0", Ar)}");
            foreach (Componente c in pc.Componentes())
                Console.WriteLine($"      {c.Categoria,-15} {c.Descripcion}");
        }

        private static void Mostrar(Presupuesto p)
        {
            Console.WriteLine($"  {p.Titulo}");
            foreach (LineaPresupuesto l in p.Lineas)
                Console.WriteLine($"    {l.Cantidad} x {l.Concepto,-46} {l.Importe.ToString("C0", Ar),14}");
            Console.WriteLine($"    {"Subtotal",-50} {p.Subtotal.ToString("C0", Ar),14}");
            Console.WriteLine($"    {"IVA " + (p.AlicuotaIva * 100).ToString("0", Ar) + " %",-50} {p.Iva.ToString("C0", Ar),14}");
            Console.WriteLine($"    {"TOTAL",-50} {p.Total.ToString("C0", Ar),14}");
        }

        private static void Probar(string descripcion, Func<string> armado)
        {
            try
            {
                Console.WriteLine($"  OK        {descripcion}: {armado()}");
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is KeyNotFoundException || ex is ArgumentException)
            {
                Console.WriteLine($"  RECHAZADO {descripcion}:");
                Console.WriteLine($"            {ex.Message}");
            }
        }

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine($"> {texto}");
        }
    }
}
