using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public static class VentaLogic
    {
        public static void Crear(Venta venta)
        {
            DataAccess.Factory.DataAccessFactory.VentaRepository.Create(venta);
        }

        public static List<Venta> ListarTodas()
        {
            return DataAccess.Factory.DataAccessFactory.VentaRepository.ListarTodas();
        }
    }
}
