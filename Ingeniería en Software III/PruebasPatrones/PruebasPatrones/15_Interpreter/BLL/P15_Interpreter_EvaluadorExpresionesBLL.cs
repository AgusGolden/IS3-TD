using PruebasPatrones.P15_Interpreter.Domain;

namespace PruebasPatrones.P15_Interpreter.BLL
{
    public class P15_Interpreter_EvaluadorExpresionesBLL
    {
        // Interpreta expresiones simples separadas por espacios, ej: "10 + 5 - 3"
        public int Evaluar(string formula)
        {
            if (string.IsNullOrWhiteSpace(formula))
                throw new System.ArgumentException("La expresión no puede estar vacía.", nameof(formula));
            string[] tokens = System.Text.RegularExpressions.Regex.Split(formula.Trim(), @"\s+");
            if (tokens.Length % 2 == 0)
                throw new System.FormatException("La expresión debe alternar números y operadores.");
            P15_Interpreter_IExpresion acumulador = new P15_Interpreter_NumeroExpresion(LeerNumero(tokens[0]));
    
            for (int i = 1; i < tokens.Length; i += 2)
            {
                string operador = tokens[i];
                P15_Interpreter_IExpresion derecho = new P15_Interpreter_NumeroExpresion(LeerNumero(tokens[i + 1]));
    
                if (operador == "+")
                    acumulador = new P15_Interpreter_SumaExpresion(acumulador, derecho);
                else if (operador == "-")
                    acumulador = new P15_Interpreter_RestaExpresion(acumulador, derecho);
                else
                    throw new System.FormatException("Operador no soportado: " + operador);
            }
    
            return acumulador.Interpretar();
        }
    
        private static int LeerNumero(string token)
        {
            int numero;
            if (!int.TryParse(token, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out numero))
                throw new System.FormatException("Número inválido: " + token);
            return numero;
        }
    }
}
