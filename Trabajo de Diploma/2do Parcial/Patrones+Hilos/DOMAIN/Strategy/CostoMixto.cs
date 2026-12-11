using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.Strategy
{
    public class CostoMixto : ICostoStrategy
    {
        public double CalcularCosto(Pedido pedido)
        {
            double costoMaterial = 0;
            if (pedido.Producto != null)
                costoMaterial = pedido.Producto.ObtenerCostoTotal();

            double costoTiempo = pedido.Progreso * 2;

            return costoMaterial + costoTiempo;
        }
    }
}
