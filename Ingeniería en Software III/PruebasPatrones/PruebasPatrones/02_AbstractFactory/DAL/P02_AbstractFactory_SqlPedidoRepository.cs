using System;
using System.Collections.Generic;
using PruebasPatrones.P02_AbstractFactory.Domain;

namespace PruebasPatrones.P02_AbstractFactory.DAL
{
    public class P02_AbstractFactory_SqlPedidoRepository : P02_AbstractFactory_IPedidoRepository
    {
        public void Guardar(P02_AbstractFactory_Pedido pedido)
        {
            Console.WriteLine($"[DAL - SQL Server] EXEC sp_Pedido_Insert @Desc='{pedido.Descripcion}'");
        }
    }
}
