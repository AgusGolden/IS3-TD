using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOMAIN.Entities;
using DOMAIN.ChainOfResponsibility;

namespace Tests
{
    [TestClass]
    public class ChainOfResponsibilityTests
    {
        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void ClienteVacio_DebeLanzarExcepcion()
        {
            var pedido = new Pedido { Cliente = "" };

            var validador = new ValidarClienteVacio();
            validador.Procesar(pedido);
        }

        [TestMethod]
        public void ClienteValido_NoDebeFallar()
        {
            var pedido = new Pedido { Cliente = "Carlos" };

            var validador = new ValidarClienteVacio();
            validador.SetSiguiente(new ValidarClienteSoloLetras());

            validador.Procesar(pedido);
            Assert.IsTrue(true);
        }
    }
}
