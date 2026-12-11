using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL;
using Domain;
using Services.Bitacora;
using Services.Sesion;

namespace UI
{
    internal static class Program
    {
        private static readonly LoginBLL Login = new LoginBLL();
        private static readonly TurnoBLL Turnos = new TurnoBLL();

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            DateTime manana = DateTime.Today.AddDays(1);

            var usuarios = new UsuarioBLL();
            usuarios.Registrar("lgomez", "Laura Gómez", Rol.Recepcionista, "Recep#2026");
            usuarios.Registrar("dra.paz", "Dra. Inés Paz", Rol.Medico, "Medi#2026");
            usuarios.Registrar("dr.sosa", "Dr. Martín Sosa", Rol.Medico, "Sosa#2026");
            usuarios.Registrar("admin", "Administración", Rol.Administrador, "Admin#2026");

            var ana = new Paciente("30111222", "Ana Ruiz");
            var juan = new Paciente("28999888", "Juan Pérez");

            Titulo("Recepción asigna turnos");
            Ejecutar("Asignar sin haber iniciado sesión", () => Turnos.Asignar(ana, "dra.paz", manana.AddHours(9)));
            Ejecutar("Login de lgomez", () => Login.Login("lgomez", "Recep#2026"));
            Ejecutar("Login de dra.paz con la sesión de lgomez abierta", () => Login.Login("dra.paz", "Medi#2026"));
            Ejecutar("Turno 9:00 de Ana con dra.paz", () => Turnos.Asignar(ana, "dra.paz", manana.AddHours(9)));
            Ejecutar("Turno 9:15 de Juan con dra.paz (se superpone)", () => Turnos.Asignar(juan, "dra.paz", manana.AddHours(9).AddMinutes(15)));
            Ejecutar("Turno 9:30 de Juan con dra.paz", () => Turnos.Asignar(juan, "dra.paz", manana.AddHours(9).AddMinutes(30)));
            Ejecutar("Turno 19:45 con dr.sosa (cierra a las 20)", () => Turnos.Asignar(juan, "dr.sosa", manana.AddHours(19).AddMinutes(45)));
            Ejecutar("Turno 10:00 de Ana con dr.sosa", () => Turnos.Asignar(ana, "dr.sosa", manana.AddHours(10)));
            Ejecutar("Recepción intenta atender el turno 1", () => Turnos.Atender(1));
            Ejecutar("Logout de lgomez", () => Login.Logout());

            Titulo("La médica atiende");
            Ejecutar("Login de dra.paz", () => Login.Login("dra.paz", "Medi#2026"));
            Ejecutar("Atender turno 1 (es suyo)", () => Turnos.Atender(1));
            Ejecutar("Atender turno 3 (es de dr.sosa)", () => Turnos.Atender(3));
            Ejecutar("Consultar la agenda de dr.sosa", () => Turnos.Agenda("dr.sosa").ToList());
            Console.WriteLine("  Agenda propia:");
            foreach (Turno t in Turnos.Agenda("dra.paz"))
                Console.WriteLine($"    #{t.Id} {t.Inicio:HH:mm}-{t.Fin:HH:mm} {t.Paciente.Nombre,-10} {t.Estado}");
            Ejecutar("Logout de dra.paz", () => Login.Logout());

            Titulo("Bloqueo por intentos fallidos (máximo en App.config: 3)");
            for (int i = 1; i <= 3; i++)
                Ejecutar($"Login de dr.sosa con clave errónea ({i})", () => Login.Login("dr.sosa", "clave-mala"));
            Ejecutar("Login de dr.sosa con la clave correcta", () => Login.Login("dr.sosa", "Sosa#2026"));
            Ejecutar("Login de un usuario que no existe", () => Login.Login("intruso", "1234"));

            Titulo("Una sola instancia, aunque la pidan muchos hilos a la vez");
            var instancias = new SessionManager[50];
            int antes = Bitacora.Instancia.Entradas().Count;
            Parallel.For(0, 50, i =>
            {
                instancias[i] = SessionManager.Instancia;
                Bitacora.Instancia.Registrar($"Evento concurrente {i}");
            });
            List<long> numeros = Bitacora.Instancia.Entradas().Skip(antes).Select(e => e.Numero).ToList();
            Console.WriteLine($"  Instancias distintas de SessionManager vistas por 50 tareas: {instancias.Distinct().Count()}");
            Console.WriteLine($"  Veces que corrió el constructor privado: {SessionManager.CantidadDeInstanciasCreadas}");
            Console.WriteLine($"  Entradas concurrentes: {numeros.Count}, números repetidos: {numeros.Count - numeros.Distinct().Count()}");

            Titulo("Bitácora (sin los 50 eventos concurrentes)");
            foreach (EntradaBitacora e in Bitacora.Instancia.Entradas().Where(e => !e.Mensaje.StartsWith("Evento concurrente")))
                Console.WriteLine($"  #{e.Numero:000} [{e.Usuario,-8}] {e.Mensaje}");

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Ejecutar(string descripcion, Action accion)
        {
            try
            {
                accion();
                Console.WriteLine($"  OK        {descripcion}");
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is UnauthorizedAccessException
                                       || ex is ArgumentException || ex is KeyNotFoundException)
            {
                Console.WriteLine($"  RECHAZADO {descripcion}: {ex.Message}");
            }
        }

        private static void Ejecutar<T>(string descripcion, Func<T> accion) => Ejecutar(descripcion, () => { accion(); });

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine($"> {texto}");
        }
    }
}
