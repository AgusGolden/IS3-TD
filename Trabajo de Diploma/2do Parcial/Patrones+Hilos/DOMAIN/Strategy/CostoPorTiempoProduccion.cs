using DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMAIN.Strategy
{
    public class CostoPorTiempoProduccion : ICostoStrategy
    {
        // costo fijo por unidad de avance en el progreso
        private readonly double costoPorUnidadAvance;

        public CostoPorTiempoProduccion(double costoPorUnidad = 5)
        {
            costoPorUnidadAvance = costoPorUnidad;
        }

        public double CalcularCosto(Pedido pedido)
        {
            return pedido.Progreso * costoPorUnidadAvance;
        }
    }
}
