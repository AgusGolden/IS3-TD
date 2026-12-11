using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace comp_State
{
    public class ParseadorAHexadecimal : IState
    {
        public void ManejarSolicitud(Parseador p)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(p.Texto);

            // Convertir los bytes a representación hexadecimal con espacios
            StringBuilder hex = new StringBuilder(bytes.Length * 3); // Espacio extra para los espacios
            foreach (byte b in bytes)
            {
                // Convertir cada byte a hexadecimal y agregar un espacio después
                hex.AppendFormat("{0:x2} ", b);
            }

            // Quitar el último espacio sobrante
            if (hex.Length > 0)
            {
                hex.Length--; // Remover el último espacio adicional
            }

            // Mostrar la cadena en hexadecimal
            Console.WriteLine(hex.ToString());
        }
    }
}
