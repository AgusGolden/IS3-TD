using System;
using PruebasPatrones.P15_Interpreter.BLL;

namespace PruebasPatrones.P15_Interpreter.UI
{
    public static class P15_Interpreter_DemoInterpreter
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 15. INTERPRETER (Comportamiento) ===");
    
            var evaluador = new P15_Interpreter_EvaluadorExpresionesBLL();
            string formula = "20 + 15 - 8 + 3";
            int resultado = evaluador.Evaluar(formula);
    
            Console.WriteLine($"Expresión '{formula}' = {resultado}");
        }
    }
}
