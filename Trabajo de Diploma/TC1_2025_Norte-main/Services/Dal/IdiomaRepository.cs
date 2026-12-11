using Services.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Services.Dal
{
    /// <summary>
    /// Repositorio encargado de acceder a los archivos de traducción.
    /// Implementa patrón Singleton para mantener una única instancia.
    /// </summary>
    public sealed class IdiomaRepository
    {
        #region Singleton
        private readonly static IdiomaRepository _instance = new IdiomaRepository();

        /// <summary>
        /// Instancia única del repositorio de idioma.
        /// </summary>
        public static IdiomaRepository Current => _instance;

        private IdiomaRepository() { }
        #endregion

        private static string folderPath = ConfigurationManager.AppSettings["IdiomaFolderPath"];
        private static string fileName = ConfigurationManager.AppSettings["IdiomaFileName"];
        private static string path = default;

        static IdiomaRepository()
        {
            path = Path.Combine(folderPath, fileName);
        }

        /// <summary>
        /// Traduce una palabra según la cultura actual del hilo.
        /// Busca en el archivo correspondiente la clave y devuelve el valor.
        /// </summary>
        /// <param name="word">Palabra a traducir</param>
        /// <returns>Texto traducido</returns>
        /// <exception cref="WordNotFoundException">Si la palabra no existe en el archivo</exception>
        public string Traducir(string word)
        {
            try
            {
                string cultura = Thread.CurrentThread.CurrentCulture.Name;
                string localPath = $"{path}.{cultura}";

                using (StreamReader sr = new StreamReader(localPath))
                {
                    while (!sr.EndOfStream)
                    {
                        string line = sr.ReadLine();
                        string[] strings = line.Split('=');
                        string key = strings[0];
                        string value = strings[1];

                        if (key.ToLower() == word.ToLower())
                        {
                            return value;
                        }
                    }
                }
                throw new WordNotFoundException();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Agrega una nueva clave al archivo de traducción (pendiente de implementación).
        /// </summary>
        /// <param name="key">Clave a registrar</param>
        public void AgregarDataKey(string key)
        {
            // Implementación pendiente
        }
    }
}
