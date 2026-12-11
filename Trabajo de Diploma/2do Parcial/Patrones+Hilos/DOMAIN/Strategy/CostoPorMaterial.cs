using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.Strategy
{
    public class CostoPorMaterial : ICostoStrategy
    {
        public double CalcularCosto(Pedido pedido)
        {
            if (pedido.Producto == null)
                return 0;

            return pedido.Producto.ObtenerCostoTotal();
        }
    }
}
