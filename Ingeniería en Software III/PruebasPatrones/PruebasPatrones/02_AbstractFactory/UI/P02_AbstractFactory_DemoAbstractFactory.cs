using System;
using PruebasPatrones.P02_AbstractFactory.BLL;
using PruebasPatrones.P02_AbstractFactory.DAL;
using PruebasPatrones.P02_AbstractFactory.Domain;

namespace PruebasPatrones.P02_AbstractFactory.UI
{
    public static class P02_AbstractFactory_DemoAbstractFactory
    {
        public static void Ejecutar()
        {
            // Punto de entrada de la demo: prepara los participantes y muestra el comportamiento del patrón.
            Console.WriteLine("=== 02. ABSTRACT FACTORY (Creacional) ===");
    
            var cliente = new P02_AbstractFactory_Cliente { Id = 1, Nombre = "Mateo" };
            var pedido = new P02_AbstractFactory_Pedido { Id = 100, ClienteId = 1, Descripcion = "Cambio de pantalla" };
    
            // La UI actúa como punto de composición: elige la familia concreta y la inyecta.
            Console.WriteLine("-- Usando familia Memoria --");
            var bllMemoria = new P02_AbstractFactory_GestionPedidosBLL(new P02_AbstractFactory_MemoryRepositoryFactory());
            bllMemoria.RegistrarClienteYPedido(cliente, pedido);
    
            Console.WriteLine("-- Cambiando a familia SQL Server --");
            var bllSql = new P02_AbstractFactory_GestionPedidosBLL(new P02_AbstractFactory_SqlRepositoryFactory());
            bllSql.RegistrarClienteYPedido(cliente, pedido);
        }
    }
}
