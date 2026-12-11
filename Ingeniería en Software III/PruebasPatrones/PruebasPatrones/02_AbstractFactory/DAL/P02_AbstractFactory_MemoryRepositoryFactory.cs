using System;
using System.Collections.Generic;
using PruebasPatrones.P02_AbstractFactory.Domain;

namespace PruebasPatrones.P02_AbstractFactory.DAL
{
    public class P02_AbstractFactory_MemoryRepositoryFactory : P02_AbstractFactory_IRepositoryFactory
    {
        public P02_AbstractFactory_IClienteRepository CrearClienteRepository() { return new P02_AbstractFactory_MemoryClienteRepository(); }
        public P02_AbstractFactory_IPedidoRepository CrearPedidoRepository() { return new P02_AbstractFactory_MemoryPedidoRepository(); }
    }
}
