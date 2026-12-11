using Microsoft.VisualStudio.TestTools.UnitTesting;
using SERVICES.Implementations;
using SERVICES.Interfaces;
using System.Linq;

namespace Tests
{
    [TestClass]
    public class PedidoServiceTests
    {
        private IPedidoService _service = null!;

        [TestInitialize]
        public void Setup()
        {
            _service = PedidoService.Instancia;
        }

        [TestMethod]
        public void CrearPedido_DebeAgregarUnPedido()
        {
            var pedido = _service.CrearPedido("Juan");

            Assert.IsNotNull(pedido);
            Assert.AreEqual("Juan", pedido.Cliente);
            Assert.AreEqual(1, _service.ListarPedidos().Count());
        }
    }
}
