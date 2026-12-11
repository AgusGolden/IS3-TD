using System;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using Services.Aspectos;
using BLL;
using BLL.Decoradores;
using Services.Seguridad;
using DAL;
using Domain;
using Services.Notificadores;

namespace UI
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            ArchivoBitacora.Reiniciar();

            // Los correos no salen a internet: SmtpClient los deja como .eml en una carpeta.
            // Para usar un servidor real, se cambia solo esta función.
            string carpetaCorreos = Path.Combine(Path.GetTempPath(), "NotificacionesDemo");
            Directory.CreateDirectory(carpetaCorreos);
            Func<SmtpClient> crearSmtp = () => new SmtpClient
            {
                DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,
                PickupDirectoryLocation = carpetaCorreos
            };

            var historial = new HistorialNotificacionesMemoria();
            var encriptador = new AesEncriptador(AesEncriptador.GenerarClave());

            INotificador email = new EmailNotificador(crearSmtp, "no-responder@trabajoanual.local");
            INotificador sms = new SmsNotificador(Console.Out);
            INotificador whatsapp = new WhatsAppNotificador(Console.Out);

            try
            {
                Titulo("1. Envío base, sin funcionalidades extra");
                sms.Enviar(new Mensaje("+54 11 5555-0001", "Turno", "Tu turno es mañana a las 10."));
                whatsapp.Enviar(new Mensaje("+54 11 5555-0002", "Pedido", "Tu pedido está en camino."));

                Titulo("2. Mismos canales, decorados (sin tocar las clases base)");
                Console.WriteLine("  WhatsApp + encriptación + prioridad alta + historial:");
                // El orden importa: el mensaje atraviesa las capas de afuera hacia adentro.
                // Prioridad -> Encriptación -> Historial -> WhatsApp.
                // Historial va pegado al canal para registrar lo que realmente se envió
                // (ya encriptado y con prioridad), y solo si el envío no falló.
                INotificador whatsappSeguro =
                    new PrioridadDecorator(
                        new EncriptacionDecorator(
                            new HistorialDecorator(whatsapp, historial),
                            encriptador),
                        Prioridad.Alta);
                whatsappSeguro.Enviar(new Mensaje("+54 11 5555-0002", "Clave bancaria", "Tu clave temporal es 4815."));

                Console.WriteLine("  SMS + historial:");
                INotificador smsConHistorial = new HistorialDecorator(sms, historial);
                smsConHistorial.Enviar(new Mensaje("+54 11 5555-0001", "Recordatorio", "Mañana vence tu factura."));

                Titulo("3. Restablecimiento de contraseña por email (prioridad alta + historial)");
                INotificador emailRecuperacion =
                    new PrioridadDecorator(new HistorialDecorator(email, historial), Prioridad.Alta);
                var recuperacion = new RecuperacionPasswordBLL(emailRecuperacion, new CodigoRecuperacionMemoria());

                const string usuario = "alumno@ejemplo.com";
                recuperacion.SolicitarRestablecimiento(usuario);

                string eml = Directory.GetFiles(carpetaCorreos, "*.eml")
                                      .OrderByDescending(File.GetCreationTimeUtc)
                                      .First();
                string contenido = File.ReadAllText(eml);
                string codigo = Regex.Match(contenido, @"es: (\d{6})").Groups[1].Value;
                string prioridad = contenido.Split('\n').FirstOrDefault(l => l.StartsWith("X-Priority"))?.Trim();

                Console.WriteLine($"  Correo generado: {Path.GetFileName(eml)} ({prioridad})");
                Console.WriteLine($"  El usuario lee el código del correo: {codigo}");

                string incorrecto = ((int.Parse(codigo) + 1) % 1000000).ToString("D6");
                Console.WriteLine($"  Valida {incorrecto} (incorrecto): {recuperacion.ValidarCodigo(usuario, incorrecto)}");
                Console.WriteLine($"  Valida {codigo} (correcto):   {recuperacion.ValidarCodigo(usuario, codigo)}");
                Console.WriteLine($"  Reusa {codigo}:               {recuperacion.ValidarCodigo(usuario, codigo)}  (es de un solo uso)");

                Titulo("4. Historial de notificaciones (lo cargó HistorialDecorator)");
                foreach (RegistroNotificacion r in historial.ObtenerTodos())
                    Console.WriteLine($"  {r.Fecha:HH:mm:ss}  {r.Canal,-8} {r.Destinatario,-20} {r.Prioridad,-6} encriptado: {(r.Encriptado ? "sí" : "no")}");

                Titulo($"5. Bitácora de aspectos ({Path.GetFileName(ArchivoBitacora.Ruta)})");
                foreach (string linea in File.ReadAllLines(ArchivoBitacora.Ruta))
                    Console.WriteLine($"  {linea}");
            }
            finally
            {
                Directory.Delete(carpetaCorreos, recursive: true);
            }

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Titulo(string texto)
        {
            Console.WriteLine();
            Console.WriteLine(texto);
        }
    }
}
