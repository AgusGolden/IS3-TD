using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using BLL;
using Domain;

namespace UI
{
    internal static class Program
    {
        private static readonly CultureInfo Ar = new CultureInfo("es-AR");
        private static readonly CatalogoBLL Catalogo = new CatalogoBLL();
        private static readonly VentaBLL Ventas = new VentaBLL();

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Titulo("Árbol del kit aula: cada nivel calcula precio, peso y stock delegando en sus hijos");
            Imprimir(Catalogo.Obtener("KIT-AULA"), 1, 0);

            Titulo("Producto suelto y kits se cotizan con el mismo código");
            foreach (string codigo in new[] { "MOU-01", "CMB-PER", "KIT-HO", "KIT-AULA" })
            {
                ItemCatalogo item = Catalogo.Obtener(codigo);
                Console.WriteLine($"  {item.Nombre,-24} precio {item.Precio.ToString("C2", Ar),15}  peso {item.PesoKg,6:0.00} kg  " +
                                  $"envío {Ventas.CotizarEnvio(item, 1).ToString("C2", Ar),12}  disponibles {item.StockDisponible,3}");
            }

            Titulo("Lista de materiales (explosión) de 2 kits aula");
            foreach (KeyValuePair<Producto, int> p in Catalogo.Obtener("KIT-AULA").Explotar(2).OrderBy(x => x.Key.Codigo))
                Console.WriteLine($"  {p.Value,3} x {p.Key.Nombre,-24} (hay {p.Key.Stock})");

            Titulo("Ventas: el stock se descuenta en las hojas y afecta a todos los kits que las comparten");
            Vender("KIT-HO", 2);
            Console.WriteLine($"  Ahora: combo periféricos disponibles {Catalogo.Obtener("CMB-PER").StockDisponible}, " +
                              $"kit home office {Catalogo.Obtener("KIT-HO").StockDisponible}, kit aula {Catalogo.Obtener("KIT-AULA").StockDisponible}");
            Vender("KIT-AULA", 2);   // necesita 6 monitores y quedan 4, y 2 hubs con 3: falla sin tocar nada
            Vender("KIT-AULA", 1);
            Vender("HUB-7", 3);       // quedan 2 hubs
            Console.WriteLine($"  Monitores que quedan: {((Producto)Catalogo.Obtener("MON-24")).Stock}");

            Titulo("Armado de kits nuevos y reglas de la estructura");
            Probar("Crear 'Kit streamer' (videollamada + periféricos + hub)", () =>
            {
                Kit k = Catalogo.CrearKit("KIT-STR", "Kit streamer", 0.07m,
                    Tuple.Create("CMB-VID", 1), Tuple.Create("CMB-PER", 1), Tuple.Create("HUB-7", 1));
                return $"{k.Precio.ToString("C2", Ar)} (sin descuento {k.PrecioSinDescuento.ToString("C2", Ar)})";
            });
            Probar("Meter el kit home office dentro del combo periféricos", () => { Catalogo.AgregarAKit("CMB-PER", "KIT-HO", 1); return ""; });
            Probar("Meter el kit aula dentro de sí mismo", () => { Catalogo.AgregarAKit("KIT-AULA", "KIT-AULA", 1); return ""; });
            Probar("Agregar el monitor otra vez al kit home office", () => { Catalogo.AgregarAKit("KIT-HO", "MON-24", 1); return ""; });
            Probar("Agregarle componentes a un producto (el mouse)", () => { Catalogo.AgregarAKit("MOU-01", "HDMI-2", 1); return ""; });
            Probar("Kit con 60 % de descuento", () => Catalogo.CrearKit("KIT-X", "Liquidación", 0.6m, Tuple.Create("MOU-01", 1)).Nombre);

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        /// <summary>Recorre el árbol sin preguntar el tipo: usa Hijos, que es vacío en las hojas.</summary>
        private static void Imprimir(ItemCatalogo item, int cantidad, int nivel)
        {
            string descuento = item is Kit k && k.Descuento > 0 ? $" (-{k.Descuento:P0})" : "";
            Console.WriteLine($"  {new string(' ', nivel * 4)}{cantidad} x {item.Nombre}{descuento}".PadRight(52) +
                              $"{item.Precio.ToString("C2", Ar),15} {item.PesoKg,7:0.00} kg  stock {item.StockDisponible,3}");
            foreach (LineaKit hijo in item.Hijos)
                Imprimir(hijo.Item, hijo.Cantidad, nivel + 1);
        }

        private static void Vender(string codigo, int cantidad)
        {
            try
            {
                decimal total = Ventas.Vender(codigo, cantidad);
                Console.WriteLine($"  OK        {cantidad} x {codigo}: {total.ToString("C2", Ar)} con envío");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  RECHAZADO {cantidad} x {codigo}: {ex.Message}");
            }
        }

        private static void Probar(string descripcion, Func<string> accion)
        {
            try
            {
                Console.WriteLine($"  OK        {descripcion}: {accion()}");
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException || ex is KeyNotFoundException)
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
