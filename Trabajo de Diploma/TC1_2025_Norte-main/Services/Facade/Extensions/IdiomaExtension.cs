using Services.Bll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Facade.Extensions
{
    /// <summary>
    /// Clase de extensión para la clase string.
    /// Permite traducir cualquier cadena de texto
    /// mediante el método de extensión Traducir().
    /// </summary>
    public static class IdiomaExtension
    {
        /// <summary>
        /// Traduce la palabra indicada utilizando el IdiomaService.
        /// </summary>
        /// <param name="word">Texto a traducir</param>
        /// <returns>La traducción encontrada o el texto original si no existe</returns>
        public static string Traducir(this string word)
        {
            return IdiomaService.Current.Traducir(word);
        }
    }
}
