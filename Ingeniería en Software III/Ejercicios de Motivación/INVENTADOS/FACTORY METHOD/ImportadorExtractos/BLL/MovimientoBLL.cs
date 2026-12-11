using System.Collections.Generic;
using System.Linq;
using Domain;
using DAL;

namespace BLL
{
    public class MovimientoBLL
    {
        private readonly MovimientoDAL _dal = new MovimientoDAL();

        public IReadOnlyList<Movimiento> Consolidado() => _dal.ObtenerTodos();

        public decimal Saldo() => _dal.ObtenerTodos().Sum(m => m.Importe);
    }
}
