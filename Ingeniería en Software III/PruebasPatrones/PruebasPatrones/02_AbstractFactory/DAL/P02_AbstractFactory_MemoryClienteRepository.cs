using System;
using System.Collections.Generic;
using PruebasPatrones.P02_AbstractFactory.Domain;

namespace PruebasPatrones.P02_AbstractFactory.DAL
{
    // Familia concreta 1: los repositorios guardan los objetos en memoria.
    public class P02_AbstractFactory_MemoryClienteRepository : P02_AbstractFactory_IClienteRepository
    {
        private readonly List<P02_AbstractFactory_Cliente> _tabla = new List<P02_AbstractFactory_Cliente>();
        public void Guardar(P02_AbstractFactory_Cliente cliente)
        {
            _tabla.Add(cliente);
            Console.WriteLine($"[DAL - Memoria] Cliente '{cliente.Nombre}' guardado en lista en RAM.");
        }
    }
}
