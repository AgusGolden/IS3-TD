namespace PruebasPatrones.P15_Interpreter.Domain
{
    // Expresión Terminal
    public class P15_Interpreter_NumeroExpresion : P15_Interpreter_IExpresion
    {
        private readonly int _valor;
    
        public P15_Interpreter_NumeroExpresion(int valor)
        {
            _valor = valor;
        }
    
        public int Interpretar()
        {
            return _valor;
        }
    }
}
