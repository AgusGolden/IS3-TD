using System;
using System.Text;
using BLL;
using Domain;

namespace UI
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Mismo algoritmo, distinto material y distintos opcionales.
            Mostrar(new ConstruccionCasaMadera(PasosOpcionales.SegundoPiso | PasosOpcionales.Pintura), "permanente");
            Mostrar(new ConstruccionCasaLadrillo(PasosOpcionales.Todos), "permanente");
            Mostrar(new ConstruccionCasaMadera(PasosOpcionales.Ninguno), "temporal");

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Mostrar(ConstruccionCasa obra, string permanencia)
        {
            Casa casa = obra.Construir();

            Console.WriteLine($"{casa.Tipo} - {permanencia}");
            foreach (Etapa etapa in casa.Etapas)
            {
                string marca = etapa.Realizada ? "[x]" : "[ ]";
                Console.WriteLine($"  {marca} {etapa.Numero}. {etapa.Nombre,-13} {etapa.Detalle}");
            }
            Console.WriteLine();
        }
    }
}
