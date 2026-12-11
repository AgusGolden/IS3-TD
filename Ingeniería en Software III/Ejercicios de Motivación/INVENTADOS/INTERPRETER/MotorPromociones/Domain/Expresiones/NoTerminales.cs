using System;
using System.Collections.Generic;

namespace Domain.Expresiones
{
    // ===== NONTERMINAL EXPRESSIONS: combinan otras expresiones =====

    public sealed class Y : IExpresion
    {
        public Y(IExpresion izquierda, IExpresion derecha) { Izquierda = izquierda; Derecha = derecha; }
        public IExpresion Izquierda { get; }
        public IExpresion Derecha { get; }

        // Cortocircuito: si la izquierda es falsa, la derecha no se evalúa.
        public object Interpretar(Contexto c) => Bool.De(Izquierda, c) && Bool.De(Derecha, c);
        public override string ToString() => $"({Izquierda} Y {Derecha})";
    }

    public sealed class O : IExpresion
    {
        public O(IExpresion izquierda, IExpresion derecha) { Izquierda = izquierda; Derecha = derecha; }
        public IExpresion Izquierda { get; }
        public IExpresion Derecha { get; }

        public object Interpretar(Contexto c) => Bool.De(Izquierda, c) || Bool.De(Derecha, c);
        public override string ToString() => $"({Izquierda} O {Derecha})";
    }

    public sealed class No : IExpresion
    {
        public No(IExpresion operando) { Operando = operando; }
        public IExpresion Operando { get; }

        public object Interpretar(Contexto c) => !Bool.De(Operando, c);
        public override string ToString() => $"NO {Operando}";
    }

    public sealed class Comparacion : IExpresion
    {
        public Comparacion(IExpresion izquierda, string operador, IExpresion derecha)
        {
            if (Array.IndexOf(new[] { "=", "!=", ">", ">=", "<", "<=" }, operador) < 0)
                throw new ArgumentException($"Operador desconocido: {operador}");
            Izquierda = izquierda;
            Operador = operador;
            Derecha = derecha;
        }

        public IExpresion Izquierda { get; }
        public string Operador { get; }
        public IExpresion Derecha { get; }

        public object Interpretar(Contexto c)
        {
            object a = Izquierda.Interpretar(c);
            object b = Derecha.Interpretar(c);

            if (a is decimal x && b is decimal y)
                return Comparar(x.CompareTo(y));
            if (a is string s && b is string t)
            {
                if (Operador != "=" && Operador != "!=")
                    throw new ErrorEvaluacion($"'{Operador}' no se puede usar con textos ({this})");
                return Comparar(string.Compare(s, t, StringComparison.OrdinalIgnoreCase));
            }
            if (a is bool p && b is bool q && (Operador == "=" || Operador == "!="))
                return Comparar(p == q ? 0 : 1);

            throw new ErrorEvaluacion($"no se puede comparar {Tipo.Nombre(a)} con {Tipo.Nombre(b)} ({this})");
        }

        private bool Comparar(int r)
        {
            switch (Operador)
            {
                case "=": return r == 0;
                case "!=": return r != 0;
                case ">": return r > 0;
                case ">=": return r >= 0;
                case "<": return r < 0;
                default: return r <= 0;
            }
        }

        public override string ToString() => $"{Izquierda} {Operador} {Derecha}";
    }

    /// <summary>conjunto INCLUYE 'valor': por ejemplo, categorias INCLUYE 'bebidas'.</summary>
    public sealed class Incluye : IExpresion
    {
        public Incluye(IExpresion conjunto, IExpresion elemento) { Conjunto = conjunto; Elemento = elemento; }
        public IExpresion Conjunto { get; }
        public IExpresion Elemento { get; }

        public object Interpretar(Contexto c)
        {
            if (!(Conjunto.Interpretar(c) is ISet<string> conjunto))
                throw new ErrorEvaluacion($"'{Conjunto}' no es un conjunto: INCLUYE no se puede usar");
            if (!(Elemento.Interpretar(c) is string elemento))
                throw new ErrorEvaluacion($"INCLUYE espera un texto a la derecha ({this})");
            return conjunto.Contains(elemento);
        }

        public override string ToString() => $"{Conjunto} INCLUYE {Elemento}";
    }

    internal static class Bool
    {
        public static bool De(IExpresion e, Contexto c)
        {
            object v = e.Interpretar(c);
            if (v is bool b) return b;
            throw new ErrorEvaluacion($"'{e}' no es verdadero/falso (es {Tipo.Nombre(v)})");
        }
    }

    internal static class Tipo
    {
        public static string Nombre(object v)
            => v is decimal ? "un número" : v is string ? "un texto" : v is bool ? "un verdadero/falso" : v is ISet<string> ? "un conjunto" : "un valor desconocido";
    }
}
