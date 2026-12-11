using System;
using System.Collections.Generic;

namespace Services.Parser
{
    /// <summary>Convierte el texto de la regla en tokens.</summary>
    internal static class Lexer
    {
        public static List<Token> Tokenizar(string texto)
        {
            var tokens = new List<Token>();
            int i = 0;
            texto = texto ?? string.Empty;

            while (i < texto.Length)
            {
                char c = texto[i];
                if (char.IsWhiteSpace(c)) { i++; continue; }

                int inicio = i;
                if (char.IsDigit(c))
                {
                    while (i < texto.Length && (char.IsDigit(texto[i]) || texto[i] == '.')) i++;
                    tokens.Add(new Token(TipoToken.Numero, texto.Substring(inicio, i - inicio), inicio));
                }
                else if (c == '\'')
                {
                    int cierre = texto.IndexOf('\'', i + 1);
                    if (cierre < 0) throw new ErrorSintaxis("falta cerrar la comilla", inicio);
                    tokens.Add(new Token(TipoToken.Texto, texto.Substring(i + 1, cierre - i - 1), inicio));
                    i = cierre + 1;
                }
                else if (char.IsLetter(c) || c == '_')
                {
                    while (i < texto.Length && (char.IsLetterOrDigit(texto[i]) || texto[i] == '_')) i++;
                    string palabra = texto.Substring(inicio, i - inicio);
                    tokens.Add(new Token(PalabraReservada(palabra), palabra, inicio));
                }
                else if (c == '(' || c == ')')
                {
                    tokens.Add(new Token(c == '(' ? TipoToken.ParentesisAbre : TipoToken.ParentesisCierra, c.ToString(), inicio));
                    i++;
                }
                else if ("=!<>".IndexOf(c) >= 0)
                {
                    i++;
                    if (i < texto.Length && texto[i] == '=') i++;
                    string op = texto.Substring(inicio, i - inicio);
                    if (op == "!") throw new ErrorSintaxis("operador '!' incompleto (¿quiso decir '!='?)", inicio);
                    tokens.Add(new Token(TipoToken.Operador, op, inicio));
                }
                else
                {
                    throw new ErrorSintaxis($"carácter inesperado '{c}'", inicio);
                }
            }
            tokens.Add(new Token(TipoToken.Fin, string.Empty, texto.Length));
            return tokens;
        }

        private static TipoToken PalabraReservada(string palabra)
        {
            switch (palabra.ToUpperInvariant())
            {
                case "Y": return TipoToken.Y;
                case "O": return TipoToken.O;
                case "NO": return TipoToken.No;
                case "INCLUYE": return TipoToken.Incluye;
                default: return TipoToken.Identificador;
            }
        }
    }
}
