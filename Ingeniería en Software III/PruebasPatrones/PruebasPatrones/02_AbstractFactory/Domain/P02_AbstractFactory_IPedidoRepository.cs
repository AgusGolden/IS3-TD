using PruebasPatrones.P02_AbstractFactory.Domain;

namespace PruebasPatrones.P02_AbstractFactory.Domain
{
    public interface P02_AbstractFactory_IPedidoRepository
    {
        void Guardar(P02_AbstractFactory_Pedido pedido);
    }
}
