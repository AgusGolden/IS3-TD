using System;
using System.Collections.Generic;
using PruebasPatrones.P02_AbstractFactory.Domain;

namespace PruebasPatrones.P02_AbstractFactory.DAL
{
    // Familia concreta 2: se simula SQL imprimiendo la operación; no hay conexión real.
    public class P02_AbstractFactory_SqlClienteRepository : P02_AbstractFactory_IClienteRepository
    {
        public void Guardar(P02_AbstractFactory_Cliente cliente)
        {
            Console.WriteLine($"[DAL - SQL Server] EXEC sp_Cliente_Insert @Nombre='{cliente.Nombre}'");
        }
    }
}
