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

            var ventaBll = new VentaBLL();

            // Casos de prueba del enunciado.
            Inmueble[] inmuebles =
            {
                new Campo("Ruta 5 km 120", "Bragado", 1500000m, hectareas: 50, tieneElectricidad: true, esForestado: false),
                new Casa("Av. Rivadavia 1234", "Morón", 425000m, cantidadAmbientes: 4, antiguedad: 15),
                new Departamento("Corrientes 950 5°B", "CABA", 152000m, cantidadAmbientes: 2, antiguedad: 8, departamentosPorPiso: 4),
                new Local("Florida 300", "CABA", 600000m, superficieTotal: 120, superficieCubierta: 100)
            };

            foreach (Inmueble inmueble in inmuebles)
            {
                Venta venta = ventaBll.Vender(inmueble, DateTime.Today);
                Mostrar(venta);
            }

            Console.WriteLine("Presione una tecla para salir...");
            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Mostrar(Venta venta)
        {
            Console.WriteLine($"{venta.Inmueble.TipoPropiedad}, {venta.Inmueble.Ubicacion}, {venta.Fecha.ToString("dd/MM/yyyy", Cultura)}");
            Console.WriteLine($"  Cálculo de Impuesto:  {Moneda(venta.Impuesto)}");
            Console.WriteLine($"  Cálculo de Boleto:    {Moneda(venta.Boleto)}");
            Console.WriteLine($"  Cálculo de Propiedad: {Moneda(venta.CostoTotal)}");
            Console.WriteLine();
        }

        private static string Moneda(decimal importe) => importe.ToString("C2", Cultura);
    }
}
