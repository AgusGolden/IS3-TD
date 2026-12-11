using System;
using System.IO;
using Domain;

namespace DAL
{
    /// <summary>
    /// Real Subject: opera sobre archivos de verdad dentro de una carpeta raíz.
    /// No sabe nada de usuarios ni permisos; eso lo agrega el proxy sin tocar esta clase.
    /// </summary>
    public class GestorArchivosDisco : IGestorArchivos
    {
        private readonly string _carpetaRaiz;

        public GestorArchivosDisco(string carpetaRaiz)
        {
            if (string.IsNullOrWhiteSpace(carpetaRaiz))
                throw new ArgumentException("La carpeta raíz es obligatoria.", nameof(carpetaRaiz));

            _carpetaRaiz = Path.GetFullPath(carpetaRaiz);
            Directory.CreateDirectory(_carpetaRaiz);
        }

        public string Leer(string nombreArchivo)
        {
            string ruta = Resolver(nombreArchivo);
            if (!File.Exists(ruta))
                throw new FileNotFoundException($"No existe el archivo \"{nombreArchivo}\".", nombreArchivo);
            return File.ReadAllText(ruta);
        }

        public void Escribir(string nombreArchivo, string contenido)
            => File.WriteAllText(Resolver(nombreArchivo), contenido ?? string.Empty);

        public void Eliminar(string nombreArchivo)
        {
            string ruta = Resolver(nombreArchivo);
            if (!File.Exists(ruta))
                throw new FileNotFoundException($"No existe el archivo \"{nombreArchivo}\".", nombreArchivo);
            File.Delete(ruta);
        }

        /// <summary>Evita que un nombre como "..\..\algo" se salga de la carpeta raíz.</summary>
        private string Resolver(string nombreArchivo)
        {
            if (string.IsNullOrWhiteSpace(nombreArchivo))
                throw new ArgumentException("El nombre de archivo es obligatorio.", nameof(nombreArchivo));

            string ruta = Path.GetFullPath(Path.Combine(_carpetaRaiz, nombreArchivo));
            if (!ruta.StartsWith(_carpetaRaiz + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"\"{nombreArchivo}\" queda fuera de la carpeta permitida.", nameof(nombreArchivo));

            return ruta;
        }
    }
}
