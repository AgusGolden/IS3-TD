using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Domain.Exceptions
{
    /// <summary>
    /// Excepción personalizada lanzada cuando no se encuentra
    /// una palabra en los archivos de traducción.
    /// Permite asociar un código propio y metadatos adicionales.
    /// </summary>
    internal class WordNotFoundException : Exception
    {
        /// <summary>
        /// Código de error propio para identificar la excepción.
        /// </summary>
        public int CodigoPersonalizado { get; }

        public WordNotFoundException() : base("Palabra no encontrada")
        {
            this.Source = "?";
            this.HelpLink = "?";
            this.CodigoPersonalizado = 10;

            // Ejemplo: aquí podría enviarse un correo de notificación.
        }
    }
}
