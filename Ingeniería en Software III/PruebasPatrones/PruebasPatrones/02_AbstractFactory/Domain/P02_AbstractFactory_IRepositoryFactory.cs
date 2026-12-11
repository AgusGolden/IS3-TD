using PruebasPatrones.P02_AbstractFactory.Domain;

namespace PruebasPatrones.P02_AbstractFactory.Domain
{
    // Abstract Factory: crea una familia coherente de repositorios
    public interface P02_AbstractFactory_IRepositoryFactory
    {
        P02_AbstractFactory_IClienteRepository CrearClienteRepository();
        P02_AbstractFactory_IPedidoRepository CrearPedidoRepository();
    }
}
