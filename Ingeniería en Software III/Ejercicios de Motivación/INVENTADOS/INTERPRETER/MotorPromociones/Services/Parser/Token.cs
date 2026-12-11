namespace Services.Parser
{
    internal enum TipoToken
    {
        Numero,
        Texto,
        Identificador,
        Operador,
        ParentesisAbre,
        ParentesisCierra,
        Y,
        O,
        No,
        Incluye,
        Fin
    }

    internal sealed class Token
    {
        public Token(TipoToken tipo, string valor, int posicion)
        {
            Tipo = tipo;
            Valor = valor;
            Posicion = posicion;
        }

        public TipoToken Tipo { get; }
        public string Valor { get; }
        public int Posicion { get; }

        public override string ToString() => Tipo == TipoToken.Fin ? "el final" : $"'{Valor}'";
    }
}
