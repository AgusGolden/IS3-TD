using PruebasPatrones.P02_AbstractFactory.Domain;

namespace PruebasPatrones.P02_AbstractFactory.Domain
{
    // Abstract Products
    public interface P02_AbstractFactory_IClienteRepository
    {
        void Guardar(P02_AbstractFactory_Cliente cliente);
    }
}
