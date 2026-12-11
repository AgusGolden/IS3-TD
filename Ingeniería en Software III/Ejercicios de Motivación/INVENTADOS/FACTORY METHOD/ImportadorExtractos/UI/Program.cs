using System;
using System.Globalization;
using System.Text;
using BLL;
using BLL.Importadores;
using Domain;

namespace UI
{
    internal static class Program
    {
        private static readonly CultureInfo Ar = new CultureInfo("es-AR");
        private static readonly DateTime Hoy = new DateTime(2026, 12, 7);   // fija, para que la salida sea reproducible

        // Archivos de ejemplo tal como los manda cada entidad.
        private const string ExtractoBancoDelSur =
            "Fecha;Concepto;Importe;Referencia\n" +
            "01/12/2026;Sueldo noviembre;1.250.000,00;SUR-1001\n" +
            "02/12/2026;Débito automático luz;-38.420,55;SUR-1002\n" +
            "03/12/2026;Compra supermercado;-64.300,00;SUR-1003\n" +
            "31/12/2026;Plazo fijo (vence);500.000,00;SUR-1004\n" +           // fecha futura
            "04/12/2026;Comisión mantenimiento;-;SUR-1005\n";                  // importe inválido

        private const string ExtractoBancoAndino =
            "20261201C000045000000AND0000001TRANSFERENCIA RECIBIDA        \n" +
            "20261202D000001250000AND0000002PAGO TARJETA                  \n" +
            "20261205X000000100000AND0000003MOVIMIENTO RARO               \n" +   // tipo desconocido
            "20261206D000000000000AND0000004AJUSTE                        \n" +   // importe cero
            "202612\n";                                                              // registro cortado

        private const string ExtractoBilleteraPampa =
            "id=BP-9f1\nfecha=2026-12-02\ndetalle=Cobro QR kiosco\nmonto=15400.00\n\n" +
            "id=BP-9f2\nfecha=2026-12-04\ndetalle=Pago de servicios\nmonto=-22150.75\n\n" +
            "id=BP-9f3\nfecha=2026-12-05\nmonto=-1000\n";                       // falta el detalle

        private const string ExtractoCooperativa =
            "2026-12-01,Cuota social,-5000.00,COOP-77\n" +
            "2026-12-06,Reintegro,1200.50,COOP-78\n";

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Titulo("Cada importador crea su propio lector (Factory Method)");
            Importar(new ImportadorBancoDelSur(), ExtractoBancoDelSur);
            Importar(new ImportadorBancoAndino(), ExtractoBancoAndino);
            Importar(new ImportadorBilleteraPampa(), ExtractoBilleteraPampa);
            Importar(new ImportadorCooperativaLitoral(), ExtractoCooperativa);

            Titulo("Se vuelve a importar el mismo archivo del Banco del Sur");
            Importar(new ImportadorBancoDelSur(), ExtractoBancoDelSur);

            Titulo("Movimientos consolidados (un solo formato, vengan de donde vengan)");
            var movimientos = new MovimientoBLL();
            foreach (Movimiento m in movimientos.Consolidado())
                Console.WriteLine($"  {m.Fecha:dd/MM}  {m.Banco,-19} {m.Descripcion,-26} {m.Importe.ToString("C2", Ar),16}  {m.Referencia}");
            Console.WriteLine($"  {"Saldo neto",-50} {movimientos.Saldo().ToString("C2", Ar),16}");

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Importar(ImportadorExtracto importador, string contenido)
        {
            ResultadoImportacion r = importador.Importar(contenido, Hoy);
            Console.WriteLine($"  {r.Banco} [{r.Formato}]");
            Console.WriteLine($"    importados: {r.Importados}, duplicados: {r.Duplicados}, con error: {r.Errores.Count}, neto: {r.NetoImportado.ToString("C2", Ar)}");
            foreach (string error in r.Errores)
                Console.WriteLine($"      ! {error}");
        }

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine($"> {texto}");
        }
    }
}
