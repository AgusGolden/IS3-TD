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

            var alarmaBll = new AlarmaBLL();

            // Pregunta 1: cada instalación con su propio algoritmo de disparo.
            Alarma casa = alarmaBll.Instalar("Casa Belgrano", 2800, 3, Abono.Plus);
            Alarma deposito = alarmaBll.Instalar("Depósito Avellaneda", 3200, 5, Abono.Basico);

            var puerta = new Sensor("Puerta principal");
            var porton = new Sensor("Portón compartido");

            puerta.Suscribir(casa);
            porton.Suscribir(casa);
            porton.Suscribir(deposito);   // un sensor puede avisar a varias alarmas

            Titulo("Detección con los abonos iniciales");
            puerta.DetectarEvento();
            porton.DetectarEvento();
            MostrarUltimos(casa, 2);
            MostrarUltimos(deposito, 1);

            // Pregunta 2: cambio de abono en tiempo de ejecución (Plus -> Lujo).
            Titulo("El cliente de Casa Belgrano pasa de Plus a Lujo");
            alarmaBll.CambiarAbono(casa, Abono.Lujo);
            puerta.DetectarEvento();
            MostrarUltimos(casa, 1);

            Titulo("Intento de pasar al mismo abono");
            try
            {
                alarmaBll.CambiarAbono(casa, Abono.Lujo);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  Aviso: {ex.Message}");
            }

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void MostrarUltimos(Alarma alarma, int cantidad)
        {
            int desde = Math.Max(0, alarma.Historial.Count - cantidad);
            for (int i = desde; i < alarma.Historial.Count; i++)
            {
                RegistroDisparo r = alarma.Historial[i];
                Console.WriteLine($"  {alarma.Sitio} [{r.Abono}] <- {r.Sensor}: {r.Detalle}");
            }
        }

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine($"> {texto}");
        }
    }
}
