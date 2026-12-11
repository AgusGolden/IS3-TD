using System;
using System.Globalization;
using System.Text;
using BLL;
using BLL.Visitantes;
using Domain;
using Services;

namespace UI
{
    internal static class Program
    {
        private static readonly CultureInfo Ar = new CultureInfo("es-AR");

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            var bll = new DeclaracionBLL(new CotizacionFijaService(dolar: 1050m), periodoFiscal: 2026);
            Console.WriteLine($"Período fiscal al {bll.FechaCierre:dd/MM/yyyy}. Dólar ficticio: $ 1.050. Escala y mínimos FICTICIOS.");

            foreach (Contribuyente c in bll.Contribuyentes())
            {
                Console.WriteLine();
                Console.WriteLine($"==== {c.Nombre} (CUIT {c.Cuit}) - {c.Bienes.Count} bienes ====");

                Titulo("Visitante 1: declaración jurada (cada tipo de bien muestra sus propios datos)");
                Console.Write(Sangria(bll.GenerarDeclaracion(c)));

                ValuacionVisitante valuacion = bll.Valuar(c);
                Titulo($"Visitante 2: valuación total = {valuacion.Total.ToString("C2", Ar)}");

                ImpuestoPatrimonioVisitante impuesto = bll.LiquidarImpuesto(c);
                Titulo("Visitante 3: impuesto sobre el patrimonio");
                foreach (string e in impuesto.Exenciones)
                    Console.WriteLine($"    exento -> {e}");
                Console.WriteLine($"    Exento total          {impuesto.Exento.ToString("C2", Ar),20}");
                Console.WriteLine($"    Base gravada          {impuesto.BaseGravada.ToString("C2", Ar),20}");
                Console.WriteLine($"    Mínimo no imponible  -{ImpuestoPatrimonioVisitante.MinimoNoImponible.ToString("C2", Ar),20}");
                Console.WriteLine($"    Excedente             {impuesto.Excedente.ToString("C2", Ar),20}");
                Console.WriteLine($"    IMPUESTO              {impuesto.Impuesto().ToString("C2", Ar),20}");

                ValidadorVisitante validacion = bll.Validar(c);
                Titulo($"Visitante 4: validación -> {(validacion.Valida ? "sin observaciones, se puede presentar" : $"{validacion.Observaciones.Count} observaciones")}");
                foreach (string o in validacion.Observaciones)
                    Console.WriteLine($"    ! {o}");
            }

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static string Sangria(string texto) => "    " + texto.TrimEnd().Replace(Environment.NewLine, Environment.NewLine + "    ") + Environment.NewLine;

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine($"  > {texto}");
        }
    }
}
