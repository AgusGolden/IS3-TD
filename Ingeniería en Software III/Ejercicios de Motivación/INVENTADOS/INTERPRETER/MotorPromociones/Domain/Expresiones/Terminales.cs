using System.Globalization;

namespace Domain.Expresiones
{
    // ===== TERMINAL EXPRESSIONS: hojas del árbol =====

    public sealed class Numero : IExpresion
    {
        public Numero(decimal valor) { Valor = valor; }
        public decimal Valor { get; }
        public object Interpretar(Contexto contexto) => Valor;
        public override string ToString() => Valor.ToString(CultureInfo.InvariantCulture);
    }

    public sealed class Texto : IExpresion
    {
        public Texto(string valor) { Valor = valor; }
        public string Valor { get; }
        public object Interpretar(Contexto contexto) => Valor;
        public override string ToString() => $"'{Valor}'";
    }

    public sealed class Variable : IExpresion
    {
        public Variable(string nombre) { Nombre = nombre; }
        public string Nombre { get; }
        public object Interpretar(Contexto contexto) => contexto.Valor(Nombre);
        public override string ToString() => Nombre;
    }
}
