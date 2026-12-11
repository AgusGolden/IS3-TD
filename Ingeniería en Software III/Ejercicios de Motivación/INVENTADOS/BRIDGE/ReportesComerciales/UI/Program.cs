using System;
using System.IO;
using System.Text;
using BLL.Reportes;
using Services.Renderizado;

namespace UI
{
    internal static class Program
    {
        private static readonly DateTime Desde = new DateTime(2026, 11, 1);
        private static readonly DateTime Hasta = new DateTime(2026, 11, 30);

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Titulo("Mismo reporte, distintos renderizadores (se cambia en tiempo de ejecución)");
            var ventas = new ReporteVentasPorVendedor(new RenderizadorTexto(), Desde, Hasta);
            Console.WriteLine(Sangria(ventas.Generar()));

            ventas.Renderizador = new RenderizadorMarkdown();
            Console.WriteLine(Sangria(ventas.Generar()));

            ventas.Renderizador = new RenderizadorCsv();
            Console.WriteLine(Sangria(ventas.Generar()));

            Titulo("Mismo renderizador, distintos reportes");
            var texto = new RenderizadorTexto();
            Console.WriteLine(Sangria(new ReporteStockCritico(texto).Generar()));
            Console.WriteLine(Sangria(new ReporteRankingProductos(texto, Desde, Hasta, 3).Generar()));

            Titulo("Las 12 combinaciones (3 reportes x 4 formatos) con 7 clases, guardadas en disco");
            string carpeta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reportes");
            Directory.CreateDirectory(carpeta);
            IRenderizador[] formatos = { new RenderizadorTexto(), new RenderizadorMarkdown(), new RenderizadorCsv(), new RenderizadorHtml() };
            foreach (IRenderizador formato in formatos)
            {
                Reporte[] reportes =
                {
                    new ReporteVentasPorVendedor(formato, Desde, Hasta),
                    new ReporteStockCritico(formato),
                    new ReporteRankingProductos(formato, Desde, Hasta, 3)
                };
                foreach (Reporte reporte in reportes)
                {
                    string archivo = Path.Combine(carpeta, $"{reporte.GetType().Name}.{formato.Extension}");
                    string contenido = reporte.Generar();
                    File.WriteAllText(archivo, contenido, new UTF8Encoding(true));   // con BOM: Excel lo abre con tildes
                    Console.WriteLine($"  {Path.GetFileName(archivo),-34} {contenido.Length,6} caracteres");
                }
            }
            Console.WriteLine($"  Carpeta: {carpeta}");

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static string Sangria(string texto) => "    " + texto.TrimEnd().Replace(Environment.NewLine, Environment.NewLine + "    ") + Environment.NewLine;

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine($"> {texto}");
            Console.WriteLine();
        }
    }
}
