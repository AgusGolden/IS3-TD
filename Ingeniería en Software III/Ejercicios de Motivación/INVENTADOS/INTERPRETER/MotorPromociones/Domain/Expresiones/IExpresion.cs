namespace Domain.Expresiones
{
    /// <summary>
    /// ABSTRACT EXPRESSION: cada nodo del árbol sabe interpretarse a sí mismo en un contexto.
    /// Devuelve decimal, string, bool o un conjunto de strings, según el nodo.
    /// </summary>
    public interface IExpresion
    {
        object Interpretar(Contexto contexto);
    }
}
