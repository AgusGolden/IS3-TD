using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace comp_ChainOfResponsability
{
    public class FiltroEspeciales : Filtrador
    {
        public override void Filtrar(string texto)
        {
            bool contieneNoAlfanumericos = Regex.IsMatch(texto, "[^a-zA-Z0-9]");
            if (contieneNoAlfanumericos)
            {
                Console.WriteLine("El texto ingresado contiene texto NO alfanumerico");
            }
            else
            {
                proxFiltro.Filtrar(texto);
            }
        }
    }
}
