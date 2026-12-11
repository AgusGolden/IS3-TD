using System;
using System.Globalization;
using System.Text;
using BLL;
using Domain.Compras;
using Domain.Expresiones;

namespace UI
{
    internal static class Program
    {
        private static readonly CultureInfo Ar = new CultureInfo("es-AR");

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            var motor = new MotorPromociones();

            Titulo("Reglas cargadas desde la DAL: texto -> árbol de expresiones (con los paréntesis que resolvió el parser)");
            foreach (Tuple<ReglaPromocion, IExpresion> r in motor.Reglas)
                Console.WriteLine($"  {r.Item1.Nombre,-26} {r.Item2}");

            Titulo("Marketing carga reglas nuevas: la sintaxis se valida antes de guardar");
            Agregar(motor, "Findes con tarjeta", "(dia = 'sábado' O dia = 'domingo') Y medio_pago = 'credito'", 0.05m, true);
            Agregar(motor, "Paréntesis sin cerrar", "(total > 1000 Y es_socio", 0.05m, true);
            Agregar(motor, "Variable mal escrita", "totla > 1000", 0.05m, true);
            Agregar(motor, "Operador incompleto", "provincia ! 'Salta'", 0.05m, true);
            Agregar(motor, "Comilla sin cerrar", "provincia = 'Salta", 0.05m, true);
            Agregar(motor, "Le falta el lado derecho", "total >= ", 0.05m, true);
            Agregar(motor, "Descuento exagerado", "es_socio", 0.60m, true);

            // Martes 1/12/2026, sábado 5/12/2026
            var martes = new DateTime(2026, 12, 1);
            var sabado = new DateTime(2026, 12, 5);

            Titulo("Compras evaluadas");
            Evaluar(motor, new Compra("Ana (socia, martes)", true, "Córdoba", "efectivo", martes,
                new ItemCompra("Gaseosa 2,25 L", "bebidas", 2800m, 3),
                new ItemCompra("Yerba 1 kg", "almacen", 4500m, 1)));
            Evaluar(motor, new Compra("Bruno (débito, compra grande)", false, "Buenos Aires", "debito", sabado,
                new ItemCompra("Aceite 1,5 L", "almacen", 5200m, 10),
                new ItemCompra("Detergente", "limpieza", 2400m, 25)));
            Evaluar(motor, new Compra("Carla (socia, Neuquén, sábado con crédito)", true, "Neuquén", "credito", sabado,
                new ItemCompra("Lavandina", "limpieza", 1500m, 4),
                new ItemCompra("Agua 2 L", "bebidas", 1200m, 6)));
            Evaluar(motor, new Compra("Diego (mayorista socio, martes con bebidas)", true, "Chubut", "transferencia", martes,
                new ItemCompra("Agua 2 L", "bebidas", 1200m, 48),
                new ItemCompra("Esponjas", "limpieza", 1100m, 30)));

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Agregar(MotorPromociones motor, string nombre, string condicion, decimal descuento, bool acumulable)
        {
            try
            {
                motor.AgregarRegla(nombre, condicion, descuento, acumulable);
                Console.WriteLine($"  OK        {nombre}: {condicion}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  RECHAZADA {nombre}: \"{condicion}\" -> {ex.Message}");
            }
        }

        private static void Evaluar(MotorPromociones motor, Compra compra)
        {
            ResultadoPromociones r = motor.Evaluar(compra);
            Console.WriteLine($"  {compra.Cliente}: total {r.Total.ToString("C2", Ar)}");
            foreach (ReglaPromocion p in r.Aplicadas)
                Console.WriteLine($"      + {p.Nombre} ({p.Descuento:P0}{(p.Acumulable ? ", acumulable" : "")})");
            if (r.Aplicadas.Count == 0)
                Console.WriteLine("      (ninguna promoción aplica)");
            foreach (string aviso in r.Avisos)
                Console.WriteLine($"      ! {aviso}");
            Console.WriteLine($"      descuento {r.Descuento.ToString("P0", Ar)} = {r.ImporteDescontado.ToString("C2", Ar)}  ->  paga {r.TotalFinal.ToString("C2", Ar)}");
        }

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine($"> {texto}");
        }
    }
}
