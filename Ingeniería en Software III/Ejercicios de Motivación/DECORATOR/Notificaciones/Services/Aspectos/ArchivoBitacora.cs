using System;
using System.IO;

namespace Services.Aspectos
{
    /// <summary>
    /// Archivo de bitácora compartido por los aspectos. Un aspecto no recibe
    /// dependencias por constructor, por eso el destino se configura acá.
    /// </summary>
    public static class ArchivoBitacora
    {
        private static readonly object Candado = new object();

        public static string Ruta { get; set; } =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bitacora.log");

        public static void Escribir(string linea)
        {
            lock (Candado)
            {
                File.AppendAllText(Ruta, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}  {linea}{Environment.NewLine}");
            }
        }

        public static void Reiniciar()
        {
            lock (Candado)
            {
                if (File.Exists(Ruta))
                    File.Delete(Ruta);
            }
        }
    }
}
