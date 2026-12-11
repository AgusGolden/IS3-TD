using System;
using System.Collections.Generic;
using PruebasPatrones.P02_AbstractFactory.Domain;

namespace PruebasPatrones.P02_AbstractFactory.DAL
{
    public class P02_AbstractFactory_MemoryPedidoRepository : P02_AbstractFactory_IPedidoRepository
    {
        private readonly List<P02_AbstractFactory_Pedido> _tabla = new List<P02_AbstractFactory_Pedido>();
        public void Guardar(P02_AbstractFactory_Pedido pedido)
        {
            _tabla.Add(pedido);
            Console.WriteLine($"[DAL - Memoria] Pedido '{pedido.Descripcion}' guardado en lista en RAM.");
        }
    }
}
