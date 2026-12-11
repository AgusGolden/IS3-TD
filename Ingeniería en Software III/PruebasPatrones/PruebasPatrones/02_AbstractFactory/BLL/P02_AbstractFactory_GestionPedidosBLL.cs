using PruebasPatrones.P02_AbstractFactory.Domain;

namespace PruebasPatrones.P02_AbstractFactory.BLL
{
    public class P02_AbstractFactory_GestionPedidosBLL
    {
        private readonly P02_AbstractFactory_IClienteRepository _clienteRepo;
        private readonly P02_AbstractFactory_IPedidoRepository _pedidoRepo;
    
        // La fábrica llega desde afuera: esta lógica depende del contrato, no de Memoria o SQL.
        public P02_AbstractFactory_GestionPedidosBLL(P02_AbstractFactory_IRepositoryFactory factory)
        {
            if (factory == null) throw new System.ArgumentNullException(nameof(factory));
    
            _clienteRepo = factory.CrearClienteRepository();
            _pedidoRepo = factory.CrearPedidoRepository();
        }
    
        public void RegistrarClienteYPedido(P02_AbstractFactory_Cliente cliente, P02_AbstractFactory_Pedido pedido)
        {
            // Ambos productos se obtienen de la misma fábrica para mantener una familia coherente.
            _clienteRepo.Guardar(cliente);
            _pedidoRepo.Guardar(pedido);
        }
    }
}
