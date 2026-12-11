namespace Domain
{
    public class LineaPresupuesto
    {
        public LineaPresupuesto(string concepto, int cantidad, decimal precioUnitario)
        {
            Concepto = concepto;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
        }

        public string Concepto { get; }
        public int Cantidad { get; }
        public decimal PrecioUnitario { get; }
        public decimal Importe => Cantidad * PrecioUnitario;
    }
}
