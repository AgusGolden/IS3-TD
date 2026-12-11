namespace PruebasPatrones.P15_Interpreter.Domain
{
    // Expresiones No Terminales
    public class P15_Interpreter_SumaExpresion : P15_Interpreter_IExpresion
    {
        private readonly P15_Interpreter_IExpresion _izquierda;
        private readonly P15_Interpreter_IExpresion _derecha;
    
        public P15_Interpreter_SumaExpresion(P15_Interpreter_IExpresion izquierda, P15_Interpreter_IExpresion derecha)
        {
            _izquierda = izquierda;
            _derecha = derecha;
        }
    
        public int Interpretar()
        {
            return _izquierda.Interpretar() + _derecha.Interpretar();
        }
    }
}
