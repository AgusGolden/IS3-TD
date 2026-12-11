using System;
using System.Text;
using BLL;
using Domain;
using Services;

namespace UI
{
    internal static class Program
    {
        private static InscripcionFacade _facade;

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var correo = new NotificadorEmailSimulado();
            _facade = new InscripcionFacade(new GeneradorComprobantes(2027), correo);

            Titulo("Inscripciones: la UI solo conoce la fachada");
            Inscribir("Valentina se anota en Programación II y Bases de Datos", 1001, "PRG2-A", "BD-A");
            Inscribir("Valentina intenta Análisis II (lunes 19 h: se pisa con PRG2-A)", 1001, "MAT2-A");
            Inscribir("Valentina intenta la otra comisión de Programación II", 1001, "PRG2-B");
            Inscribir("Lucas: 3 cuotas impagas y sin Programación I", 1002, "PRG2-B");
            Inscribir("Camila: 1 cuota impaga (se tolera), le falta Álgebra para BD", 1003, "BD-A", "ING1-A");
            Inscribir("Camila corrige el pedido", 1003, "PRG2-B", "ING1-A");
            Inscribir("Joaquín: dado de baja como alumno", 1004, "ING1-A");
            Inscribir("Tomás ocupa el último lugar de BD-A", 1006, "BD-A");
            Inscribir("Martina pide Inglés y BD-A (llena): no se anota en NINGUNA", 1005, "ING1-A", "BD-A");
            Inscribir("Martina: pide dos comisiones que se pisan entre sí", 1005, "PRG2-A", "MAT2-A");
            Inscribir("Legajo inexistente", 9999, "ING1-A");
            Inscribir("Comisión inexistente", 1005, "XYZ-9");

            Titulo("Baja y reinscripción: la baja libera el cupo");
            Baja("Camila no está en BD-A", 1003, "BD-A");
            Baja("Valentina se da de baja de BD-A", 1001, "BD-A");
            Inscribir("Martina reintenta BD-A", 1005, "BD-A");

            Titulo("Oferta de comisiones");
            foreach (Comision c in _facade.Oferta())
                Console.WriteLine($"  {c.Codigo,-7} {c.Materia.Nombre,-24} {c.Horario,-22} {c.Ocupados}/{c.Cupo}");

            Titulo("Mails enviados por el notificador");
            foreach (string mail in correo.Enviados)
                Console.WriteLine($"  {mail}");

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Inscribir(string caso, int legajo, params string[] comisiones)
            => Mostrar(caso, _facade.Inscribir(legajo, comisiones));

        private static void Baja(string caso, int legajo, string comision)
            => Mostrar(caso, _facade.DarDeBaja(legajo, comision));

        private static void Mostrar(string caso, ResultadoInscripcion r)
        {
            if (r.Exitosa)
            {
                Console.WriteLine($"  OK        {caso}{(r.Comprobantes.Count > 0 ? ": " + string.Join(", ", r.Comprobantes) : "")}");
                return;
            }
            Console.WriteLine($"  RECHAZADO {caso}:");
            foreach (string motivo in r.Motivos)
                Console.WriteLine($"              - {motivo}");
        }

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine($"> {texto}");
        }
    }
}
