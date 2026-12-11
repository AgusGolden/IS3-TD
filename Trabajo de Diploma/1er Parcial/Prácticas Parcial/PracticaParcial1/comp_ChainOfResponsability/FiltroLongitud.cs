using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace comp_ChainOfResponsability
{
    public class FiltroLongitud : Filtrador
    {

        public override void Filtrar(string texto)
        {
            bool contieneNoAlfanumericos = texto.Length > 10;
            if (contieneNoAlfanumericos)
            {
                Console.WriteLine("El texto ingresado contiene mas de 10 caracteres");
            }
            else
            {
                Console.WriteLine("El texto ingresado cumple con todos los requisitos!");
            }
        }
    }
}
