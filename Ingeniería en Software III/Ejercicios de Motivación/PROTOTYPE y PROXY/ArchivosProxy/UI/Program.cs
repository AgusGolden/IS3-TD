using System;
using System.IO;
using System.Text;
using BLL;
using DAL;
using Domain;

namespace UI
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            string carpeta = Path.Combine(Path.GetTempPath(), "ArchivosProxyDemo");
            IGestorArchivos real = new GestorArchivosDisco(carpeta);

            var admin = new Usuario("Admin", Permiso.Todos);
            var editor = new Usuario("Editor", Permiso.Lectura | Permiso.Escritura);
            var invitado = new Usuario("Invitado", Permiso.Lectura);

            try
            {
                // El admin deja preparado un archivo para la prueba.
                new GestorArchivosProxy(real, admin).Escribir("informe.txt", "Versión inicial");

                foreach (Usuario usuario in new[] { invitado, editor, admin })
                {
                    Console.WriteLine();
                    Console.WriteLine($"> {usuario.Nombre} (permisos: {usuario.Permisos})");

                    // La UI recibe un IGestorArchivos: no sabe que es un proxy.
                    IGestorArchivos gestor = new GestorArchivosProxy(real, usuario);
                    Intentar("Leer", () => Console.WriteLine($"  Leer      OK: \"{gestor.Leer("informe.txt")}\""));
                    Intentar("Escribir", () =>
                    {
                        gestor.Escribir("informe.txt", $"Editado por {usuario.Nombre}");
                        Console.WriteLine("  Escribir  OK");
                    });
                    Intentar("Eliminar", () =>
                    {
                        gestor.Eliminar("informe.txt");
                        Console.WriteLine("  Eliminar  OK");
                    });
                }
            }
            finally
            {
                if (Directory.Exists(carpeta))
                    Directory.Delete(carpeta, recursive: true);
            }

            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        private static void Intentar(string operacion, Action accion)
        {
            try
            {
                accion();
            }
            catch (AccesoDenegadoException ex)
            {
                Console.WriteLine($"  {operacion,-9} DENEGADO: {ex.Message}");
            }
        }
    }
}
