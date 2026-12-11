using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace struct_Proxy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                ISujeto proxy = null;
                int opcionProxy = 0;

                //MENU PARA ELEGIR TIPO DE PROXY
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("Selecciona el tipo de proxy:");
                    Console.WriteLine("1. Proxy Dolares");
                    Console.WriteLine("2. Proxy Pesos");
                    Console.WriteLine("3. Salir del programa");
                    opcionProxy = Convert.ToInt32(Console.ReadLine());

                    if (opcionProxy == 1)
                    {
                        proxy = new ProxyDolares();
                        break;
                    }
                    else if (opcionProxy == 2)
                    {
                        proxy = new ProxyPesos();
                        break;
                    }
                    else if (opcionProxy == 3)
                    {
                        Console.WriteLine("Saliendo del programa.");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Opción inválida. Intente Nuevamente");
                    }
                }

                //MENU PARA OPERACIONES
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("Selecciona la operación:");
                    Console.WriteLine("1. Mostrar saldo actual");
                    Console.WriteLine("2. Mostrar previsión de saldo");
                    Console.WriteLine("3. Volver al menú principal");
                    int opcionOperacion = Convert.ToInt32(Console.ReadLine());

                    if (opcionOperacion == 1 || opcionOperacion == 2)
                    {
                        proxy.Peticion(opcionOperacion);
                    }
                    else if (opcionOperacion == 3)
                    {
                        Console.WriteLine("Volviendo al menú principal.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Opción inválida. Intente Nuevamente");
                    }
                    Console.ReadKey();
                }
            }
        }
    }
}
