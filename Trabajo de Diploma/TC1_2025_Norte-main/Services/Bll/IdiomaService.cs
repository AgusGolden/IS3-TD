using Services.Dal;
using Services.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Bll
{
    /// <summary>
    /// Servicio encargado de manejar la lógica de traducción.
    /// Implementa patrón Singleton y se comunica con el repositorio.
    /// </summary>
    public sealed class IdiomaService
    {
        private readonly static IdiomaService _instance = new IdiomaService();

        /// <summary>
        /// Instancia única del servicio de idioma.
        /// </summary>
        public static IdiomaService Current => _instance;

        private IdiomaService() { }

        /// <summary>
        /// Traduce una palabra usando el repositorio de idiomas.
        /// Si no se encuentra, registra la clave y devuelve el texto original.
        /// </summary>
        /// <param name="word">Palabra a traducir</param>
        /// <returns>Texto traducido o la palabra original si no existe</returns>
        public string Traducir(string word)
        {
            try
            {
                return IdiomaRepository.Current.Traducir(word);
            }
            catch (WordNotFoundException ex)
            {
                IdiomaRepository.Current.AgregarDataKey(word);
                Console.WriteLine(ex.Message);
                return word;
            }
        }
    }
}
