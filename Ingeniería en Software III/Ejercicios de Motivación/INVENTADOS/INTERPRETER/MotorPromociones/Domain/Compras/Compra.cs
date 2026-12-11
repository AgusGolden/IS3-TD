using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Compras
{
    public class ItemCompra
    {
        public ItemCompra(string producto, string categoria, decimal precioUnitario, int cantidad)
        {
            if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser positiva.");
            Producto = producto;
            Categoria = categoria;
            PrecioUnitario = precioUnitario;
            Cantidad = cantidad;
        }

        public string Producto { get; }
        public string Categoria { get; }
        public decimal PrecioUnitario { get; }
        public int Cantidad { get; }
        public decimal Subtotal => PrecioUnitario * Cantidad;
    }

    public class Compra
    {
        public Compra(string cliente, bool esSocio, string provincia, string medioPago, DateTime fecha, params ItemCompra[] items)
        {
            Cliente = cliente;
            EsSocio = esSocio;
            Provincia = provincia;
            MedioPago = medioPago;
            Fecha = fecha;
            Items = items.ToList().AsReadOnly();
        }

        public string Cliente { get; }
        public bool EsSocio { get; }
        public string Provincia { get; }
        public string MedioPago { get; }
        public DateTime Fecha { get; }
        public IReadOnlyList<ItemCompra> Items { get; }
        public decimal Total => Items.Sum(i => i.Subtotal);
    }
}
