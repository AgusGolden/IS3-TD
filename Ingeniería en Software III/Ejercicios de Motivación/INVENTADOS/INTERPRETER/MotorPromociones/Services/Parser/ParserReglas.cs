using System;
using System.Collections.Generic;
using System.Globalization;
using Domain.Expresiones;

namespace Services.Parser
{
    /// <summary>
    /// Parser descendente recursivo: arma el ÁRBOL de expresiones que después se interpreta.
    /// (GoF aclara que el parseo no es parte del patrón Interpreter: el patrón empieza con el árbol armado.)
    ///
    /// Gramática (de menor a mayor precedencia):
    ///   expresion   := o
    ///   o           := y ( 'O' y )*
    ///   y           := negacion ( 'Y' negacion )*
    ///   negacion    := 'NO' negacion | comparacion
    ///   comparacion := termino ( OPERADOR termino | 'INCLUYE' termino )?
    ///   termino     := NUMERO | 'texto' | VARIABLE | '(' expresion ')'
    /// </summary>
    public class ParserReglas
    {
        private readonly ISet<string> _variablesConocidas;
        private List<Token> _tokens;
        private int _pos;

        public ParserReglas(IEnumerable<string> variablesConocidas)
        {
            _variablesConocidas = new HashSet<string>(variablesConocidas, StringComparer.OrdinalIgnoreCase);
        }

        public IExpresion Parsear(string texto)
        {
            _tokens = Lexer.Tokenizar(texto);
            _pos = 0;
            if (Actual.Tipo == TipoToken.Fin)
                throw new ErrorSintaxis("la condición está vacía", 0);

            IExpresion e = ParsearO();
            if (Actual.Tipo != TipoToken.Fin)
                throw new ErrorSintaxis($"sobra {Actual}", Actual.Posicion);
            return e;
        }

        private Token Actual => _tokens[_pos];

        private Token Consumir() => _tokens[_pos++];

        private IExpresion ParsearO()
        {
            IExpresion e = ParsearY();
            while (Actual.Tipo == TipoToken.O)
            {
                Consumir();
                e = new O(e, ParsearY());
            }
            return e;
        }

        private IExpresion ParsearY()
        {
            IExpresion e = ParsearNegacion();
            while (Actual.Tipo == TipoToken.Y)
            {
                Consumir();
                e = new Y(e, ParsearNegacion());
            }
            return e;
        }

        private IExpresion ParsearNegacion()
        {
            if (Actual.Tipo != TipoToken.No)
                return ParsearComparacion();
            Consumir();
            return new No(ParsearNegacion());
        }

        private IExpresion ParsearComparacion()
        {
            IExpresion izquierda = ParsearTermino();
            if (Actual.Tipo == TipoToken.Operador)
            {
                string op = Consumir().Valor;
                return new Comparacion(izquierda, op, ParsearTermino());
            }
            if (Actual.Tipo == TipoToken.Incluye)
            {
                Consumir();
                return new Incluye(izquierda, ParsearTermino());
            }
            return izquierda;
        }

        private IExpresion ParsearTermino()
        {
            Token t = Consumir();
            switch (t.Tipo)
            {
                case TipoToken.Numero:
                    if (!decimal.TryParse(t.Valor, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal n))
                        throw new ErrorSintaxis($"número inválido '{t.Valor}'", t.Posicion);
                    return new Numero(n);
                case TipoToken.Texto:
                    return new Texto(t.Valor);
                case TipoToken.Identificador:
                    if (!_variablesConocidas.Contains(t.Valor))
                        throw new ErrorSintaxis($"variable desconocida '{t.Valor}'", t.Posicion);
                    return new Variable(t.Valor);
                case TipoToken.ParentesisAbre:
                    IExpresion e = ParsearO();
                    if (Actual.Tipo != TipoToken.ParentesisCierra)
                        throw new ErrorSintaxis($"se esperaba ')' y vino {Actual}", Actual.Posicion);
                    Consumir();
                    return e;
                default:
                    throw new ErrorSintaxis($"se esperaba un valor y vino {t}", t.Posicion);
            }
        }
    }
}
