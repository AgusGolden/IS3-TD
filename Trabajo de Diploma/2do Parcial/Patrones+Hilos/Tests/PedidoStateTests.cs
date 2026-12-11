using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOMAIN.Entities;
using DOMAIN.States;

namespace Tests
{
    [TestClass]
    public class PedidoStateTests
    {
        [TestMethod]
        public void Pedido_IniciaEnEstadoPendiente()
        {
            var pedido = new Pedido();

            Assert.IsInstanceOfType(pedido.Estado, typeof(EstadoPendiente));
        }

        [TestMethod]
        public void CambiarEstado_AProduccion()
        {
            var pedido = new Pedido();
            pedido.Estado.Avanzar();

            Assert.IsInstanceOfType(pedido.Estado, typeof(EstadoProduccion));
        }
    }
}
