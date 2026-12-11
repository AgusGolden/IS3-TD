using System;

namespace Domain
{
    public class Venta
    {
        public Venta(DateTime fecha, string vendedor, string codigoProducto, int cantidad, decimal precioUnitario)
        {
            if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser positiva.");
            Fecha = fecha;
            Vendedor = vendedor;
            CodigoProducto = codigoProducto;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
        }

        public DateTime Fecha { get; }
        public string Vendedor { get; }
        public string CodigoProducto { get; }
        public int Cantidad { get; }
        public decimal PrecioUnitario { get; }
        public decimal Importe => Cantidad * PrecioUnitario;
    }
}
