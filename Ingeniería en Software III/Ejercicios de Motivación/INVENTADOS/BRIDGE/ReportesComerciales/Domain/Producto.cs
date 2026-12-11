namespace Domain
{
    public class Producto
    {
        public Producto(string codigo, string nombre, int stock, int stockMinimo, decimal costo)
        {
            Codigo = codigo;
            Nombre = nombre;
            Stock = stock;
            StockMinimo = stockMinimo;
            Costo = costo;
        }

        public string Codigo { get; }
        public string Nombre { get; }
        public int Stock { get; }
        public int StockMinimo { get; }
        public decimal Costo { get; }

        public bool EsCritico => Stock <= StockMinimo;

        /// <summary>Se repone hasta el doble del mínimo.</summary>
        public int UnidadesAReponer => EsCritico ? StockMinimo * 2 - Stock : 0;
    }
}
