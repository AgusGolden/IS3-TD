using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace comp_ChainOfResponsability
{
    public class FiltroNumeros : Filtrador
    {
        public override void Filtrar(string texto)
        {
            bool contieneNoAlfanumericos = Regex.IsMatch(texto, @"\d");
            if (contieneNoAlfanumericos)
            {
                Console.WriteLine("El texto ingresado contiene numeros");
            }
            else
            {
                proxFiltro.Filtrar(texto);
            }
        }
    }
}
