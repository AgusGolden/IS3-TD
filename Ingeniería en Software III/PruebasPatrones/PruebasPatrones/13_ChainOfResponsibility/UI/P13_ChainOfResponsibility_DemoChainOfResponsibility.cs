using System;
using PruebasPatrones.P13_ChainOfResponsibility.BLL;
using PruebasPatrones.P13_ChainOfResponsibility.Domain;

namespace PruebasPatrones.P13_ChainOfResponsibility.UI
{
    public static class P13_ChainOfResponsibility_DemoChainOfResponsibility
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 13. CHAIN OF RESPONSIBILITY (Comportamiento) ===");
    
            var evaluador = new P13_ChainOfResponsibility_EvaluadorPrestamoBLL();
            var cliente = new P13_ChainOfResponsibility_Cliente { Nombre = "Carlos Ruiz" };
    
            Console.WriteLine(evaluador.Evaluar(new P13_ChainOfResponsibility_Prestamo { Cliente = cliente, MontoSolicitado = 80000m }));
            Console.WriteLine(evaluador.Evaluar(new P13_ChainOfResponsibility_Prestamo { Cliente = cliente, MontoSolicitado = 250000m }));
            Console.WriteLine(evaluador.Evaluar(new P13_ChainOfResponsibility_Prestamo { Cliente = cliente, MontoSolicitado = 750000m }));
            Console.WriteLine(evaluador.Evaluar(new P13_ChainOfResponsibility_Prestamo { Cliente = cliente, MontoSolicitado = 2500000m }));
        }
    }
}
