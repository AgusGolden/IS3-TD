using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOMAIN.Entities;
using DOMAIN.Strategy;

namespace Tests
{
    [TestClass]
    public class StrategyTests
    {
        [TestMethod]
        public void CostoPorTiempo_DeberiaMultiplicarProgreso()
        {
            var pedido = new Pedido { Cliente = "Ana", Progreso = 50 };
            var strategy = new CostoPorTiempoProduccion(2);

            Assert.AreEqual(100, strategy.CalcularCosto(pedido));
        }
    }
}
