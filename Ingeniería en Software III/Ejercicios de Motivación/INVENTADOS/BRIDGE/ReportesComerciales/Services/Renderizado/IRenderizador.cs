namespace Services.Renderizado
{
    /// <summary>
    /// IMPLEMENTOR del Bridge: operaciones PRIMITIVAS de salida. No sabe nada de ventas ni de stock.
    /// Recibe los valores con su tipo (no ya formateados): cada formato decide cómo escribir un
    /// número o una moneda (el CSV, por ejemplo, la deja sin símbolo para que se pueda calcular).
    /// </summary>
    public interface IRenderizador
    {
        string Extension { get; }
        void Iniciar(string titulo);
        void Nota(string texto);
        void Tabla(Columna[] columnas);
        void Fila(object[] valores);
        void Total(string etiqueta, object valor, TipoDato tipo);
        string Finalizar();
    }
}
